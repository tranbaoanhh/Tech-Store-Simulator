
using System.Text;
using TMPro;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private ProductService productService;

    [SerializeField] private GameObject inventoryPanel;

    [SerializeField] private TMP_Text inventoryText;

    private void Start()
    {
        productService.OnProductsChanged += RefreshInventory;

        inventoryPanel.SetActive(false);

        RefreshInventory();
    }

    private void OnDestroy()
    {
        if (productService != null)
        {
            productService.OnProductsChanged -= RefreshInventory;
        }
    }

    public void OpenInventory()
    {
        inventoryPanel.SetActive(true);
        RefreshInventory();
    }

    public void CloseInventory()
    {
        inventoryPanel.SetActive(false);
    }

    public void ShowProductInfo(Product product)
    {
        if (product == null)
            return;

        inventoryPanel.SetActive(true);

        inventoryText.text =
            "THONG TIN SAN PHAM\n\n" +
            "Ten: " + product.productName + "\n" +
            "Ma: " + product.productId + "\n" +
            "Gia: " + product.price.ToString("N0") + " VND\n" +
            "Ton kho: " + product.quantity;
    }

    public void RefreshInventory()
    {
        if (productService == null || inventoryText == null)
            return;

        StringBuilder builder = new StringBuilder();

        builder.AppendLine("TECH STORE - INVENTORY");
        builder.AppendLine("------------------------------");

        foreach (Product product in productService.GetAllProducts())
        {
            builder.AppendLine(
                product.productName +
                " | Gia: " + product.price.ToString("N0") +
                " VND | Ton: " + product.quantity
            );
        }

        inventoryText.text = builder.ToString();
    }
}
