using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace TechStoreSimulator.Tests
{
    public class StoreNavigationTests
    {
        Type managerType, customerType;
        Component manager;
        readonly string[] obstacles = { "Shelf Left", "Shelf Right", "Assembly Table", "Counter", "Left Wall", "Right Wall", "Back Wall" };

        [UnitySetUp] public IEnumerator Setup()
        {
            yield return SceneManager.LoadSceneAsync("TechStore", LoadSceneMode.Single);
            yield return null; yield return null; yield return null;
            managerType = Type.GetType("TechStoreSimulator.GameManager, Assembly-CSharp", true);
            customerType = Type.GetType("TechStoreSimulator.CustomerAI, Assembly-CSharp", true);
            manager = (Component)managerType.GetProperty("Instance").GetValue(null);
            ((MonoBehaviour)manager).StopAllCoroutines();
            foreach (var customer in Object.FindObjectsByType(customerType, FindObjectsSortMode.None)) ((Component)customer).gameObject.SetActive(false);
            var menuType = Type.GetType("TechStoreSimulator.MainMenuUI, Assembly-CSharp", true);
            var menu = manager.GetComponent(menuType);
            menuType.GetMethod("SetOpen", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(menu, new object[] { false });
        }

        static void Set(Component component, string field, object value)
        { component.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(component, value); }

        Component Spawn(Vector3 position)
        {
            var npc = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            npc.name = "Controlled navigation customer";
            npc.transform.position = position;
            var ai = npc.AddComponent(customerType);
            Set(ai, "minBudget", 2000000); Set(ai, "maxBudget", 2000000);
            Set(ai, "moveSpeed", 8f); Set(ai, "pauseAtShelf", 0f); Set(ai, "pauseAtCheckout", 0f);
            return ai;
        }

        int CompletedSales()
        {
            var finance = managerType.GetProperty("Finance").GetValue(manager);
            return (int)finance.GetType().GetProperty("CompletedSales").GetValue(finance);
        }

        [UnityTest] public IEnumerator ProductBoundsRestOnShelfAndStayInsideItsEdges()
        {
            foreach (var pair in new [] { ("Keyboard", "Shelf Left"), ("Mouse", "Shelf Right"), ("SSD", "Shelf Right") })
            {
                var bounds = GameObject.Find(pair.Item1).GetComponent<Renderer>().bounds;
                var top = GameObject.Find(pair.Item2).GetComponent<Collider>().bounds;
                Assert.That(bounds.min.y - top.max.y, Is.EqualTo(0.005f).Within(0.002f), pair.Item1 + " surface contact");
                Assert.GreaterOrEqual(bounds.min.x, top.min.x + 0.049f); Assert.LessOrEqual(bounds.max.x, top.max.x - 0.049f);
                Assert.GreaterOrEqual(bounds.min.z, top.min.z + 0.049f); Assert.LessOrEqual(bounds.max.z, top.max.z - 0.049f);
            }
            yield return null;
        }

        [UnityTest] public IEnumerator CustomerWalksAroundFurnitureBuysOnceAndLeaves()
        {
            // Force the route from the entrance to the left shelf, crossing the assembly table's straight-line footprint.
            GameObject.Find("Mouse").SetActive(false); GameObject.Find("SSD").SetActive(false);
            int before = CompletedSales();
            var ai = Spawn(new Vector3(2.5f, 1f, -4f));
            yield return null;
            var agent = ai.GetComponent<NavMeshAgent>();
            Assert.IsNotNull(agent); Assert.IsTrue(agent.isOnNavMesh);
            agent.acceleration = 40f;
            Physics.SyncTransforms();
            Assert.That(ai.GetComponent<Collider>().bounds.min.y, Is.EqualTo(GameObject.Find("Floor").GetComponent<Collider>().bounds.max.y).Within(0.15f), "Capsule feet must remain on floor; transform=" + ai.transform.position + ", agent=" + agent.nextPosition + ", offset=" + agent.baseOffset);
            bool product = false, checkout = false, exit = false;
            float elapsed = 0f;
            while (ai.gameObject.activeSelf && elapsed < 25f)
            {
                string state = (string)customerType.GetProperty("JourneyState").GetValue(ai);
                product |= state == "ToProduct"; checkout |= state == "ToCheckout"; exit |= state == "ToExit";
                var body = ai.GetComponent<Collider>();
                foreach (var name in obstacles)
                {
                    var collider = GameObject.Find(name).GetComponent<Collider>();
                    if (Physics.ComputePenetration(body, body.transform.position, body.transform.rotation, collider, collider.transform.position, collider.transform.rotation, out _, out float depth))
                        Assert.LessOrEqual(depth, 0.025f, "NPC penetrated " + name);
                }
                elapsed += Time.deltaTime;
                yield return null;
            }
            Assert.IsFalse(ai.gameObject.activeSelf, "Journey timed out");
            Assert.IsTrue(product && checkout && exit, "All journey legs must execute");
            Assert.IsFalse((bool)customerType.GetProperty("HasNavigationFailure").GetValue(ai));
            Assert.AreEqual(before + 1, CompletedSales(), "Exactly one sale at reachable checkout");
        }

        [UnityTest] public IEnumerator UnreachableCheckoutRetiresWithoutRecordingASale()
        {
            int before = CompletedSales();
            var ai = Spawn(new Vector3(2.5f, 1f, -4f));
            Set(ai, "checkoutPosition", new Vector3(30f, 1f, 30f));
            yield return null;
            ai.GetComponent<NavMeshAgent>().acceleration = 40f;
            float elapsed = 0f;
            while (ai.gameObject.activeSelf && elapsed < 25f) { elapsed += Time.deltaTime; yield return null; }
            Assert.IsFalse(ai.gameObject.activeSelf);
            Assert.IsTrue((bool)customerType.GetProperty("HasNavigationFailure").GetValue(ai));
            Assert.AreEqual(before, CompletedSales());
        }

        [UnityTest] public IEnumerator DisconnectedDestinationRejectsPartialPath()
        {
            var ai = Spawn(new Vector3(2.5f, 1f, -4f));
            yield return null;
            ((MonoBehaviour)ai).StopAllCoroutines(); ai.GetComponent<NavMeshAgent>().ResetPath();
            var barrier = new GameObject("Test-only carving barrier");
            barrier.transform.position = new Vector3(0, 1f, 0);
            var obstacle = barrier.AddComponent<NavMeshObstacle>();
            obstacle.shape = NavMeshObstacleShape.Box; obstacle.size = new Vector3(GameObject.Find("Floor").GetComponent<Collider>().bounds.size.x, 2f, 0.5f);
            obstacle.carving = true; obstacle.carveOnlyStationary = false;
            yield return new WaitForSeconds(0.5f);
            var args = new object[] { new Vector3(0f, 0f, 4.8f), null };
            bool reachable = (bool)customerType.GetMethod("TryGetCompletePath").Invoke(ai, args);
            Assert.IsFalse(reachable, "A partial path across disconnected regions must be rejected");
        }

        [UnityTest] public IEnumerator MissingNavMeshRetiresSafelyWithoutAnEnabledAgent()
        {
            var surfaceType = Type.GetType("Unity.AI.Navigation.NavMeshSurface, Unity.AI.Navigation", true);
            surfaceType.GetMethod("RemoveData").Invoke(manager.GetComponent(surfaceType), null);
            int before = CompletedSales();
            var ai = Spawn(new Vector3(2.5f, 1f, -4f));
            yield return null;
            Assert.IsFalse(ai.gameObject.activeSelf);
            Assert.IsNull(ai.GetComponent<NavMeshAgent>());
            Assert.AreEqual(before, CompletedSales());
        }

        [UnityTearDown] public IEnumerator Cleanup()
        {
            Time.timeScale = 1f;
            var empty = SceneManager.CreateScene("NavigationCleanup"); SceneManager.SetActiveScene(empty);
            var store = SceneManager.GetSceneByName("TechStore");
            if (store.IsValid() && store.isLoaded) yield return SceneManager.UnloadSceneAsync(store);
        }
    }
}
