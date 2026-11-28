using System;
using System.Collections.Generic;
using UnityEngine;

public class ProductService : MonoBehaviour
{
    private List<Product> products = new List<Product>();

    public List<Product> Products => products;

    public event Action OnProductsChanged;

    private void Awake()
    {
        CreateSampleProducts();
    }

    private void CreateSampleProducts()
    {
        products.Clear();

        products.Add(new Product("P001", "CPU", "Processor", 3500000, 10));
        products.Add(new Product("P002", "GPU", "Graphics Card", 8000000, 5));
        products.Add(new Product("P003", "RAM", "Memory", 1200000, 20));
        products.Add(new Product("P004", "SSD", "Storage", 1500000, 15));
        products.Add(new Product("P005", "Mainboard", "Motherboard", 2800000, 8));

        OnProductsChanged?.Invoke();
    }

    public List<Product> GetAllProducts()
    {
        return new List<Product>(products);
    }

    public Product GetProduct(string id)
    {
        return products.Find(p => p.productId == id);
    }

    public int GetStock(string id)
    {
        Product product = GetProduct(id);
        return product != null ? product.quantity : 0;
    }

    public bool AddStock(string id, int amount)
    {
        Product product = GetProduct(id);
        if (product == null || amount <= 0)
            return false;

        product.quantity += amount;
        OnProductsChanged?.Invoke();
        return true;
    }

    public bool ReduceStock(string id, int amount)
    {
        Product product = GetProduct(id);
        if (product == null || amount <= 0)
            return false;

        if (product.quantity < amount)
            return false;

        product.quantity -= amount;
        OnProductsChanged?.Invoke();
        return true;
    }

    public bool UpdatePrice(string id, int newPrice)
    {
        Product product = GetProduct(id);
        if (product == null || newPrice < 0)
            return false;

        product.price = newPrice;
        OnProductsChanged?.Invoke();
        return true;
    }

    public bool TryGet(string id, out Product product)
    {
        product = GetProduct(id);
        return product != null;
    }

    public void Register(Product newProduct)
    {
        if (newProduct == null || string.IsNullOrEmpty(newProduct.productId)) return;
        if (GetProduct(newProduct.productId) == null)
        {
            products.Add(newProduct);
            OnProductsChanged?.Invoke();
        }
    }

    public bool TryRemoveStock(string id, int amount)
    {
        return ReduceStock(id, amount);
    }
}