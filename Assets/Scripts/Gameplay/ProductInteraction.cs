using UnityEngine;

namespace TechStoreSimulator
{
    public class ProductInteraction : MonoBehaviour
    {
        [Header("Cau hinh san pham (Buoc 5.1)")]
        [SerializeField] private string productId; // Nhap P001, P002... cho CPU, GPU...
        [SerializeField] private ProductService productService;
        [SerializeField] private InventoryUI inventoryUI;

        [Header("Du lieu du phong (Prototype)")]
        [SerializeField] private string displayName = "Ban phim";
        [SerializeField] private int price = 350000;
        [SerializeField] private int initialStock = 5;

        // The store has one inventory source, shared by Player, NPC, and UI.
        private ProductService Service =>
            GameManager.Instance != null && GameManager.Instance.Products != null
                ? GameManager.Instance.Products : productService;

        public string ProductId =>
            !string.IsNullOrEmpty(productId) ? productId : displayName.Trim().ToLowerInvariant();

        public string DisplayName
        {
            get
            {
                if (Service != null && Service.TryGet(ProductId, out Product p))
                    return p.productName + " (" + p.price.ToString("N0") + " VND) - Ton: " + p.quantity;
                return displayName + " (" + price.ToString("N0") + " VND)";
            }
        }

        void Start()
        {
            if (productService == null)
                productService = FindFirstObjectByType<ProductService>();

            if (inventoryUI == null)
                inventoryUI = FindFirstObjectByType<InventoryUI>();

            RegisterProduct();
            RefreshVisibility();
        }

        public void Configure(string productName, int cost)
        {
            displayName = productName;
            price = cost;
            RegisterProduct();
        }

        void RegisterProduct()
        {
            if (Service == null) return;
            if (!Service.TryGet(ProductId, out _))
            {
                Service.Register(new Product(ProductId, displayName, "General", price, initialStock));
            }
        }

        public void RefreshVisibility()
        {
            if (Service == null) return;
            if (Service.TryGet(ProductId, out Product product))
                gameObject.SetActive(product.quantity > 0);
        }

        // Hien thi thong tin san pham len InventoryUI 
        public string GetInteractionPrompt()
        {
            if (Service == null || !Service.TryGet(ProductId, out Product product))
                return "San pham khong ton tai";

            return "Nhan E de xem/mua " + product.productName;
        }

        public void Interact()
        {
            if (Service == null || inventoryUI == null) return;
            if (Service.TryGet(ProductId, out Product product))
            {
                inventoryUI.ShowProductInfo(product);
            }
        }

        // Ham duoc Player goi khi bam phim E
        public void TryBuy()
        {
            RegisterProduct();
            GameManager manager = GameManager.Instance;
            if (manager == null || Service == null || !Service.TryGet(ProductId, out Product product)) return;

            // Hien thi thong tin san pham len InventoryUI khi nguoi choi tuong tac
            if (inventoryUI != null)
            {
                inventoryUI.ShowProductInfo(product);
            }

            if (product.quantity <= 0)
            {
                manager.SetStatus("San pham da het hang.");
                return;
            }

            int previousMoney = manager.Money;
            int previousPurchases = manager.ItemsPurchased;
            if (!manager.TrySpend(product.price)) return;

            // Restore the player's balance if the inventory update fails.
            if (!Service.TryRemoveStock(ProductId, 1))
            {
                manager.TryRestoreState(previousMoney, previousPurchases);
                manager.SetStatus("Khong the cap nhat ton kho.");
                return;
            }
            RefreshVisibility();
        }
    }
}