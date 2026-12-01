using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TechStoreSimulator;
[InitializeOnLoad]
public static class PauseMenuInstaller
{
    public static void Install()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/TechStore.unity");
        if(!Object.FindFirstObjectByType<TechStoreMainMenuCanvas>())Object.FindFirstObjectByType<GameManager>().gameObject.AddComponent<TechStoreMainMenuCanvas>();
        var campaign=Object.FindFirstObjectByType<BusinessCampaign>();
        if(campaign && campaign.balance){var names=new System.Collections.Generic.Dictionary<string,string>{{"mouse","Gaming Mouse"},{"keyboard","Gaming Keyboard"},{"ssd","1 TB SSD"},{"ram","16 GB RAM"},{"monitor","144 Hz Monitor"},{"laptop","Laptop"},{"cpu","CPU"},{"gpu","GPU"},{"mainboard","Motherboard"},{"psu","Power Supply"},{"pc","Complete PC"},{"accessory","Accessories"}};foreach(var product in campaign.balance.catalog)if(names.TryGetValue(product.id,out string name))product.title=name;foreach(var item in campaign.balance.furniture){item.title=System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(item.id.Replace("_"," ").Replace("-"," "));item.purpose=item.kind==FurnitureKind.Checkout?"Serve customers at checkout":item.kind==FurnitureKind.Computer?"Access store management":item.kind==FurnitureKind.Shelf||item.kind==FurnitureKind.Cabinet?"Increase storage capacity":item.kind==FurnitureKind.RepairBench?"Maintain owned furniture":"Furnish and decorate your store";}EditorUtility.SetDirty(campaign.balance);}
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());AssetDatabase.SaveAssets();
        Debug.Log("PAUSE_MENU_SCENE_SAVED");
    }
    static double deadline;
    static PauseMenuInstaller(){if(SessionState.GetBool("PauseTests.Active",false)){deadline=EditorApplication.timeSinceStartup+90;Hook();}}
    static void Hook(){EditorApplication.playModeStateChanged+=state=>{if(state==PlayModeStateChange.EnteredPlayMode){var gameView=EditorWindow.GetWindow(System.Type.GetType("UnityEditor.GameView,UnityEditor"));gameView.Show();gameView.Focus();Object.FindFirstObjectByType<GameManager>().gameObject.AddComponent<PauseMenuRuntimeTests>();}};Application.logMessageReceived+=(text,trace,type)=>{if(type==LogType.Exception || type==LogType.Error)PauseMenuRuntimeTests.Failure=text;};EditorApplication.update+=Poll;}
    static void End(int code){SessionState.SetBool("PauseTests.Active",false);EditorApplication.Exit(code);}

    public static void Test()
    {
        Install();SessionState.SetBool("PauseTests.Active",true);deadline=EditorApplication.timeSinceStartup+100;Hook();EditorApplication.isPlaying=true;
    }
    static void Poll()
    {
        if(PauseMenuRuntimeTests.Failure!=null){Debug.Log("PAUSE_TEST_FAILURE: "+PauseMenuRuntimeTests.Failure);End(1);}
        if(PauseMenuRuntimeTests.Finished)End(0);
        if(EditorApplication.timeSinceStartup>deadline){Debug.LogError("Pause tests timed out");End(2);}
    }
}
