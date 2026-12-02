using System;
using System.IO;
using System.Linq;
using TechStoreSimulator;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using Object=UnityEngine.Object;

public static class SupplierFurnitureUpgradeInstaller
{
    const string Folder="Assets/TechStoreVisuals/ShopUpgrade";
    static Material dark,metal,white,cyan,green;
    public static void Run()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Stop Play Mode first.");
        const string scenePath="Assets/Scenes/TechStore.unity";
        Directory.CreateDirectory("Backups/SupplierFurnitureScene");File.Copy(scenePath,"Backups/SupplierFurnitureScene/TechStore-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".unity");
        var scene=EditorSceneManager.OpenScene(scenePath);Directory.CreateDirectory(Folder);AssetDatabase.Refresh();
        dark=Load("PremiumNavy");metal=Load("BrushedSteel");white=Load("PorcelainWhite");cyan=Load("SoftCyan");
        green=AssetDatabase.LoadAssetAtPath<Material>("Assets/TechStoreVisuals/Furniture/Foliage.mat");
        var campaign=Object.FindFirstObjectByType<BusinessCampaign>();var balance=campaign.balance;
        var products=balance.catalog.ToList();
        Add("headset","Gaming Headset","Peripherals",420000,650000);
        Add("case","PC Case","Components",800000,1200000);
        Add("fan","Cooling Fan","Components",120000,190000);
        foreach(var offer in products)
        {
            offer.unlockLevel=1;
            offer.category=new[]{"mouse","keyboard","headset","monitor","accessory"}.Contains(offer.id)?"Peripherals":new[]{"laptop","pc"}.Contains(offer.id)?"Computers":"Components";
            if(offer.id=="monitor")offer.title="Màn hình chơi game";
            if(offer.id=="gpu")offer.title="Card đồ họa";
            if(offer.id=="mainboard")offer.title="Bo mạch chủ";
            if(offer.id=="ssd")offer.title="Ổ SSD 1 TB";
            if(offer.id=="ram")offer.title="RAM DDR4 16 GB";
            offer.assemblyPart=AssemblyMetadata(offer);
            var model=ProductModel(offer.id);offer.displayPrefab=PrefabUtility.SaveAsPrefabAsset(model,Folder+"/Product-"+offer.id+".prefab");offer.icon=Icon(model,"Product-"+offer.id);Object.DestroyImmediate(model);
        }
        balance.catalog=products.ToArray();
        var furniture=balance.furniture.ToList();
        foreach(var d in furniture){d.unlockLevel=d.id=="premium"?4:1;if(d.id=="table")d.title="Bàn chơi game";if(d.id=="chair")d.title="Ghế chơi game";if(d.id=="shelf")d.title="Kệ trưng bày lớn";if(d.id=="small_shelf"){d.title="Kệ trưng bày nhỏ";d.purpose="Kệ nhỏ ba tầng, chứa tối đa 12 sản phẩm khác loại";}if(d.id=="cabinet")d.title="Tủ kính trưng bày";if(d.id=="plant")d.title="Cây trang trí";}
        NewFurniture("assembly_table","Bàn lắp ráp PC",FurnitureKind.AssemblyTable,1900000,new Vector3(1,.85f,.6f),"Nhấn E để lắp và kiểm tra máy tính");
        NewFurniture("storage_rack","Kệ kho lớn",FurnitureKind.Shelf,950000,new Vector3(2.4f,2.1f,.85f),"Kệ kho lớn bốn tầng, chứa tối đa 24 sản phẩm khác loại");
        NewFurniture("led_sign","Biển hiệu đèn LED",FurnitureKind.LedSign,600000,new Vector3(.7f,1.2f,.3f),"Biển hiệu cửa hàng có đèn");
        balance.furniture=furniture.ToArray();EditorUtility.SetDirty(balance);
        // Only add a display fixture. Existing map geometry, doors and NavMesh assets are untouched.
        if(!GameObject.Find("Component Display Rack"))CreateComponentRack(products.Where(p=>!new[]{"mouse","keyboard","ssd"}.Contains(p.id)).ToArray());
        EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Docs/ShopUpgrade");File.WriteAllText("Docs/ShopUpgrade/assets.txt",$"Products={products.Count}\nFurniture={furniture.Count}\nAll product prefabs/icons={products.All(p=>p.displayPrefab&&p.icon)}\nAll furniture prefabs/icons={furniture.All(p=>p.prefab&&p.icon)}\nNo NavMesh bake or scene generator executed.\n");
        void Add(string id,string title,string category,int cost,int retail){if(products.All(p=>p.id!=id))products.Add(new SupplierProduct{id=id,title=title,category=category,cost=cost,retail=retail});}
        void NewFurniture(string id,string title,FurnitureKind kind,int price,Vector3 size,string purpose)
        {
            var existing=furniture.FirstOrDefault(d=>d.id==id);if(existing!=null)furniture.Remove(existing);
            var definition=new FurnitureDefinition{id=id,title=title,kind=kind,price=price,size=size,purpose=purpose};
            var source=balance.furniture.First(d=>d.id==(kind==FurnitureKind.Shelf?"shelf":"table"));
            var model=Object.Instantiate(source.prefab);model.name=title;
            if(kind==FurnitureKind.AssemblyTable){Part(model.transform,"Antistatic mat",new Vector3(0,.8275f,0),new Vector3(.65f,.015f,.36f),cyan);Part(model.transform,"Component tray",new Vector3(.32f,.84f,.15f),new Vector3(.22f,.02f,.18f),metal);}
            if(kind==FurnitureKind.LedSign)
            {
                Object.DestroyImmediate(model);model=new GameObject(title);
                Part(model.transform,"Weighted base",new Vector3(0,.04f,0),new Vector3(.65f,.08f,.28f),metal);
                Part(model.transform,"Sign post",new Vector3(0,.5f,0),new Vector3(.05f,.9f,.05f),metal);
                Part(model.transform,"LED panel",new Vector3(0,.98f,0),new Vector3(.7f,.4f,.08f),dark);
                Label(model.transform,"TECH\nSTORE",new Vector3(0,.98f,-.045f),new Vector2(.65f,.36f),2.2f);
                var collider=model.AddComponent<BoxCollider>();collider.size=size;collider.center=Vector3.up*size.y/2;
            }
            definition.prefab=PrefabUtility.SaveAsPrefabAsset(model,Folder+"/Furniture-"+id+".prefab");definition.icon=Icon(model,"Furniture-"+id);Object.DestroyImmediate(model);furniture.Add(definition);
        }
    }
    static PCComponentData AssemblyMetadata(SupplierProduct p)
    {
        ComponentType type;
        switch(p.id){case "cpu":type=ComponentType.CPU;break;case "gpu":type=ComponentType.GPU;break;case "mainboard":type=ComponentType.Motherboard;break;case "ram":type=ComponentType.RAM;break;case "ssd":type=ComponentType.Storage;break;case "psu":type=ComponentType.PSU;break;case "case":type=ComponentType.Case;break;default:return null;}
        // Same compatibility profile as the project's existing TV4 LGA1700/DDR4 build.
        return new PCComponentData{id=p.id,componentName=p.title,type=type,price=p.retail,cpuSocket=CpuSocket.LGA1700,ramType=RamType.DDR4,ramCapacityGB=p.id=="ram"?16:0,wattage=p.id=="psu"?750:p.id=="cpu"?65:p.id=="gpu"?160:p.id=="mainboard"?30:p.id=="ram"?10:p.id=="ssd"?5:0,performanceScore=p.id=="cpu"?600:p.id=="gpu"?800:100};
    }
    static Material Load(string name)=>AssetDatabase.LoadAssetAtPath<Material>("Assets/TechStoreVisuals/Premium/"+name+".mat");
    static GameObject Part(Transform parent,string name,Vector3 position,Vector3 size,Material material,PrimitiveType type=PrimitiveType.Cube)
    {
        var go=GameObject.CreatePrimitive(type);go.name=name;go.transform.SetParent(parent,false);go.transform.localPosition=position;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=material;Object.DestroyImmediate(go.GetComponent<Collider>());return go;
    }
    static GameObject ProductModel(string id)
    {
        string sourceName=id=="mouse"?"Mouse":id=="keyboard"?"Keyboard":id=="ssd"?"SSD":null;
        if(sourceName!=null)
        {
            var source=Object.FindObjectsByType<ProductInteraction>(FindObjectsInactive.Include,FindObjectsSortMode.None).First(p=>p.name==sourceName);
            var copy=Object.Instantiate(source.gameObject);copy.name=sourceName+" Display Model";copy.SetActive(true);copy.transform.SetParent(null);copy.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);copy.transform.localScale=source.transform.localScale;
            foreach(var script in copy.GetComponentsInChildren<MonoBehaviour>(true))Object.DestroyImmediate(script);
            foreach(var c in copy.GetComponentsInChildren<Collider>(true))Object.DestroyImmediate(c);
            return copy;
        }
        var model=new GameObject(id+" Display Model");var t=model.transform;
        void P(string n,float x,float y,float z,float w,float h,float d,Material m)=>Part(t,n,new Vector3(x,y,z),new Vector3(w,h,d),m);
        void Fan(float x,float y,float z,float radius)
        {
            var ring=Part(t,"Fan hub",new Vector3(x,y,z),new Vector3(radius,.018f,radius),metal,PrimitiveType.Cylinder);ring.transform.localRotation=Quaternion.Euler(90,0,0);
            for(int i=0;i<5;i++){var blade=Part(t,"Fan blade",new Vector3(x+Mathf.Cos(i*1.256f)*radius*.22f,y+Mathf.Sin(i*1.256f)*radius*.22f,z-.012f),new Vector3(radius*.37f,radius*.11f,.012f),dark);blade.transform.localRotation=Quaternion.Euler(0,0,i*72+25);}
        }
        switch(id)
        {
            case "monitor":P("Monitor foot",0,.015f,.04f,.25f,.03f,.17f,metal);P("Monitor stand",0,.14f,.06f,.04f,.25f,.045f,metal);P("Display bezel",0,.35f,0,.62f,.34f,.035f,dark);P("Screen",0,.35f,-.021f,.58f,.30f,.008f,cyan);P("Screen highlight",-.12f,.4f,-.027f,.27f,.015f,.003f,white);break;
            case "cpu":P("CPU substrate",0,.012f,0,.25f,.024f,.25f,green);P("Heat spreader",0,.03f,0,.21f,.025f,.21f,metal);for(int i=0;i<12;i++){P("Gold contact",-.11f+i*.02f,0,-.12f,.008f,.012f,.025f,white);P("Gold contact",-.11f+i*.02f,0,.12f,.008f,.012f,.025f,white);}break;
            case "gpu":P("PCIe board",0,.08f,0,.43f,.15f,.025f,green);P("Cooler shroud",0,.085f,-.035f,.42f,.14f,.05f,dark);Fan(-.11f,.09f,-.067f,.12f);Fan(.11f,.09f,-.067f,.12f);P("PCIe contacts",0,.01f,0,.26f,.025f,.02f,metal);P("Port bracket",-.22f,.08f,0,.015f,.16f,.08f,metal);break;
            case "mainboard":P("Motherboard PCB",0,.01f,0,.36f,.02f,.44f,green);P("CPU socket",-.05f,.03f,0,.13f,.025f,.13f,metal);for(int i=0;i<4;i++)P("DIMM slot",.065f+i*.025f,.035f,0,.014f,.035f,.25f,dark);for(int i=0;i<3;i++)P("PCIe slot",-.05f,.032f,-.14f+i*.035f,.22f,.025f,.015f,dark);P("I O shield",-.17f,.04f,.07f,.02f,.06f,.22f,metal);break;
            case "ram":P("DIMM board",0,.06f,0,.36f,.12f,.015f,green);for(int i=0;i<8;i++)P("Memory chip",-.15f+i*.043f,.075f,-.014f,.03f,.055f,.015f,dark);P("DIMM contacts",0,.008f,0,.34f,.016f,.018f,metal);break;
            case "headset":case "accessory":
                for(int i=0;i<13;i++){float a=i*Mathf.PI/12;Part(t,"Headband",new Vector3(Mathf.Cos(a)*.17f,.12f+Mathf.Sin(a)*.19f,0),new Vector3(.05f,.05f,.07f),dark,PrimitiveType.Sphere);}
                for(int side=-1;side<=1;side+=2){Part(t,"Ear cushion",new Vector3(side*.17f,.1f,0),new Vector3(.08f,.18f,.13f),dark,PrimitiveType.Capsule);P("RGB ear cup",side*.21f,.1f,0,.02f,.13f,.1f,cyan);}P("Microphone",-.15f,.06f,-.12f,.025f,.025f,.18f,metal);break;
            case "case":case "pc":P("Tower body",0,.24f,0,.25f,.48f,.38f,dark);P("Side window",-.129f,.25f,0,.008f,.38f,.29f,metal);P("RGB panel",0,.25f,-.196f,.22f,.42f,.008f,white);Fan(0,.14f,-.204f,.15f);Fan(0,.34f,-.204f,.15f);P("Case foot",0,.015f,0,.28f,.03f,.32f,metal);break;
            case "psu":P("PSU housing",0,.08f,0,.29f,.16f,.27f,dark);Fan(0,.08f,-.141f,.13f);P("Power socket",.105f,.08f,-.144f,.04f,.06f,.01f,white);for(int i=0;i<6;i++)P("Cable",-.08f+i*.025f,.04f,.20f,.012f,.012f,.15f,metal);break;
            case "fan":P("Square fan frame",0,.14f,0,.29f,.29f,.035f,dark);Fan(0,.14f,-.025f,.25f);for(int side=-1;side<=1;side+=2)P("RGB frame edge",side*.14f,.14f,-.023f,.012f,.29f,.01f,cyan);break;
            default:P("Laptop base",0,.015f,0,.45f,.03f,.3f,metal);P("Laptop screen",0,.18f,.13f,.45f,.31f,.025f,dark);P("Laptop display",0,.18f,.113f,.41f,.27f,.005f,cyan);P("Keyboard",0,.035f,0,.37f,.009f,.19f,dark);break;
        }
        return model;
    }
    static void CreateComponentRack(SupplierProduct[] products)
    {
        var rack=new GameObject("Component Display Rack");rack.transform.position=new Vector3(-19.4f,0,2.12f);
        var collider=rack.AddComponent<BoxCollider>();collider.size=new Vector3(1.65f,1.85f,.38f);collider.center=new Vector3(0,.925f,0);
        var nav=rack.AddComponent<NavMeshObstacle>();nav.shape=NavMeshObstacleShape.Box;nav.size=collider.size;nav.center=collider.center;nav.carving=true;
        var displays=new ProductInteraction[products.Length];
        for(int i=0;i<products.Length;i++)
        {
            int column=i%3,row=i/3;float y=.24f+row*.4f;
            Part(rack.transform,"Display board "+i,new Vector3((column-1)*.53f,y-.02f,0),new Vector3(.51f,.04f,.36f),metal);
            var offer=products[i];var model=Object.Instantiate(offer.displayPrefab,rack.transform);model.name="Component Display "+offer.id;
            model.transform.localPosition=new Vector3((column-1)*.53f,y,0);Fit(model,.43f,.28f,.29f,rack.transform.TransformPoint(new Vector3((column-1)*.53f,y+.003f,0)));
            var display=model.AddComponent<ProductInteraction>();display.SetShelfDisplay(offer.id,offer.title,"startup:"+offer.id);displays[i]=display;
            Label(rack.transform,offer.title.ToUpperInvariant(),new Vector3((column-1)*.53f,y-.07f,-.2f),new Vector2(.49f,.1f),.68f);
        }
        rack.AddComponent<ShelfController>().BindDisplays(displays);
    }
    static void Fit(GameObject model,float w,float h,float d,Vector3 basePoint)
    {
        var renderers=model.GetComponentsInChildren<Renderer>().Where(r=>r.enabled).ToArray();var bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
        model.transform.localScale*=Mathf.Min(w/bounds.size.x,h/bounds.size.y,d/bounds.size.z);Physics.SyncTransforms();bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
        model.transform.position+=basePoint-new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
    }
    static void Label(Transform parent,string value,Vector3 p,Vector2 size,float font)
    {
        var go=new GameObject(value,typeof(TextMeshPro));go.transform.SetParent(parent,false);go.transform.localPosition=p;var label=go.GetComponent<TextMeshPro>();label.text=value;label.fontSize=font;label.alignment=TextAlignmentOptions.Center;label.rectTransform.sizeDelta=size;label.color=Color.cyan;label.enableAutoSizing=true;label.fontSizeMin=.4f;label.fontSizeMax=font;
    }
    static Sprite Icon(GameObject model,string id)
    {
        foreach(var child in model.GetComponentsInChildren<Transform>(true))child.gameObject.layer=31;
        var renderers=model.GetComponentsInChildren<Renderer>(true).Where(r=>r.enabled).ToArray();var bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
        var go=new GameObject("Catalog Thumbnail Camera");var camera=go.AddComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.04f,.07f,.11f);camera.cullingMask=1<<31;camera.orthographic=true;camera.orthographicSize=Mathf.Max(bounds.size.y,bounds.size.x,bounds.size.z)*.76f;camera.transform.position=bounds.center+new Vector3(.85f,.65f,-1)*2;camera.transform.LookAt(bounds.center);
        var light=go.AddComponent<Light>();light.type=LightType.Directional;light.intensity=2.5f;light.cullingMask=1<<31;
        var rt=new RenderTexture(256,192,24);camera.targetTexture=rt;camera.Render();var old=RenderTexture.active;RenderTexture.active=rt;var texture=new Texture2D(256,192,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,256,192),0,0);texture.Apply();string path=Folder+"/"+id+".png";File.WriteAllBytes(path,texture.EncodeToPNG());RenderTexture.active=old;camera.targetTexture=null;rt.Release();Object.DestroyImmediate(rt);Object.DestroyImmediate(texture);Object.DestroyImmediate(go);
        // Model layers are restored before scene instances are created.
        foreach(var child in model.GetComponentsInChildren<Transform>(true))child.gameObject.layer=0;
        AssetDatabase.ImportAsset(path);var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
