using UnityEngine;

namespace TechStoreSimulator
{
    public class ProductInteraction : MonoBehaviour
    {
        [SerializeField] string displayName = "Ban phim";
        [SerializeField] int price = 350000;
        [SerializeField] int initialStock = 5;
        public string DisplayName {
            get {
                var manager = GameManager.Instance;
                if (manager != null && manager.Products != null && manager.Products.TryGet(ProductId, out Product product))
                    return product.displayName + " (" + product.price.ToString("N0") + " VND)";
                return displayName + " (" + price.ToString("N0") + " VND)";
            }
        }
        public string ProductId => (displayName ?? string.Empty).Trim().ToLowerInvariant();

        void Start()
        {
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
            if (GameManager.Instance == null || GameManager.Instance.Products == null) return;
            if (!GameManager.Instance.Products.TryGet(ProductId, out _))
                GameManager.Instance.Products.Register(new Product { id = ProductId, displayName = displayName, price = price, stock = initialStock });
        }

        public void RefreshVisibility()
        {
            if (GameManager.Instance == null || GameManager.Instance.Products == null) return;
            if (GameManager.Instance.Products.TryGet(ProductId, out Product product))
                gameObject.SetActive(product.stock > 0);
        }

        public void TryBuy()
        {
            RegisterProduct();
            if (GameManager.Instance == null || !GameManager.Instance.Products.TryGet(ProductId, out Product product)) return;
            GameManager.Instance.TryBuy(ProductId);
            RefreshVisibility();
        }
    }
}
