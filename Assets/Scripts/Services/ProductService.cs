using System.Collections.Generic;

namespace TechStoreSimulator
{
    /// <summary>Single source of truth for products and store stock.</summary>
    public class ProductService
    {
        readonly Dictionary<string, Product> products = new Dictionary<string, Product>();

        public IEnumerable<Product> Products => products.Values;

        public Product GetProduct(string id) => TryGet(id, out var product) ? product : null;
        public List<Product> GetAllProducts() => new List<Product>(products.Values);
        public bool ReduceStock(string id, int amount) => TryRemoveStock(id, amount);

        public event System.Action OnProductsChanged;

        public int GetStock(string id) => TryGet(id, out var product) ? product.stock : 0;

        public bool AddStock(string id, int amount)
        {
            if (amount <= 0 || !TryGet(id, out var product) || product.stock > int.MaxValue - amount) return false;
            product.stock += amount;
            OnProductsChanged?.Invoke();
            return true;
        }

        public bool UpdatePrice(string id, int price)
        {
            if (price < 0 || !TryGet(id, out var product)) return false;
            product.price = price;
            OnProductsChanged?.Invoke();
            return true;
        }

        public void Register(Product product)
        {
            if (product == null || string.IsNullOrWhiteSpace(product.id)) return;
            product.id = product.id.Trim();
            if (product.price < 0) product.price = 0;
            if (product.stock < 0) product.stock = 0;
            products[product.id] = product;
            OnProductsChanged?.Invoke();
        }

        public void Replace(IEnumerable<Product> source)
        {
            products.Clear();
            foreach (var p in source) Register(new Product { id = p.id, displayName = p.displayName, category = p.category, price = p.price, stock = p.stock });
        }

        public bool TryGet(string id, out Product product)
        {
            return products.TryGetValue(id ?? string.Empty, out product);
        }

        public bool HasStock(string id, int quantity)
        {
            return quantity > 0 && TryGet(id, out Product product) && product.stock >= quantity;
        }

        public bool TryRemoveStock(string id, int quantity)
        {
            if (!HasStock(id, quantity)) return false;
            products[id].stock -= quantity;
            OnProductsChanged?.Invoke();
            return true;
        }
    }
}
