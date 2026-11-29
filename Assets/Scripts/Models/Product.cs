using System;
namespace TechStoreSimulator {
    [Serializable] public class Product {
        // Keep the version-1 save fields; TV2 names are aliases, not another inventory.
        public string id; public string displayName; public int price; public int stock;
        public string category;
        public string productId { get => id; set => id = value; }
        public string productName { get => displayName; set => displayName = value; }
        public int quantity { get => stock; set => stock = value; }
        public int Stock { get => stock; set => stock = value; }
        public Product() { }
        public Product(string id, string name, string type, int productPrice, int stock) {
            this.id = id; displayName = name; category = type; price = productPrice; this.stock = stock;
        }
    }
}
