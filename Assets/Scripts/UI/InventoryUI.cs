using UnityEngine;
namespace TechStoreSimulator
{
    public class InventoryUI : MonoBehaviour
    {
        bool visible;
        [SerializeField] GameObject inventoryPanel;
        [SerializeField] TMPro.TMP_Text inventoryText;
        Vector2 scroll;
        public bool IsVisible => visible;
        public void Toggle() { if(visible)CloseInventory();else OpenInventory(); }
        public void OpenInventory() { visible = true; if (inventoryPanel != null) inventoryPanel.SetActive(true); RefreshInventory(); StoreUIInput.RefreshCursor(); }
        public void CloseInventory() { visible = false; if (inventoryPanel != null) inventoryPanel.SetActive(false); StoreUIInput.RefreshCursor(); }
        public void ShowProductInfo(Product product) {
            if (product == null) return;
            OpenInventory();
            if (inventoryText != null) inventoryText.text = GameLanguage.ProductName(product.id,product.displayName) + " | " + product.price.ToString("N0") + " VND | Trên kệ: " + product.stock;
        }
        public void RefreshInventory() {
            if (inventoryText == null || GameManager.Instance == null) return;
            var text = new System.Text.StringBuilder("KHO HÀNG CỬA HÀNG CÔNG NGHỆ\n");
            foreach (var p in GameManager.Instance.Products.Products) text.AppendLine(GameLanguage.ProductName(p.id,p.displayName) + " | " + p.price.ToString("N0") + " VND | Trên kệ: " + p.stock);
            inventoryText.text = text.ToString();
        }
        void Start() {
            if (GameManager.Instance != null) { service = GameManager.Instance.Products; service.OnProductsChanged += RefreshInventory; }
            CloseInventory(); RefreshInventory();
        }
        ProductService service;
        void OnDestroy() { if (service != null) service.OnProductsChanged -= RefreshInventory; }
        void Update() { if(GameManager.Instance && GameManager.Instance.GetComponent<BusinessCampaign>())return; if (!MainMenuUI.IsOpen && Time.timeScale>0 && Input.GetKeyDown(KeyCode.I)){var campaign=GameManager.Instance?GameManager.Instance.GetComponent<BusinessCampaign>():null;if(campaign && campaign.Data.started){campaign.UI.Show("overview");return;}Toggle();} }
        void OnGUI()
        {
            if(GameManager.Instance && GameManager.Instance.GetComponent<BusinessCampaign>())return;
            global::TechStorePreviewTheme.Apply();
            if (!visible || GameManager.Instance == null) return;
            GUILayout.BeginArea(new Rect(Screen.width - 360, 20, 345, Mathf.Min(500, Screen.height - 40)), GUI.skin.box);
            GUILayout.Label("KHO HÀNG - Nhấn I để đóng");
            scroll = GUILayout.BeginScrollView(scroll);
            foreach (var p in GameManager.Instance.Products.Products) {
                GUILayout.Label(GameLanguage.ProductName(p.id,p.displayName) + " | " + p.price.ToString("N0") + " VND | Trên kệ: " + p.stock);
                if (MainMenuUI.IsOpen) {
                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button("Nhập thêm 1")) GameManager.Instance.Restock(p.id);
                    if (GUILayout.Button("Giá +10.000") && p.price <= int.MaxValue - 10000) GameManager.Instance.Products.UpdatePrice(p.id, p.price + 10000);
                    if (GUILayout.Button("Giá -10.000") && p.price > 10000) GameManager.Instance.Products.UpdatePrice(p.id, p.price - 10000);
                    GUILayout.EndHorizontal();
                }
            }
            GUILayout.EndScrollView(); GUILayout.EndArea();
        }
    }
}

