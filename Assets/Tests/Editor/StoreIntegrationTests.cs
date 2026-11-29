using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
namespace TechStoreSimulator.Tests
{
    public class StoreIntegrationTests
    {
        GameObject owner;
        GameManager manager;
        [SetUp] public void Setup() {
            owner = new GameObject("Integration fixture"); manager = owner.AddComponent<GameManager>();
            if (GameManager.Instance != manager) typeof(GameManager).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(manager, null);
            manager.Products.Register(new Product { id = "cpu", displayName = "CPU", price = 100, stock = 2 });
        }
        [TearDown] public void Cleanup() { UnityEngine.Object.DestroyImmediate(owner); }
        [Test] public void PurchaseAndSaleUseSameStock() {
            int initial = manager.Money;
            Assert.IsTrue(manager.TryBuy("cpu"));
            Assert.AreEqual(initial - 100, manager.Money);
            Assert.IsTrue(manager.TrySell("cpu", 1, out _, out _));
            Assert.AreEqual(initial, manager.Money); Assert.AreEqual(100, manager.Finance.Revenue);
            Assert.AreEqual(1, manager.Finance.CompletedSales);
            Assert.IsTrue(manager.Products.TryGet("cpu", out var p)); Assert.AreEqual(0, p.stock);
            Assert.IsFalse(manager.TryBuy("cpu")); Assert.AreEqual(initial, manager.Money);
        }
        [Test] public void SnapshotIsIndependentAndRestoresAllCounters() {
            var state = manager.Capture(); manager.TryBuy("cpu"); manager.TrySell("cpu", 1, out _, out _);
            manager.Restore(state);
            Assert.AreEqual(state.money, manager.Money); Assert.AreEqual(0, manager.Finance.Revenue);
            manager.Products.TryGet("cpu", out var p); Assert.AreEqual(2, p.stock);
        }
        [Test] public void InvalidRestorePreservesCurrentState() {
            var state = manager.Capture(); state.products.Add(state.products[0]);
            int money = manager.Money;
            Assert.Throws<System.IO.InvalidDataException>(() => manager.Restore(state));
            Assert.AreEqual(money, manager.Money); manager.Products.TryGet("cpu", out var p); Assert.AreEqual(2, p.stock);
        }
        [Test] public void SaleOverflowPreservesStockAndMoney() {
            manager.TryRestoreState(int.MaxValue, 0);
            Assert.IsFalse(manager.TrySell("cpu", 1, out _, out _));
            manager.Products.TryGet("cpu", out var p); Assert.AreEqual(2, p.stock); Assert.AreEqual(0, manager.Finance.Revenue);
        }
        [Test] public void JsonRoundTripValidatesSnapshot() {
            var state = JsonUtility.FromJson<StoreSave>(JsonUtility.ToJson(manager.Capture()));
            Assert.DoesNotThrow(() => SaveGameService.Validate(state)); Assert.AreEqual(2, state.products[0].stock);
        }
        [Test] public void FileRoundTripAndCorruptionPreserveLiveState() {
            string path = System.IO.Path.Combine(Application.temporaryCachePath, "test-" + Guid.NewGuid().ToString("N"), "save.json");
            var service = new SaveGameService(path);
            try {
                Assert.IsTrue(service.Save(manager.Capture(), out var error), error);
                manager.TryBuy("cpu");
                Assert.IsTrue(service.Load(out var loaded, out error), error);
                manager.Restore(loaded); Assert.AreEqual(0, manager.ItemsPurchased);
                Assert.IsTrue(service.Save(manager.Capture(), out error), error); // Existing-file replacement.
                Assert.IsTrue(System.IO.File.Exists(path + ".bak"));
                string validJson = System.IO.File.ReadAllText(path);
                System.IO.File.WriteAllText(path, validJson.Replace("\"price\": 100,", ""));
                Assert.IsFalse(service.Load(out loaded, out error), "Missing product price must be rejected");
                System.IO.File.WriteAllText(path, validJson.Replace("\"money\": 10000000", "\"money\": 1.5"));
                Assert.IsFalse(service.Load(out loaded, out error), "Fractional money must be rejected");
                System.IO.File.WriteAllText(path, "{}");
                int money = manager.Money;
                Assert.IsFalse(service.Load(out loaded, out error)); Assert.IsNull(loaded);
                Assert.AreEqual(money, manager.Money);
                System.IO.File.WriteAllText(path, "broken json");
                Assert.IsFalse(service.Load(out loaded, out error)); Assert.IsNull(loaded);
            } finally {
                foreach (var file in new [] { path, path + ".bak", path + ".tmp" }) if (System.IO.File.Exists(file)) System.IO.File.Delete(file);
            }
        }
        static List<PCComponentData> ValidParts() { return new List<PCComponentData> {
            new PCComponentData { type = ComponentType.Case, price = 10 },
            new PCComponentData { type = ComponentType.CPU, price = 10, cpuSocket = CpuSocket.LGA1700 },
            new PCComponentData { type = ComponentType.Motherboard, price = 10, cpuSocket = CpuSocket.LGA1700, ramType = RamType.DDR4 },
            new PCComponentData { type = ComponentType.RAM, price = 10, ramType = RamType.DDR4, ramCapacityGB = 16 },
            new PCComponentData { type = ComponentType.GPU, price = 10 },
            new PCComponentData { type = ComponentType.Storage, price = 10 },
            new PCComponentData { type = ComponentType.PSU, price = 10, wattage = 500 }
        }; }
        [Test] public void AssemblyValidatesSocketAndBudget() {
            var parts = ValidParts(); var service = new AssemblyService(); var order = new CustomerOrder { budget = 100, requiredRamGB = 16 };
            Assert.IsTrue(service.ValidateBuild(parts, order).isValid);
            parts[1].cpuSocket = CpuSocket.AM5;
            Assert.IsFalse(service.ValidateBuild(parts, order).isValid);
            parts[1].cpuSocket = CpuSocket.LGA1700; order.budget = 1;
            Assert.IsFalse(service.ValidateBuild(parts, order).isValid);
        }
        [Test] public void AssemblyRejectsDuplicateCpuAndOverflow() {
            var parts = ValidParts(); parts.Add(parts[1]);
            Assert.IsFalse(new AssemblyService().ValidateBuild(parts, new CustomerOrder { budget = 1000 }).isValid);
            parts = ValidParts(); parts[0].price = int.MaxValue;
            Assert.IsFalse(new AssemblyService().ValidateBuild(parts, new CustomerOrder { budget = int.MaxValue }).isValid);
        }
        [Test] public void NullAssemblyPartIsRejected() {
            var result = new AssemblyService().ValidateBuild(new List<PCComponentData> { null }, new CustomerOrder());
            Assert.IsFalse(result.isValid);
        }
        [Test] public void SharedCatalogAssemblyUsesLivePricesStockAndMetadata() {
            var ids = new[] { "cpu", "board", "ram", "gpu", "ssd" };
            var categories = new[] { "CPU", "Mainboard", "RAM", "GPU", "SSD" };
            var metadata = new List<TechStoreSimulator.Component>();
            for (int i = 0; i < ids.Length; i++) {
                manager.Products.Register(new Product { id = ids[i], price = 100, stock = 1 });
                metadata.Add(new TechStoreSimulator.Component { id = ids[i], category = categories[i], socket = "LGA1700" });
            }
            var config = new PCConfiguration { cpuId = "cpu", mainboardId = "board", ramId = "ram", gpuId = "gpu", ssdId = "ssd" };
            var service = new AssemblyService();
            Assert.IsTrue(service.ValidateBuild(config, manager.Products, metadata, 500).isValid);
            Assert.AreEqual(1, manager.Products.GetStock("cpu"));
            manager.Products.UpdatePrice("cpu", 101);
            Assert.IsFalse(service.ValidateBuild(config, manager.Products, metadata, 500).isValid);
            manager.Products.TryRemoveStock("cpu", 1);
            Assert.IsFalse(service.ValidateBuild(config, manager.Products, metadata, 1000).isValid);
            manager.Products.AddStock("cpu", 1); metadata[1].socket = "AM5";
            Assert.IsFalse(service.ValidateBuild(config, manager.Products, metadata, 1000).isValid);
            metadata[1].socket = "LGA1700"; metadata[2].category = "GPU";
            Assert.IsFalse(service.ValidateBuild(config, manager.Products, metadata, 1000).isValid);
        }
        [Test] public void StockOverflowIsRejectedAndNotificationsReachConsumers() {
            int changes = 0; manager.Products.OnProductsChanged += () => changes++;
            Assert.IsTrue(manager.Products.UpdatePrice("cpu", 150));
            Assert.IsTrue(manager.Products.AddStock("cpu", 1));
            Assert.IsFalse(manager.Products.AddStock("cpu", int.MaxValue));
            Assert.AreEqual(3, manager.Products.GetStock("cpu"));
            Assert.AreEqual(2, changes);
        }
        [Test] public void Tv2AliasesAndCategorySurviveSaveAndRestore() {
            manager.Products.Register(new Product("P001", "CPU", "Processor", 100, 2));
            var state = JsonUtility.FromJson<StoreSave>(JsonUtility.ToJson(manager.Capture()));
            manager.Restore(state);
            var product = manager.Products.GetProduct("P001");
            Assert.AreEqual("P001", product.productId);
            Assert.AreEqual("CPU", product.productName);
            Assert.AreEqual("Processor", product.category);
            Assert.IsTrue(manager.Products.ReduceStock("P001", 1));
            Assert.AreEqual(1, product.Stock); Assert.AreEqual(1, product.quantity);
        }
        [Test] public void ScenesAndProductPrefabsHaveNoMissingScripts() {
            foreach (string path in new[] { "Assets/Scenes/TechStore.unity", "Assets/Scenes/TV4_Assembly_Test.unity" }) {
                var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path, UnityEditor.SceneManagement.OpenSceneMode.Additive);
                try {
                    foreach (var root in scene.GetRootGameObjects()) AssertNoMissingScripts(root);
                } finally { UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene, true); }
            }
            foreach (string guid in UnityEditor.AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs/Products" }))
                AssertNoMissingScripts(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(UnityEditor.AssetDatabase.GUIDToAssetPath(guid)));
        }
        static void AssertNoMissingScripts(GameObject root) {
            foreach (var child in root.GetComponentsInChildren<Transform>(true))
                Assert.AreEqual(0, UnityEditor.GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject), child.name);
        }
    }
}
