using UnityEngine;
namespace TechStoreSimulator
{
    public class MainMenuUI : MonoBehaviour
    {
        public static bool IsOpen { get; private set; }
        SaveGameService saves = new SaveGameService();
        StoreSave initial;
        bool started;
        GameObject assemblyHost, assemblyCanvas;
        string message = "Chon New Game hoac Continue Game";
        public bool UseCanvasMenu { get; set; }
        public bool HasStarted => started;
        public bool HasSave => saves.Exists;
        public string Message => message;
        public void NewGame(){if(initial==null)return;var c=GetComponent<BusinessCampaign>();if(c){c.UI.Show("intro");return;}GameManager.Instance.Restore(initial);started=true;SetOpen(false);}
        public void BeginAcceptedCampaign(){if(initial==null)return;GameManager.Instance.Restore(initial);GetComponent<BusinessCampaign>().Begin();started=true;SetOpen(false);GetComponent<BusinessCampaign>().UI.Close();}
        public void ContinueGame(){Load();}
        public void SaveGame(){if(started)saves.Save(GameManager.Instance.Capture(),out message);}
        public void ResumeGame(){if(started)SetOpen(false);}
        public void OpenInventory(){var c=GetComponent<BusinessCampaign>();if(c && c.Data.started)c.UI.Show("overview");else GameManager.Instance.GetComponent<InventoryUI>().Toggle();}
        public void OpenAssembly()
        {
            if(!started)return;
            var campaign=GetComponent<BusinessCampaign>();if(campaign && campaign.Data.started && campaign.Data.level<3){campaign.Tell("Lắp ráp PC mở khóa từ cấp 3; chưa triển khai nâng cấp trong checkpoint này.");return;}
            SetOpen(false);Time.timeScale=0f;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
            assemblyHost=new GameObject("Store Assembly Workbench");
            var controller=assemblyHost.AddComponent<global::AssemblyController>();
            assemblyHost.AddComponent<global::PCAssemblyUI>().controller=controller;
        }
        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
#else
            Application.Quit();
#endif
        }
        System.Collections.IEnumerator Start()
        {
            yield return null; // Capture after every product display has registered.
            if (GameManager.Instance == null) yield break;
            if(GetComponent<BusinessCampaign>())saves=new SaveGameService(System.IO.Path.Combine(Application.persistentDataPath,"tech-store-campaign-v2.json"));
            initial = GameManager.Instance.Capture();
            SetOpen(true);
        }
        void Update() {
            var campaign=GetComponent<BusinessCampaign>();if(campaign && campaign.UIOpen && Input.GetKeyDown(KeyCode.Escape)){campaign.UI.Close();return;}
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
            global::TechStorePreviewTheme.Apply();
            if (!IsOpen || initial == null || UseCanvasMenu) return;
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

