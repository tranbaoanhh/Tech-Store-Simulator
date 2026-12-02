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
        if(campaign && campaign.balance){var names=new System.Collections.Generic.Dictionary<string,string>{{"mouse","Chuột chơi game"},{"keyboard","Bàn phím chơi game"},{"ssd","Ổ SSD 1 TB"},{"ram","RAM DDR4 16 GB"},{"monitor","Màn hình 144 Hz"},{"laptop","Máy tính xách tay"},{"cpu","Bộ xử lý CPU"},{"gpu","Card đồ họa"},{"mainboard","Bo mạch chủ"},{"psu","Bộ nguồn"},{"pc","Máy tính hoàn chỉnh"},{"accessory","Phụ kiện"}};foreach(var product in campaign.balance.catalog)if(names.TryGetValue(product.id,out string name))product.title=name;foreach(var item in campaign.balance.furniture){item.title=item.id=="small_shelf"?"Kệ trưng bày nhỏ":item.id=="shelf"?"Kệ trưng bày lớn":System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(item.id.Replace("_"," ").Replace("-"," "));item.purpose=item.kind==FurnitureKind.Checkout?"Quầy thanh toán cố định":item.kind==FurnitureKind.Computer?"Dùng để quản lý cửa hàng":item.id=="small_shelf"?"Kệ nhỏ ba tầng, chứa tối đa 12 sản phẩm khác loại":item.kind==FurnitureKind.Shelf||item.kind==FurnitureKind.Cabinet?"Kệ lớn bốn tầng, chứa tối đa 24 sản phẩm khác loại":item.kind==FurnitureKind.RepairBench?"Bảo trì nội thất đã sở hữu":"Bổ sung và trang trí nội thất cửa hàng";}EditorUtility.SetDirty(campaign.balance);}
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
