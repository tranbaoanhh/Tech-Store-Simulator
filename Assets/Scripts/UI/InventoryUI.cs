using UnityEngine;
namespace TechStoreSimulator
{
    public class InventoryUI : MonoBehaviour
    {
        bool visible;
        Vector2 scroll;
        public void Toggle() { visible = !visible; }
        void Update() { if (Input.GetKeyDown(KeyCode.I)) visible = !visible; }
        void OnGUI()
        {
            if (!visible || GameManager.Instance == null) return;
            GUILayout.BeginArea(new Rect(Screen.width - 360, 20, 345, Mathf.Min(500, Screen.height - 40)), GUI.skin.box);
            GUILayout.Label("INVENTORY - I de dong");
            scroll = GUILayout.BeginScrollView(scroll);
            foreach (var p in GameManager.Instance.Products.Products) {
                GUILayout.Label(p.displayName + " | " + p.price.ToString("N0") + " VND | Ton: " + p.stock);
                if (MainMenuUI.IsOpen) {
                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button("Nhap +1")) GameManager.Instance.Restock(p.id);
                    if (GUILayout.Button("Gia +10,000") && p.price <= int.MaxValue - 10000) GameManager.Instance.Products.UpdatePrice(p.id, p.price + 10000);
                    if (GUILayout.Button("Gia -10,000") && p.price > 10000) GameManager.Instance.Products.UpdatePrice(p.id, p.price - 10000);
                    GUILayout.EndHorizontal();
                }
            }
            GUILayout.EndScrollView(); GUILayout.EndArea();
        }
    }
}
