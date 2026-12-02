using System;
using System.IO;
using System.Linq;
using TMPro;
using TechStoreSimulator;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

public static class TechStoreCampaignInstaller
{
    static Transform root;static Material wall,metal,navy,glass,cardboard;
    const string Scene="Assets/Scenes/TechStore.unity",Folder="Assets/TechStoreVisuals/Business";
    [MenuItem("Tools/Tech Store/Full Game/Install Startup Campaign")]
    public static void Install()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play Mode first.");
        Directory.CreateDirectory("Backups/CampaignSceneSnapshots");File.Copy(Scene,"Backups/CampaignSceneSnapshots/TechStore-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".unity");
        var scene=EditorSceneManager.OpenScene(Scene);if(!GameObject.Find("__TS_PremiumDistrict__"))throw new Exception("Existing premium district required.");
        if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/TechStoreVisuals","Business");
        wall=Load("PorcelainWhite");metal=Load("BrushedSteel");navy=Load("PremiumNavy");glass=AssetDatabase.LoadAssetAtPath<Material>("Assets/TechStoreVisuals/Materials/ArchitecturalGlass.mat");
        cardboard=AssetDatabase.LoadAssetAtPath<Material>("Assets/TechStoreVisuals/Materials/Warehouse_Packaging.mat");
        var old=GameObject.Find("__TS_StartupStore__");if(old)Object.DestroyImmediate(old);root=new GameObject("__TS_StartupStore__").transform;
        BusinessCampaign.HideLegacyDisplayFixtures();
        var manager=Object.FindFirstObjectByType<GameManager>();var campaign=manager.GetComponent<BusinessCampaign>()??manager.gameObject.AddComponent<BusinessCampaign>();
        if(!manager.GetComponent<global::CampaignRuntimeEvidence>())manager.gameObject.AddComponent<global::CampaignRuntimeEvidence>();
        campaign.checkoutPoint=new Vector3(-18.4f,0,.6f);
        var balance=AssetDatabase.LoadAssetAtPath<BusinessBalance>("Assets/Settings/BusinessBalance.asset");if(!balance){balance=ScriptableObject.CreateInstance<BusinessBalance>();AssetDatabase.CreateAsset(balance,"Assets/Settings/BusinessBalance.asset");}campaign.balance=balance;
        foreach(var customer in Object.FindObjectsByType<CustomerAI>(FindObjectsInactive.Include,FindObjectsSortMode.None))Object.DestroyImmediate(customer.gameObject);
        // Store expansion upgrades grow the active selling shop; they do not unlock the adjacent showroom.
        foreach(var door in Object.FindObjectsByType<TechStoreSlidingDoors>(FindObjectsSortMode.None))door.requiresPaidExpansion=false;
        Box("Startup floor 42m2",new Vector3(-19.5f,-.15f,.5f),new Vector3(7,.3f,6),wall,true,true);
        Box("Startup left wall",new Vector3(-23,1.9f,.5f),new Vector3(.12f,3.8f,6),wall,true);
        Box("Startup right wall",new Vector3(-16,1.9f,.5f),new Vector3(.12f,3.8f,6),wall,true);
        Box("Startup back wall",new Vector3(-19.5f,1.9f,3.5f),new Vector3(7,3.8f,.12f),wall,true);
        var ceiling=Box("Startup ceiling",new Vector3(-19.5f,3.85f,.5f),new Vector3(7,.12f,6),wall,true);ceiling.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        Box("Startup facade glass",new Vector3(-21.6f,1.8f,-2.5f),new Vector3(2.8f,3.6f,.045f),glass,true);
        Box("Startup facade glass",new Vector3(-17.15f,1.8f,-2.5f),new Vector3(1.7f,3.6f,.045f),glass,true);
        var header=Box("Startup fascia",new Vector3(-19.5f,3.45f,-2.53f),new Vector3(7,.7f,.1f),navy,true);Sign("Startup store","CỬA HÀNG CÔNG NGHỆ",new Vector3(-19.5f,3.45f,-2.6f),new Vector2(4.1f,.5f),5);
        var entry=new GameObject("Startup automatic door");entry.transform.SetParent(root,false);entry.transform.position=new Vector3(-19,0,-2.5f);var doors=entry.AddComponent<TechStoreSlidingDoors>();
        doors.left=Box("Startup left door",new Vector3(-19.47f,1.3f,-2.5f),new Vector3(.92f,2.6f,.05f),glass,true).transform;doors.right=Box("Startup right door",new Vector3(-18.53f,1.3f,-2.5f),new Vector3(.92f,2.6f,.05f),glass,true).transform;
        foreach(var door in new[]{doors.left,doors.right}){door.GetComponent<NavMeshModifier>().ignoreFromBuild=true;GameObjectUtility.SetStaticEditorFlags(door.gameObject,0);}
        var counter=Box("Startup checkout",new Vector3(-17,.5f,1.2f),new Vector3(1.35f,1,.55f),navy,true);Action(counter,BusinessStation.Kind.Checkout);var checkoutObstacle=counter.AddComponent<NavMeshObstacle>();checkoutObstacle.shape=NavMeshObstacleShape.Box;checkoutObstacle.size=Vector3.one;checkoutObstacle.center=Vector3.zero;checkoutObstacle.carving=true;checkoutObstacle.carveOnlyStationary=false;
        Sign("Checkout sign","THANH TOÁN",new Vector3(-17,.6f,.91f),new Vector2(1.2f,.22f),2);
        var monitor=Box("Management computer",new Vector3(-17,1.35f,1.2f),new Vector3(.65f,.4f,.1f),navy,true);Action(monitor,BusinessStation.Kind.Computer);Box("Computer screen",new Vector3(-17,1.35f,1.14f),new Vector3(.58f,.32f,.015f),Load("SoftCyan"));
        var open=Box("Store opening sign",new Vector3(-20.25f,1.25f,-2.56f),new Vector3(.65f,.4f,.05f),navy,true);Action(open,BusinessStation.Kind.OpenClose);Sign("Open close sign","MỞ / ĐÓNG",new Vector3(-20.25f,1.25f,-2.60f),new Vector2(.6f,.32f),2);
        Box("Receiving pad",new Vector3(-14,.015f,-4),new Vector3(2.6f,.025f,3),metal);
        Box("Receiving sign backing",new Vector3(-15.925f,1.8f,-.1f),new Vector3(.05f,.5f,1.9f),navy);Sign("Receiving area","NHẬN HÀNG",new Vector3(-15.88f,1.8f,-.1f),new Vector2(1.7f,.35f),3,270);
        var recycle=Box("Empty box recycling",new Vector3(-14,.4f,-6),new Vector3(.65f,.8f,.65f),navy,true);Action(recycle,BusinessStation.Kind.Recycle);
        campaign.boxPrefab=MakeBoxPrefab();
        foreach(var item in root.GetComponentsInChildren<Transform>(true))GameObjectUtility.SetStaticEditorFlags(item.gameObject,0);
        foreach(var offer in balance.catalog.Where(p=>new[]{"mouse","keyboard","ssd"}.Contains(p.id)))offer.icon=ProductIcon(offer.id);EditorUtility.SetDirty(balance);
        var lightObject=new GameObject("Startup indoor lighting");lightObject.transform.SetParent(root,false);lightObject.transform.position=new Vector3(-19.5f,3.4f,.5f);var light=lightObject.AddComponent<Light>();light.type=LightType.Point;light.range=8;light.intensity=5;light.shadows=LightShadows.None;
        var player=Object.FindFirstObjectByType<PlayerController>();player.transform.SetPositionAndRotation(new Vector3(-19,1.1f,-1.7f),Quaternion.identity);var playerCamera=player.GetComponentInChildren<Camera>();playerCamera.fieldOfView=75;playerCamera.nearClipPlane=.05f;playerCamera.farClipPlane=250;
        var mini=Object.FindFirstObjectByType<TechStoreMiniMap>();var regions=mini.regions.ToList();regions.RemoveAll(r=>Mathf.Abs(r.center.x+19)<.1f&&Mathf.Abs(r.center.y)<.1f);regions.Add(new StoreMapRegion{center=new Vector2(-19.5f,.5f),size=new Vector2(7,6),color=new Color(.8f,.63f,.22f)});mini.regions=regions.ToArray();
        mini.storePoint=new Vector3(-19.5f,0,.5f);mini.entryPoint=new Vector3(-19,0,-2.5f);mini.warehousePoint=campaign.loadingPoint;mini.checkoutPoint=campaign.checkoutPoint;mini.labPoint=new Vector3(-20.9f,0,-1.65f);mini.labLabel="R";mini.legend="T CỬA HÀNG   E LỐI VÀO   W NHẬN HÀNG   $ QUẦY THU NGÂN   R BÀN SỬA CHỮA";
        Bake(manager);EditorUtility.SetDirty(campaign);EditorUtility.SetDirty(mini);EditorSceneManager.SaveScene(scene,Scene);AssetDatabase.SaveAssets();TechStoreMainUpgrade.Validate();
        Directory.CreateDirectory("Docs/Campaign");File.WriteAllText("Docs/Campaign/install-result.txt",$"Project: {Application.dataPath}\nScene: {scene.path}\nUnity: {Application.unityVersion}\nAPI: {SystemInfo.graphicsDeviceType}\nStartup store: 7x6m, 3.8m walls\nShowroom preserved: {GameObject.Find("__TS_MainStore_24x28__")!=null}\n");
    }
    static Material Load(string name)=>AssetDatabase.LoadAssetAtPath<Material>("Assets/TechStoreVisuals/Premium/"+name+".mat");
    public static void AdjustCarryCamera(){var scene=EditorSceneManager.OpenScene(Scene);var camera=Object.FindFirstObjectByType<PlayerController>().GetComponentInChildren<Camera>();camera.nearClipPlane=.05f;camera.farClipPlane=250;EditorSceneManager.SaveScene(scene,Scene);}
    static GameObject Box(string name,Vector3 p,Vector3 size,Material material,bool collision=false,bool walkable=false)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(root,false);g.transform.position=p;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=material;
        if(!collision)Object.DestroyImmediate(g.GetComponent<Collider>());else if(!walkable){var mod=g.AddComponent<NavMeshModifier>();mod.overrideArea=true;mod.area=1;}GameObjectUtility.SetStaticEditorFlags(g,StaticEditorFlags.BatchingStatic);return g;
    }
    static void Action(GameObject go,BusinessStation.Kind kind,string id=null){var action=go.AddComponent<BusinessStation>();action.kind=kind;action.productId=id;}
    static void Shelf(string name,Vector3 p,Vector3 size)
    {
        var go=Box(name,p,size,navy,true);go.GetComponent<Renderer>().enabled=false;
        for(int y=0;y<3;y++)Box(name+" board",new Vector3(p.x,.25f+y*.475f,p.z),new Vector3(size.x,.05f,size.z),metal);
        for(int side=-1;side<=1;side+=2)Box(name+" post",p+new Vector3(0,0,side*(size.z*.5f-.04f)),new Vector3(.07f,1.2f,.07f),metal);
    }
    static void Slot(string id,Vector3 p,Vector3 scale)
    {
        string sourceName=id=="keyboard"?"Keyboard":id=="mouse"?"Mouse":"SSD";var source=GameObject.Find(sourceName);if(!source)throw new Exception("Missing original product: "+sourceName);
        var clone=Object.Instantiate(source,root);clone.name="Starter "+sourceName;clone.transform.position=p;clone.transform.localScale=scale;
        clone.GetComponent<ProductInteraction>().SetStarterDisplay();EditorUtility.SetDirty(clone.GetComponent<ProductInteraction>());
        var station=Box("Shelf stocking "+id,new Vector3(p.x,p.y-.23f,p.z),new Vector3(.6f,.3f,.6f),navy,true);Action(station,BusinessStation.Kind.Shelf,id);
        Sign("Shelf label "+id,id=="keyboard"?"BÀN PHÍM":id=="mouse"?"CHUỘT":"Ổ SSD",new Vector3(p.x,p.y-.23f,p.z-.31f),new Vector2(.5f,.16f),1.5f);
    }
    static void Sign(string name,string value,Vector3 p,Vector2 size,float fontSize,float yaw=0)
    {
        var go=new GameObject(name);go.transform.SetParent(root,false);go.transform.SetPositionAndRotation(p,Quaternion.Euler(0,yaw,0));var label=go.AddComponent<TextMeshPro>();label.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");label.fontSharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/TechStoreVisuals/Premium/SignTypography.mat");label.text=value;label.rectTransform.sizeDelta=size;label.fontSize=fontSize;label.enableAutoSizing=true;label.fontSizeMin=1;label.fontSizeMax=fontSize;label.alignment=TextAlignmentOptions.Center;label.color=Color.white;
    }
    static GameObject MakeBoxPrefab()
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name="DeliveryBox";g.transform.localScale=Vector3.one*.5f;g.GetComponent<Renderer>().sharedMaterial=cardboard;var obstacle=g.AddComponent<NavMeshObstacle>();obstacle.shape=NavMeshObstacleShape.Box;obstacle.size=Vector3.one;obstacle.carving=true;
        var tape=GameObject.CreatePrimitive(PrimitiveType.Cube);tape.name="Packing tape";tape.transform.SetParent(g.transform,false);tape.transform.localPosition=Vector3.up*.505f;tape.transform.localScale=new Vector3(.15f,.012f,.98f);Object.DestroyImmediate(tape.GetComponent<Collider>());tape.GetComponent<Renderer>().sharedMaterial=wall;
        var label=GameObject.CreatePrimitive(PrimitiveType.Cube);label.name="Barcode label";label.transform.SetParent(g.transform,false);label.transform.localPosition=new Vector3(0,.07f,-.505f);label.transform.localScale=new Vector3(.6f,.3f,.01f);Object.DestroyImmediate(label.GetComponent<Collider>());label.GetComponent<Renderer>().sharedMaterial=wall;
        var texture=new Texture2D(128,64,TextureFormat.RGB24,false);for(int y=0;y<64;y++)for(int x=0;x<128;x++){bool stripe=y>14&&y<50&&x>10&&x<118&&((x/3)%4==0||(x/5)%3==0);texture.SetPixel(x,y,stripe?Color.black:Color.white);}texture.Apply();string texturePath=Folder+"/ShippingLabel.png";File.WriteAllBytes(texturePath,texture.EncodeToPNG());Object.DestroyImmediate(texture);AssetDatabase.ImportAsset(texturePath);var material=AssetDatabase.LoadAssetAtPath<Material>(Folder+"/ShippingLabel.mat");if(!material){material=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(material,Folder+"/ShippingLabel.mat");}material.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath));material.SetColor("_BaseColor",Color.white);label.GetComponent<Renderer>().sharedMaterial=material;EditorUtility.SetDirty(material);
        var result=PrefabUtility.SaveAsPrefabAsset(g,Folder+"/DeliveryBox.prefab");Object.DestroyImmediate(g);return result;
    }
    static Sprite ProductIcon(string id)
    {
        string name=id=="keyboard"?"Keyboard":id=="mouse"?"Mouse":"SSD";var product=GameObject.Find(name);var transforms=product.GetComponentsInChildren<Transform>();var layers=transforms.Select(t=>t.gameObject.layer).ToArray();foreach(var t in transforms)t.gameObject.layer=31;
        var bounds=product.GetComponent<Collider>().bounds;var go=new GameObject("Supplier product photo");var camera=go.AddComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.12f,.18f,.23f);camera.cullingMask=1<<31;camera.orthographic=true;camera.orthographicSize=Mathf.Max(bounds.size.x,bounds.size.z)*.7f;go.transform.position=bounds.center+new Vector3(0,1,-.7f);go.transform.LookAt(bounds.center);
        var rt=new RenderTexture(160,128,24);camera.targetTexture=rt;camera.Render();camera.Render();var previous=RenderTexture.active;RenderTexture.active=rt;var texture=new Texture2D(160,128,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,160,128),0,0);texture.Apply();string path=Folder+"/Product-"+id+".png";File.WriteAllBytes(path,texture.EncodeToPNG());RenderTexture.active=previous;camera.targetTexture=null;rt.Release();Object.DestroyImmediate(rt);Object.DestroyImmediate(texture);Object.DestroyImmediate(go);for(int i=0;i<transforms.Length;i++)transforms[i].gameObject.layer=layers[i];AssetDatabase.ImportAsset(path);var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    static void Bake(GameManager manager)
    {
        var surface=manager.GetComponent<NavMeshSurface>();surface.RemoveData();surface.navMeshData=null;Physics.SyncTransforms();surface.BuildNavMesh();
        const string path="Assets/Scenes/TechStoreCampaignNavigation.asset";var old=AssetDatabase.LoadAssetAtPath<NavMeshData>(path);if(old){EditorUtility.CopySerialized(surface.navMeshData,old);surface.RemoveData();surface.navMeshData=old;surface.AddData();EditorUtility.SetDirty(old);}else AssetDatabase.CreateAsset(surface.navMeshData,path);EditorUtility.SetDirty(surface);
    }
}
