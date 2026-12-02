using System;
using System.IO;
using System.Linq;
using TechStoreSimulator;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

public static class TechStoreFurnitureInstaller
{
    const string Folder="Assets/TechStoreVisuals/Furniture";
    static Material navy,white,metal,cyan,glass,green;
    public static void FinalizeScene(){EditorSceneManager.OpenScene("Assets/Scenes/TechStore.unity");var campaign=Object.FindFirstObjectByType<BusinessCampaign>();if(!campaign.GetComponent<FurnitureRuntimeEvidence>())campaign.gameObject.AddComponent<FurnitureRuntimeEvidence>();EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());AssetDatabase.SaveAssets();TechStoreMainUpgrade.Validate();ValidateAssets();}
    public static void Build(){FinalizeScene();TechStoreMainUpgrade.BuildWindows();}
    static void ValidateAssets(){var duplicates=Directory.GetFiles("Assets","*.meta",SearchOption.AllDirectories).Select(p=>new{path=p,guid=File.ReadLines(p).FirstOrDefault(l=>l.StartsWith("guid: "))}).Where(x=>x.guid!=null).GroupBy(x=>x.guid).Where(g=>g.Count()>1).ToArray();if(duplicates.Length>0)throw new Exception("Duplicate asset GUIDs");int missing=0;foreach(var renderer in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include,FindObjectsSortMode.None))missing+=renderer.sharedMaterials.Count(m=>!m);if(missing>0)throw new Exception("Missing scene materials");if(!EditorBuildSettings.scenes.Any(s=>s.enabled&&s.path=="Assets/Scenes/TechStore.unity"))throw new Exception("Main scene absent from build");File.WriteAllText("Docs/FurnitureShop/validation.txt",$"Project={Application.dataPath}\nScene=Assets/Scenes/TechStore.unity\nDuplicateGUIDGroups={duplicates.Length}\nMissingSceneMaterials={missing}\nMainSceneEnabled=True\n");}
    [MenuItem("Tools/Tech Store/Furniture/Install Into Current Main Scene")]
    public static void Install()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Stop Play Mode first");
        const string scene="Assets/Scenes/TechStore.unity";Directory.CreateDirectory("Backups/FurnitureSceneSnapshots");File.Copy(scene,"Backups/FurnitureSceneSnapshots/TechStore-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".unity");
        EditorSceneManager.OpenScene(scene);Directory.CreateDirectory(Folder);AssetDatabase.Refresh();
        navy=Mat("PremiumNavy");white=Mat("PorcelainWhite");metal=Mat("BrushedSteel");cyan=Mat("SoftCyan");glass=AssetDatabase.LoadAssetAtPath<Material>("Assets/TechStoreVisuals/Materials/ArchitecturalGlass.mat");if(!glass)glass=white;
        green=AssetDatabase.LoadAssetAtPath<Material>(Folder+"/Foliage.mat");if(!green){green=new Material(Shader.Find("Universal Render Pipeline/Lit"));green.color=new Color(.15f,.4f,.23f);AssetDatabase.CreateAsset(green,Folder+"/Foliage.mat");}
        var c=Object.FindFirstObjectByType<BusinessCampaign>();if(!c)throw new Exception("Existing campaign required");if(!c.GetComponent<FurnitureShop>())c.gameObject.AddComponent<FurnitureShop>();
        var definitions=new[]{
            D("table","Bàn làm việc",FurnitureKind.Table,450000,new Vector3(1,.85f,.6f),"Bổ sung nội thất cho cửa hàng"),
            D("chair","Ghế văn phòng",FurnitureKind.Chair,350000,new Vector3(.5f,.95f,.5f),"Nội thất văn phòng"),
            D("small_shelf","Kệ trưng bày nhỏ",FurnitureKind.Shelf,500000,new Vector3(1.25f,1.25f,.65f),"Kệ nhỏ ba tầng, chứa tối đa 12 sản phẩm khác loại"),
            D("shelf","Kệ trưng bày lớn",FurnitureKind.Shelf,900000,new Vector3(2.4f,2.1f,.85f),"Kệ lớn bốn tầng, chứa tối đa 24 sản phẩm khác loại"),
            D("cabinet","Tủ kính trưng bày",FurnitureKind.Cabinet,1600000,new Vector3(1.6f,2f,.7f),"Tủ kính lớn, chứa tối đa 24 sản phẩm khác loại",2),
            D("checkout","Quầy thanh toán",FurnitureKind.Checkout,1800000,new Vector3(.9f,1,.5f),"Nhấn E để sử dụng khi cửa hàng đóng cửa"),
            D("computer","Máy tính quản lý",FurnitureKind.Computer,2500000,new Vector3(.7f,1.35f,.5f),"Mở trang quản lý và cửa hàng trực tuyến"),
            D("repair","Bàn bảo trì",FurnitureKind.RepairBench,1500000,new Vector3(.9f,.95f,.5f),"Sửa máy tính và quầy thanh toán"),
            D("tools","Xe dụng cụ",FurnitureKind.Tools,700000,new Vector3(.5f,1,.4f),"Giảm 50% chi phí và thời gian bảo trì"),
            D("lamp","Đèn LED đứng",FurnitureKind.Light,420000,new Vector3(.3f,1.9f,.3f),"Ánh sáng trung tính"),
            D("plant","Cây trang trí",FurnitureKind.Plant,200000,new Vector3(.4f,1.1f,.4f),"Tăng 1 điểm thoải mái, tối đa theo giới hạn"),
            D("decor","Tượng trang trí",FurnitureKind.Decoration,300000,new Vector3(.35f,1.15f,.3f),"Tăng 1 điểm thoải mái, tối đa theo giới hạn"),
            D("premium","Tủ trưng bày cao cấp",FurnitureKind.Cabinet,4500000,new Vector3(.8f,1.6f,.45f),"Tăng 2 sức chứa và 2 điểm thoải mái",4)};
        foreach(var d in definitions){var root=Model(d);d.prefab=PrefabUtility.SaveAsPrefabAsset(root,Folder+"/"+d.id+".prefab");d.icon=Icon(root,d.id);Object.DestroyImmediate(root);}
        c.balance.furniture=definitions;EditorUtility.SetDirty(c.balance);EditorUtility.SetDirty(c);EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Docs/FurnitureShop");File.WriteAllText("Docs/FurnitureShop/install-result.txt",$"Project={Application.dataPath}\nScene={scene}\nUnity={Application.unityVersion}\nAPI={SystemInfo.graphicsDeviceType}\nDefinitions={definitions.Length}\nAll prefabs/icons={definitions.All(d=>d.prefab&&d.icon)}\n");
    }
    static FurnitureDefinition D(string id,string title,FurnitureKind kind,int price,Vector3 size,string purpose,int level=1)=>new FurnitureDefinition{id=id,title=title,kind=kind,price=price,size=size,purpose=purpose,unlockLevel=level,comfort=kind==FurnitureKind.Plant||kind==FurnitureKind.Decoration?1:id=="premium"?2:0};
    static Material Mat(string n)=>AssetDatabase.LoadAssetAtPath<Material>("Assets/TechStoreVisuals/Premium/"+n+".mat");
    static GameObject Part(Transform root,string name,Vector3 p,Vector3 s,Material m,PrimitiveType type=PrimitiveType.Cube){var go=GameObject.CreatePrimitive(type);go.name=name;go.transform.SetParent(root,false);go.transform.localPosition=p;go.transform.localScale=s;go.GetComponent<Renderer>().sharedMaterial=m;Object.DestroyImmediate(go.GetComponent<Collider>());return go;}
    static GameObject Model(FurnitureDefinition d)
    {
        var go=new GameObject(d.title);var t=go.transform;var s=d.size;float w=s.x,h=s.y,z=s.z;var collider=go.AddComponent<BoxCollider>();collider.size=s;collider.center=Vector3.up*h/2;
        void P(string n,float x,float y,float zz,float a,float b,float c,Material m)=>Part(t,n,new Vector3(x,y,zz),new Vector3(a,b,c),m);
        void Legs(float top){foreach(int x in new[]{-1,1})foreach(int zz in new[]{-1,1})P("Steel leg",x*(w/2-.045f),top/2,zz*(z/2-.045f),.045f,top,.045f,metal);}
        switch(d.kind){
            case FurnitureKind.Table:case FurnitureKind.RepairBench:case FurnitureKind.Computer:
                float desk=d.kind==FurnitureKind.Computer?.76f:h-.06f;Legs(desk);P("Worktop",0,desk,0,w,.06f,z,white);
                if(d.kind==FurnitureKind.Computer){P("Monitor stand",0,.9f,.1f,.04f,.24f,.05f,metal);P("Monitor",0,1.13f,.1f,w*.85f,.4f,.055f,navy);P("Display",0,1.13f,.067f,w*.76f,.32f,.01f,cyan);P("Keyboard",0,.81f,-.12f,.42f,.035f,.12f,navy);for(int i=0;i<10;i++)P("Keys",-.19f+i*.04f,.833f,-.12f,.023f,.009f,.07f,white);}
                if(d.kind==FurnitureKind.RepairBench){P("Antistatic pad",0,h-.015f,0,w*.6f,.015f,z*.7f,cyan);P("Diagnostic unit",w*.32f,h-.01f,z*.25f,.13f,.02f,.12f,navy);}break;
            case FurnitureKind.Chair:Legs(.43f);P("Seat",0,.45f,0,w,.07f,z,navy);P("Backrest",0,.72f,z/2-.04f,w,.46f,.07f,navy);break;
            case FurnitureKind.Shelf:case FurnitureKind.Cabinet:{
                Legs(h);int tiers=d.id=="small_shelf"?3:4;for(int i=0;i<tiers;i++)P("Shelf tier",0,.05f+i*(h-.1f)/Mathf.Max(1,tiers-1),0,w,.04f,z,white);P("Back panel",0,h/2,z/2-.025f,w,h,.04f,navy);if(d.kind==FurnitureKind.Cabinet)P("Glass front",0,h/2,-z/2+.01f,w-.08f,h-.1f,.018f,glass);P("Cyan trim",0,h-.02f,-z/2,w,.025f,.025f,cyan);break;}
            case FurnitureKind.Checkout:P("Counter body",0,h/2,0,w,h,z,navy);P("Countertop",0,h-.025f,0,w,.05f,z,white);P("Terminal",w*.24f,h-.015f,-z*.15f,.16f,.025f,.15f,cyan);P("Payment trim",0,h*.7f,-z/2-.002f,w*.75f,.025f,.01f,cyan);break;
            case FurnitureKind.Tools:P("Tool cart",0,h*.4f,0,w,h*.8f,z,navy);for(int i=0;i<4;i++){P("Drawer",0,.13f+i*.17f,-z/2-.001f,w*.85f,.12f,.015f,metal);P("Handle",0,.13f+i*.17f,-z/2-.012f,w*.3f,.018f,.018f,navy);}P("Tool surface",0,h-.04f,0,w,.08f,z,white);for(int i=0;i<3;i++)P("Technician tool",-.15f+i*.15f,h-.015f,0,.035f,.02f,.23f,cyan);break;
            case FurnitureKind.Light:Part(t,"Base",new Vector3(0,.025f,0),new Vector3(w,.05f,z),metal,PrimitiveType.Cylinder);P("Stem",0,h/2,0,.035f,h,.035f,metal);P("LED diffuser",0,h-.25f,0,.075f,.5f,.075f,white);var l=new GameObject("Neutral luminaire");l.transform.SetParent(t,false);l.transform.localPosition=new Vector3(0,h-.2f,0);var light=l.AddComponent<Light>();light.range=4;light.intensity=1.5f;light.shadows=LightShadows.None;break;
            case FurnitureKind.Plant:Part(t,"Ceramic pot",new Vector3(0,.18f,0),new Vector3(w,.36f,z),white,PrimitiveType.Cylinder);P("Stem",0,.65f,0,.04f,.7f,.04f,metal);for(int i=0;i<4;i++)Part(t,"Leaf crown",new Vector3(Mathf.Sin(i*2)*.06f,.5f+i*.13f,Mathf.Cos(i*2)*.05f),new Vector3(w*.7f,.3f,z*.65f),green,PrimitiveType.Sphere);break;
            default:P("Plinth",0,h*.3f,0,w,h*.6f,z,white);Part(t,"Tech sculpture",new Vector3(0,h*.8f,0),new Vector3(w*.7f,h*.38f,z*.7f),metal,PrimitiveType.Sphere);break;
        }return go;
    }
    static Sprite Icon(GameObject model,string id)
    {
        foreach(var t in model.GetComponentsInChildren<Transform>())t.gameObject.layer=31;var cameraObject=new GameObject("Furniture icon camera");var camera=cameraObject.AddComponent<Camera>();camera.cullingMask=1<<31;camera.backgroundColor=new Color(.08f,.12f,.17f);camera.clearFlags=CameraClearFlags.SolidColor;camera.orthographic=true;
        var bounds=new Bounds(model.transform.position,Vector3.zero);foreach(var r in model.GetComponentsInChildren<Renderer>())bounds.Encapsulate(r.bounds);camera.orthographicSize=Mathf.Max(bounds.size.y,bounds.size.x)*.7f;camera.transform.position=bounds.center+new Vector3(3,2,-4);camera.transform.LookAt(bounds.center);
        var rt=new RenderTexture(192,160,24);var previous=RenderTexture.active;camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;var image=new Texture2D(192,160,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,192,160),0,0);image.Apply();string path=Folder+"/"+id+".png";File.WriteAllBytes(path,image.EncodeToPNG());RenderTexture.active=previous;camera.targetTexture=null;rt.Release();Object.DestroyImmediate(rt);Object.DestroyImmediate(image);Object.DestroyImmediate(cameraObject);AssetDatabase.ImportAsset(path);var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
