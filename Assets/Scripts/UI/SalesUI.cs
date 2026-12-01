using UnityEngine;

namespace TechStoreSimulator
{
    /// <summary>Prototype sales HUD; can be replaced by Canvas UI without changing sales logic.</summary>
    public class SalesUI : MonoBehaviour
    {
        void OnGUI()
        {
            global::TechStorePreviewTheme.Apply();
            GameManager manager = GameManager.Instance;
            if (MainMenuUI.IsOpen || manager == null || manager.Finance == null) return;

            GUI.Box(new Rect(15, 115, 260, 68), "SALES");
            GUI.Label(new Rect(30, 140, 235, 20), "Revenue: " + manager.Finance.Revenue.ToString("N0") + " VND");
            GUI.Label(new Rect(30, 160, 235, 20), "Completed orders: " + manager.Finance.CompletedSales);

            int productCount = 0;
            foreach (Product product in manager.Products.Products) productCount++;
            GUI.Box(new Rect(15, 190, 260, 35 + productCount * 20), "On Shelf");
            int row = 0;
            foreach (Product product in manager.Products.Products)
            {
                GUI.Label(new Rect(30, 215 + row * 20, 235, 20), product.displayName + ": " + product.Stock);
                row++;
            }
        }
    }
}

