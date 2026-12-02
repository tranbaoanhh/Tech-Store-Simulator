using System;
using System.Collections;
using UnityEngine;

namespace TechStoreSimulator
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        // Prototype balance; FinanceService records store sales separately.
        [SerializeField, Min(0)] int startingMoney = 10000000;
        [SerializeField] bool showPrototypeHUD = true;
        [SerializeField, Min(1)] int demoCustomerCount = 5;
        [SerializeField, Min(0f)] float timeBetweenCustomers = 3f;

        public int Money { get; private set; }
        public int ItemsPurchased { get; private set; }
        public string Status => status;
        public ProductService Products { get; private set; }
        public FinanceService Finance { get; private set; }
        public SalesService Sales { get; private set; }

        public event Action<int> MoneyChanged;
        public event Action<int> ItemsPurchasedChanged;
        public event Action<string> StatusChanged;

        const string InitialStatus = "Press E on a product to buy.";
        string status = InitialStatus;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                enabled = false;
                Destroy(gameObject);
                return;
            }

            Instance = this;
            ApplyState(Mathf.Max(0, startingMoney), 0, InitialStatus);
            Products = new ProductService();
            Finance = new FinanceService();
            Sales = new SalesService(Products, Finance);
        }

        void Start()
        {
            // Keep existing scenes playable even if they were not regenerated with the demo builder.
            if (GetComponent<MainMenuUI>() == null) gameObject.AddComponent<MainMenuUI>();
            if (GetComponent<InventoryUI>() == null) gameObject.AddComponent<InventoryUI>();
            if (FindFirstObjectByType<SalesUI>() == null) gameObject.AddComponent<SalesUI>();
            if(GetComponent<BusinessCampaign>()==null)StartCoroutine(RunDemoCustomers());
        }

        IEnumerator RunDemoCustomers()
        {
            int created = FindFirstObjectByType<CustomerAI>() != null ? 1 : 0;
            while (created < demoCustomerCount)
            {
                yield return new WaitUntil(() => FindFirstObjectByType<CustomerAI>() == null);
                if (created > 0) yield return new WaitForSeconds(timeBetweenCustomers);
                GameObject customer = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                customer.transform.SetParent(transform);
                customer.name = "Demo Customer " + (created + 1);
                customer.transform.position = new Vector3(2.5f, 1f, -4f);
                customer.AddComponent<CustomerAI>();
                created++;
            }
        }

        void OnValidate()
        {
            startingMoney = Mathf.Max(0, startingMoney);
            demoCustomerCount = Mathf.Max(1, demoCustomerCount);
            timeBetweenCustomers = Mathf.Max(0f, timeBetweenCustomers);
        }

        void OnDestroy()
        {
            // Destroying a duplicate must not clear the active singleton.
            if (Instance == this) Instance = null;
        }

        public bool TrySpend(int amount)
        {
            if (amount <= 0)
            {
                ApplyState(Money, ItemsPurchased, "Purchase price must be greater than zero!");
                return false;
            }
            if (Money < amount)
            {
                ApplyState(Money, ItemsPurchased, "Insufficient funds!");
                return false;
            }
            if (ItemsPurchased == int.MaxValue)
            {
                ApplyState(Money, ItemsPurchased, "Purchase count limit reached!");
                return false;
            }

            ApplyState(Money - amount, ItemsPurchased + 1, "Purchase successful!");
            return true;
        }
        public bool TryDebit(int amount,string message)
        {
            if(amount<=0 || Money<amount){SetStatus("Insufficient funds or invalid cost.");return false;}
            ApplyState(Money-amount,ItemsPurchased,message);return true;
        }
        public bool TryCredit(int amount,string message)
        {
            if(amount<=0 || Money>int.MaxValue-amount)return false;ApplyState(Money+amount,ItemsPurchased,message);return true;
        }

        /// <summary>Restores a validated balance and purchase count without doing file I/O.</summary>
        public bool TryRestoreState(int money, int itemsPurchased)
        {
            if (money < 0 || itemsPurchased < 0)
            {
                ApplyState(Money, ItemsPurchased, "Invalid restore data!");
                return false;
            }

            ApplyState(money, itemsPurchased, "Money and purchase count restored.");
            return true;
        }

        void ApplyState(int money, int itemsPurchased, string newStatus)
        {
            bool moneyChanged = Money != money;
            bool purchasesChanged = ItemsPurchased != itemsPurchased;
            bool statusChanged = status != newStatus;

            // Update all values before notifying listeners so they read a consistent state.
            Money = money;
            ItemsPurchased = itemsPurchased;
            status = newStatus;

            if (moneyChanged) MoneyChanged?.Invoke(money);
            if (purchasesChanged) ItemsPurchasedChanged?.Invoke(itemsPurchased);
            if (statusChanged) StatusChanged?.Invoke(newStatus);
        }

        public void RecordStoreSale(int amount)
        {
            if (amount <= 0 || Money > int.MaxValue - amount) return;
            ApplyState(Money + amount, ItemsPurchased, status);
        }

        public void SetStatus(string message)
        {
            ApplyState(Money, ItemsPurchased, GameLanguage.Translate(message));
        }

        public bool TrySell(string productId, int quantity, out Order order, out string error)
        {
            if (Sales == null) { order = null; error = "Sales service is not ready."; SetStatus(error); return false; }
            bool success = Sales.TrySell(productId, quantity, int.MaxValue - Money, out order, out error);
            SetStatus(error);
            if (success)
            {
                RecordStoreSale(order.total);
                RefreshProductDisplays(productId);
            }
            return success;
        }

        public bool TrySell(string productId, int quantity, int customerBudget, out Order order, out string error)
        {
            if (Sales == null) { order = null; error = "Sales service is not ready."; SetStatus(error); return false; }
            bool success = Sales.TrySell(productId, quantity, Mathf.Min(customerBudget, int.MaxValue - Money), out order, out error);
            SetStatus(error);
            if (success)
            {
                RecordStoreSale(order.total);
                RefreshProductDisplays(productId);
            }
            return success;
        }

        public bool TryBuy(string id)
        {
            if (!Products.TryGet(id, out Product p) || p.price <= 0 || p.stock < 1 || Money < p.price || ItemsPurchased == int.MaxValue)
            { SetStatus("Cannot buy: check money, price and stock."); return false; }
            // Commit stock before publishing wallet events.
            if (!Products.TryRemoveStock(id, 1)) return false;
            TrySpend(p.price);
            RefreshProductDisplays(id);
            return true;
        }

        public bool Restock(string id)
        {
            if (!Products.TryGet(id, out Product p) || p.stock == int.MaxValue || p.price <= 0 || Money < p.price) { SetStatus("Cannot order stock."); return false; }
            if (!Products.AddStock(id, 1)) return false;
            ApplyState(Money - p.price, ItemsPurchased, "Ordered one product.");
            foreach (var display in FindObjectsByType<ProductInteraction>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (display.ProductId == id) display.RefreshVisibility();
            return true;
        }

        public StoreSave Capture()
        {
            var player = FindFirstObjectByType<PlayerController>();
            var campaign=GetComponent<BusinessCampaign>();
            return new StoreSave { version=campaign?3:1,campaign=campaign?campaign.Snapshot():null,money = Money, purchases = ItemsPurchased,
                revenue = Finance.Revenue, sales = Finance.CompletedSales,
                products = System.Linq.Enumerable.ToList(System.Linq.Enumerable.Select(Products.Products, p => new Product { id = p.id, displayName = p.displayName, category = p.category, price = p.price, stock = p.stock })),
                hasPosition = player != null, position = player != null ? player.transform.position : Vector3.zero };
        }
        public void Restore(StoreSave data)
        {
            SaveGameService.Validate(data);
            if(data.campaign!=null && GetComponent<BusinessCampaign>())FurnitureShop.Validate(data.campaign,GetComponent<BusinessCampaign>().balance);
            Products.Replace(data.products);
            Finance.Restore(data.revenue, data.sales);
            TryRestoreState(data.money, data.purchases);
            var campaign=GetComponent<BusinessCampaign>();if(campaign)campaign.Restore(data.campaign);
            var player = FindFirstObjectByType<PlayerController>();
            if (player != null && data.hasPosition) {
                var capsule = player.GetComponent<CharacterController>();
                bool wasEnabled = capsule.enabled; capsule.enabled = false;
                player.transform.position = data.position; capsule.enabled = wasEnabled;
            }
            foreach (var display in FindObjectsByType<ProductInteraction>(FindObjectsInactive.Include, FindObjectsSortMode.None)) display.RefreshVisibility();
        }

        void RefreshProductDisplays(string productId)
        {
            foreach (ProductInteraction display in FindObjectsByType<ProductInteraction>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (display.ProductId == productId) display.RefreshVisibility();
        }

        void OnGUI()
        {
            if (!showPrototypeHUD || Instance != this || MainMenuUI.IsOpen) return;
            GUI.Box(new Rect(15, 15, 360, 92), "MÔ PHỎNG CỬA HÀNG CÔNG NGHỆ - BẢN THỬ");
            GUI.Label(new Rect(30, 42, 330, 22), "Tiền: " + Money.ToString("N0") + " VND | Đã mua: " + ItemsPurchased);
            GUI.Label(new Rect(30, 66, 330, 22), status);
        }
    }
}
