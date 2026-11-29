using System;

[Serializable]
public class Product
{
    public string productId;
    public string productName;
    public string category;
    public int price;
    public int quantity;

    public string id { get => productId; set => productId = value; }
    public string displayName { get => productName; set => productName = value; }
    public int Stock { get => quantity; set => quantity = value; }
    public int stock { get => quantity; set => quantity = value; }

    public Product() { }

    public Product(
        string id,
        string name,
        string type,
        int productPrice,
        int stock)
    {
        productId = id;
        productName = name;
        category = type;
        price = productPrice;
        quantity = stock;
    }
}