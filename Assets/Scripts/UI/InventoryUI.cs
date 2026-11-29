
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
        // Always use the same inventory instance as GameManager and NPC sales.
        if (TechStoreSimulator.GameManager.Instance != null &&
            TechStoreSimulator.GameManager.Instance.Products != null)
            productService = TechStoreSimulator.GameManager.Instance.Products;
        else if (productService == null)
            productService = FindFirstObjectByType<ProductService>();

        if (productService != null)
            productService.OnProductsChanged += RefreshInventory;
        else
            Debug.LogWarning("InventoryUI: Khong tim thay ProductService.", this);

        if (inventoryPanel != null) inventoryPanel.SetActive(false);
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
        if (inventoryPanel != null) inventoryPanel.SetActive(true);
        RefreshInventory();
    }

    public void CloseInventory()
    {
        if (inventoryPanel != null) inventoryPanel.SetActive(false);
    }

    public void ShowProductInfo(Product product)
    {
        if (product == null || inventoryText == null)
            return;

        if (inventoryPanel != null) inventoryPanel.SetActive(true);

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
