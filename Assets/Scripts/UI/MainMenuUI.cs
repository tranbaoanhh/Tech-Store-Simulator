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
        string message = "Chọn Trò chơi mới hoặc Tiếp tục";
        public bool UseCanvasMenu { get; set; }
        public bool HasStarted => started;
        public bool AtMainMenu {get;private set;} = true;
        float resumeScale=1; 
        public void ReturnToMainMenu(){AtMainMenu=true;SetOpen(true);}
        public void PauseGame(){AtMainMenu=false;SetOpen(true);}
        public bool HasSave => saves.Exists;
        public string Message => message;
        public void NewGame(){if(initial==null)return;var c=GetComponent<BusinessCampaign>();if(c){c.UI.Show("intro");return;}GameManager.Instance.Restore(initial);started=true;AtMainMenu=false;SetOpen(false);}
        public void BeginAcceptedCampaign(){if(initial==null)return;GameManager.Instance.Restore(initial);GetComponent<BusinessCampaign>().Begin();started=true;AtMainMenu=false;SetOpen(false);GetComponent<BusinessCampaign>().UI.Close();}
        public void ContinueGame(){Load();}
        public void SaveGame(){if(started)saves.Save(GameManager.Instance.Capture(),out message);}
        public void ResumeGame(){if(started)SetOpen(false);}
        public void OpenInventory(){var c=GetComponent<BusinessCampaign>();if(c && c.Data.started)c.UI.Show("overview");else GameManager.Instance.GetComponent<InventoryUI>().Toggle();}
        public void OpenAssembly()
        {
            if(!started)return;
            if(assemblyHost)return;
            SetOpen(false);Time.timeScale=0f;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
            assemblyHost=new GameObject("Store Assembly Workbench");
            var controller=assemblyHost.AddComponent<global::AssemblyController>();
            var assembly=assemblyHost.AddComponent<global::PCAssemblyUI>();assembly.controller=controller;assembly.useSupplierCatalog=true;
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
            if(Input.GetKeyDown(KeyCode.Escape))HandleEscape();
        }
        public void HandleEscape(){
            var activeCampaign=GetComponent<BusinessCampaign>();if(activeCampaign && activeCampaign.UIOpen){activeCampaign.UI.Close();return;}
            var pause=FindFirstObjectByType<global::TechStoreMainMenuCanvas>();
            if(IsOpen){if(pause && pause.Back())return;if(started){AtMainMenu=false;SetOpen(false);}return;}
            var map=FindFirstObjectByType<global::TechStoreMiniMap>();if(map && map.Expanded){map.SetExpanded(false);return;}
            var campaign=GetComponent<BusinessCampaign>();if(campaign && campaign.UIOpen){campaign.UI.Close();return;}
            var furniture=GetComponent<FurnitureShop>();if(furniture && (furniture.Building||furniture.LastCancelFrame==Time.frameCount)){furniture.CancelBuild();return;}
            if(assemblyHost){Destroy(assemblyHost);if(assemblyCanvas)Destroy(assemblyCanvas);Time.timeScale=1;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;return;}
            var inventory=GetComponent<InventoryUI>();
            if(inventory && inventory.IsVisible){inventory.CloseInventory();return;}
            if(started)PauseGame();
        }
        void SetOpen(bool value)
        {
            if(value)StoreUIInput.EnsureEventSystem();
            if(value==IsOpen){StoreUIInput.RefreshCursor();return;}
            if(value){resumeScale=started?Time.timeScale:1;}
            IsOpen=value;Time.timeScale=value?0:resumeScale;
            StoreUIInput.RefreshCursor();

        }
        void Load()
        {
            if (!saves.Load(out StoreSave data, out message)) return;
            GetComponent<BusinessCampaign>()?.UI.Close();GameManager.Instance.Restore(data); started = true; AtMainMenu=false; SetOpen(false);
        }
        void OnDestroy() { IsOpen = false; Time.timeScale = 1f; Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
        void OnGUI()
        {
            global::TechStorePreviewTheme.Apply();
            if (!IsOpen || initial == null || UseCanvasMenu) return;
            var rect = new Rect((Screen.width - 380) / 2f, Mathf.Max(5, (Screen.height - 530) / 2f), 380, 530);
            GUILayout.BeginArea(rect, GUI.skin.box);
            GUILayout.Label("MÔ PHỎNG CỬA HÀNG CÔNG NGHỆ");
            if (GUILayout.Button("Trò chơi mới", GUILayout.Height(40))) { NewGame(); }
            GUI.enabled = saves.Exists;
            if (GUILayout.Button("Tiếp tục", GUILayout.Height(40))) Load();
            GUI.enabled = started;
            if (GUILayout.Button("Lưu trò chơi", GUILayout.Height(40))) saves.Save(GameManager.Instance.Capture(), out message);
            GUI.enabled = saves.Exists;
            if (GUILayout.Button("Tải trò chơi", GUILayout.Height(40))) Load();
            GUI.enabled = started;
            if (GUILayout.Button("Tiếp tục chơi", GUILayout.Height(40))) SetOpen(false);
            if (GUILayout.Button("Kho hàng / Quản lý kệ", GUILayout.Height(30))) GameManager.Instance.GetComponent<InventoryUI>().Toggle();
            if (GUILayout.Button("Lắp ráp PC (ESC để đóng)", GUILayout.Height(30))) {
                SetOpen(false); Time.timeScale = 0f; Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
                assemblyHost = new GameObject("Store Assembly Workbench");
                var controller = assemblyHost.AddComponent<global::AssemblyController>();
                assemblyHost.AddComponent<global::PCAssemblyUI>().controller = controller;
            }
            GUI.enabled = true;
            if (GUILayout.Button("Thoát trò chơi", GUILayout.Height(40))) {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
            GUILayout.Label(message);
            GUILayout.Label("ESC: menu | I: kho hàng");
            GUILayout.EndArea();
        }
    }
}

