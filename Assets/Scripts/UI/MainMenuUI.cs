using UnityEngine;
namespace TechStoreSimulator
{
    public class MainMenuUI : MonoBehaviour
    {
        public static bool IsOpen { get; private set; }
        readonly SaveGameService saves = new SaveGameService();
        StoreSave initial;
        bool started;
        GameObject assemblyHost, assemblyCanvas;
        string message = "Chon New Game hoac Continue Game";
        System.Collections.IEnumerator Start()
        {
            yield return null; // Capture after every product display has registered.
            if (GameManager.Instance == null) yield break;
            initial = GameManager.Instance.Capture();
            SetOpen(true);
        }
        void Update() {
            if (assemblyHost != null) { assemblyCanvas = GameObject.Find("PCAssemblyCanvas"); }
            if (Input.GetKeyDown(KeyCode.Escape) && started) {
                if (assemblyHost != null) { Destroy(assemblyHost); if (assemblyCanvas != null) Destroy(assemblyCanvas); }
                SetOpen(!IsOpen);
            }
        }
        void SetOpen(bool value)
        {
            IsOpen = value;
            Time.timeScale = value ? 0f : 1f;
            Cursor.lockState = value ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = value;
        }
        void Load()
        {
            if (!saves.Load(out StoreSave data, out message)) return;
            GameManager.Instance.Restore(data); started = true; SetOpen(false);
        }
        void OnDestroy() { IsOpen = false; Time.timeScale = 1f; Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
        void OnGUI()
        {
            if (!IsOpen || initial == null) return;
            var rect = new Rect((Screen.width - 380) / 2f, Mathf.Max(5, (Screen.height - 530) / 2f), 380, 530);
            GUILayout.BeginArea(rect, GUI.skin.box);
            GUILayout.Label("TECH STORE SIMULATOR");
            if (GUILayout.Button("New Game", GUILayout.Height(40))) { GameManager.Instance.Restore(initial); started = true; SetOpen(false); }
            GUI.enabled = saves.Exists;
            if (GUILayout.Button("Continue Game", GUILayout.Height(40))) Load();
            GUI.enabled = started;
            if (GUILayout.Button("Save Game", GUILayout.Height(40))) saves.Save(GameManager.Instance.Capture(), out message);
            GUI.enabled = saves.Exists;
            if (GUILayout.Button("Load Game", GUILayout.Height(40))) Load();
            GUI.enabled = started;
            if (GUILayout.Button("Resume Game", GUILayout.Height(40))) SetOpen(false);
            if (GUILayout.Button("Inventory / Quan ly ke", GUILayout.Height(30))) GameManager.Instance.GetComponent<InventoryUI>().Toggle();
            if (GUILayout.Button("Lap rap PC (Esc de dong)", GUILayout.Height(30))) {
                SetOpen(false); Time.timeScale = 0f; Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
                assemblyHost = new GameObject("Store Assembly Workbench");
                var controller = assemblyHost.AddComponent<global::AssemblyController>();
                assemblyHost.AddComponent<global::PCAssemblyUI>().controller = controller;
            }
            GUI.enabled = true;
            if (GUILayout.Button("Exit Game", GUILayout.Height(40))) {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
            GUILayout.Label(message);
            GUILayout.Label("Esc: menu | I: inventory");
            GUILayout.EndArea();
        }
    }
}
