using System;
using System.IO;
using System.Linq;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Profile;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using TechStoreSimulator;
using Object=UnityEngine.Object;

public static class TechStoreMainUpgrade
{
    public const string MainScene="Assets/Scenes/TechStore.unity";
    static Transform root;
    static Material dark,metal,cyan,purple,white,wall,glass,wood,cardboard;
    const string MaterialFolder="Assets/TechStoreVisuals/Materials/";

    [MenuItem("Tools/Tech Store/Visual Upgrade/Upgrade MAIN Store (24 x 28m)")]
    public static void Run()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play Mode first");
        if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        Directory.CreateDirectory("Backups/MainSceneSnapshots");
        File.Copy(MainScene,"Backups/MainSceneSnapshots/TechStore-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".unity");
        // The preview already contains all original serialized gameplay components and products.
        // Saving it into the main path retains the main scene .meta/GUID for existing references.
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/TechStore_VisualPreview.unity");
        dark=Load("Product_Dark");metal=Load("Fixture_Slate");cyan=Load("LED_Cyan");purple=Load("LED_Purple");white=Load("LED_White");wall=Load("Wall_Navy");
        glass=MakeMaterial("ArchitecturalGlass",new Color(.25f,.7f,.85f,.16f),.2f,.86f,true);
        wood=MakeMaterial("Desk_WarmGraphite",new Color(.19f,.22f,.27f),.25f,.35f);
        cardboard=MakeMaterial("Warehouse_Packaging",new Color(.38f,.29f,.20f),0,.15f);
        root=new GameObject("__TS_MainStore_24x28__").transform;
        root.gameObject.AddComponent<TechStoreMainMenuCanvas>();
        root.gameObject.AddComponent<TechStoreRuntimeEvidence>();
        SetBox("Floor",new Vector3(0,-.25f,4),new Vector3(24,.5f,28));
        SetBox("Back Wall",new Vector3(0,2.5f,18),new Vector3(24,5,.3f));
        SetBox("Left Wall",new Vector3(-12,2.5f,4),new Vector3(.3f,5,28));
        SetBox("Right Wall",new Vector3(12,2.5f,4),new Vector3(.3f,5,28));
        var oldCeiling=GameObject.Find("Ceiling matte panel");if(oldCeiling)Object.DestroyImmediate(oldCeiling);
        Box("Full ceiling",new Vector3(0,5.08f,4),new Vector3(24,.16f,28),wall,true).GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        // Move old 12m-room wall decoration to the stockroom-facing feature wall.
        foreach(var t in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>()).ToArray())
        {
            if(t==root || t.parent==root)continue;
            if((t.name.StartsWith("Back accent") || t.name.StartsWith("Back lower") || t.name.StartsWith("Sign backdrop") || t.name=="TECH STORE sign" || t.name=="Tagline" || t.name=="Store full title" || t.name.StartsWith("Gaming campaign") || t.name.StartsWith("Campaign")))
                t.position+=new Vector3(0,0,5.4f);
            if(t.name=="Sign backdrop" || t.name=="TECH STORE sign" || t.name=="Tagline" || t.name=="Back accent line" || t.name=="Store full title")t.position+=Vector3.up*1.1f;
            if(t.name.StartsWith("Wall LED"))t.position=new Vector3(Mathf.Sign(t.position.x)*11.8f,t.position.y,t.position.z);
        }
        for(int x=-10;x<=10;x+=2)Box("Porcelain tile seam",new Vector3(x,.006f,4),new Vector3(.012f,.01f,27.6f),metal);
        for(int z=-8;z<=16;z+=2)Box("Porcelain tile seam",new Vector3(0,.006f,z),new Vector3(23.6f,.01f,.012f),metal);
        // Exterior frontage: glass panels, a framed entrance, plus automatic sliding glass doors.
        for(int side=-1;side<=1;side+=2)
        {
            Box("Facade glazing",new Vector3(side*7,2.25f,-9.88f),new Vector3(9.7f,4.5f,.06f),glass,true);
            for(int bay=0;bay<4;bay++)Box("Facade mullion",new Vector3(side*(2.1f+bay*3.2f),2.5f,-9.86f),new Vector3(.07f,5,.12f),metal,true);
            Box("Entry jamb",new Vector3(side*2,2.15f,-9.8f),new Vector3(.12f,4.3f,.2f),metal,true);
        }
        Box("Facade header",new Vector3(0,4.55f,-9.85f),new Vector3(24,.9f,.2f),dark,true);
        Label("Entrance interior title","CỬA HÀNG CÔNG NGHỆ / KHU TRƯNG BÀY MÁY TÍNH",new Vector3(0,4.55f,-9.7f),.048f,Color.cyan,180);
        var entry=new GameObject("Automatic glass entrance");entry.transform.SetParent(root,false);
        var doors=entry.AddComponent<TechStoreSlidingDoors>();
        doors.left=Box("Left sliding glass",new Vector3(-.94f,1.95f,-9.82f),new Vector3(1.86f,3.9f,.065f),glass,true).transform;
        doors.right=Box("Right sliding glass",new Vector3(.94f,1.95f,-9.82f),new Vector3(1.86f,3.9f,.065f),glass,true).transform;
        GameObjectUtility.SetStaticEditorFlags(doors.left.gameObject,0);GameObjectUtility.SetStaticEditorFlags(doors.right.gameObject,0);
        doors.transform.position=new Vector3(0,0,-9.82f);
        AddEntranceApron();
        Box("Entrance threshold",new Vector3(0,.015f,-8.9f),new Vector3(4,.025f,1.8f),dark);
        Label("Welcome floor label","WELCOME / LEVEL UP YOUR SETUP",new Vector3(0,.034f,-8.8f),.035f,Color.cyan,0,90);

        // Stockroom has an open 3m access aisle in the middle, never a hidden collider across it.
        Box("Stockroom partition left",new Vector3(-6.75f,2.5f,11.5f),new Vector3(10.5f,5,.18f),wall,true);
        Box("Stockroom partition right",new Vector3(6.75f,2.5f,11.5f),new Vector3(10.5f,5,.18f),wall,true);
        Box("Stockroom lintel",new Vector3(0,4.4f,11.5f),new Vector3(3,1.2f,.18f),wall,true);
        Label("Warehouse sign","STOCKROOM / STAFF ACCESS",new Vector3(0,3.9f,11.38f),.036f,Color.white);
        for(int side=-1;side<=1;side+=2)
        {
            for(int bay=0;bay<3;bay++)
            {
                var p=new Vector3(side*7.5f,0,12.8f+bay*1.75f);
                Rack("Warehouse rack",p,new Vector3(5.1f,2.6f,1.1f),true);
                for(int box=0;box<4;box++)
                {
                    var b=p+new Vector3(-1.8f+box*1.2f,.92f,0);
                    Box("Sealed component carton",b,new Vector3(.8f,.65f,.75f),cardboard);
                    Box("Packaging tape",b+new Vector3(0,.329f,0),new Vector3(.12f,.012f,.74f),wood);
                    Label("Carton SKU","TECH / FRAGILE",b+new Vector3(0,0,-.38f),.014f,Color.white);
                }
            }
        }
        // Perimeter gaming desks and PC displays add usable retail space without blocking old routes.
        for(int side=-1;side<=1;side+=2)
        {
            for(int bay=0;bay<3;bay++)
            {
                Vector3 p=new Vector3(side*9.25f,0,-4.5f+bay*4.7f);
                Desk(p);
                Monitor(p+new Vector3(-.55f,1.08f,.25f));
                Keyboard(p+new Vector3(-.55f,1.08f,-.3f));
                Mouse(p+new Vector3(.2f,1.08f,-.3f));
                var asset=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/TechStoreVisuals/Prefabs/GamingPC.prefab");
                var pc=(GameObject)PrefabUtility.InstantiatePrefab(asset);pc.transform.SetParent(root,false);pc.transform.position=p+new Vector3(.92f,1.08f,.1f);
                Label("Experience bay",$"{(side<0?"PERFORMANCE":"CREATOR")} / 0{bay+1}",p+new Vector3(0,.82f,-.73f),.024f,side<0?Color.cyan:new Color(.7f,.6f,1));
                Box("Acoustic wall panel",new Vector3(side*11.78f,2.5f,p.z),new Vector3(.1f,2.6f,2.5f),dark);
                for(int slat=0;slat<7;slat++)Box("Acoustic diffuser",new Vector3(side*11.68f,2.5f,p.z-.95f+slat*.32f),new Vector3(.12f,2.2f,.09f),metal);
            }
            Rack("Accessory gallery",new Vector3(side*5.4f,0,8.4f),new Vector3(4.2f,2.4f,1.1f),false);
            for(int unit=0;unit<5;unit++)
            {
                Vector3 p=new Vector3(side*5.4f-1.55f+unit*.78f,.69f,8.4f);
                Box("Retail accessory carton",p,new Vector3(.5f,.55f,.4f),unit%2==0?metal:wood);
                Box("Carton graphic",p+new Vector3(0,0,-.207f),new Vector3(.33f,.2f,.012f),unit%2==0?cyan:purple);
            }
            Label("Gallery title",side<0?"COMPONENTS / STORAGE":"PERIPHERALS / ACCESSORIES",new Vector3(side*5.4f,2.65f,8.4f),.03f,Color.white);
        }
        // Payment island: original counter collider + checkout point are retained, with finer front panels.
        for(int panel=-1;panel<=1;panel++)Box("Checkout ribbed front",new Vector3(panel*.88f,.52f,3.22f),new Vector3(.82f,.63f,.025f),wood);
        Label("Checkout header","CHECKOUT / CUSTOMER SERVICE",new Vector3(0,2.6f,4.5f),.032f,Color.cyan);
        for(int x=-9;x<=9;x+=6)
            for(int z=-5;z<=15;z+=5)
            {
                Box("Suspended luminaire frame",new Vector3(x,4.77f,z),new Vector3(2.6f,.12f,.52f),metal);
                Box("Diffused ceiling light",new Vector3(x,4.69f,z),new Vector3(2.4f,.035f,.36f),white);
            }
        foreach(int side in new[]{-1,1})
        {
            Box("Continuous cove LED",new Vector3(side*11.75f,4.7f,4),new Vector3(.035f,.035f,27),side<0?cyan:purple);
            Light("Retail fill",new Vector3(side*7,3.8f,3),new Color(.65f,.8f,1),12f,15);
            Light("Stockroom fill",new Vector3(side*6,4,15),new Color(.85f,.9f,1),8,10);
        }
        var sun=GameObject.Find("Sun Light").GetComponent<Light>();sun.intensity=1.15f;sun.shadows=LightShadows.Soft;sun.shadowStrength=.65f;
        RenderSettings.ambientSkyColor=new Color(.5f,.57f,.7f);RenderSettings.ambientEquatorColor=new Color(.36f,.42f,.53f);RenderSettings.ambientGroundColor=new Color(.22f,.26f,.33f);
        ApplyIndoorAmbient();
        // Capture from the doorway so the new width is visible immediately after New Game.
        var player=Object.FindFirstObjectByType<PlayerController>();player.transform.position=new Vector3(0,1.1f,-7.2f);player.transform.rotation=Quaternion.identity;
        var manager=Object.FindFirstObjectByType<GameManager>();var serialized=new SerializedObject(manager);serialized.FindProperty("showPrototypeHUD").boolValue=false;serialized.ApplyModifiedPropertiesWithoutUndo();
        Bake(manager);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(MainScene,true)};
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,new[]{GraphicsDeviceType.Direct3D11});
        ConfigureProfile();
        if(!EditorSceneManager.SaveScene(scene,MainScene))throw new IOException("Main scene save failed");
        AssetDatabase.SaveAssets();
        Validate();Capture();
        File.WriteAllText("Logs/main-upgrade-project.txt","Project: "+Application.dataPath+"\nUnity: "+Application.unityVersion+"\nGraphics: "+SystemInfo.graphicsDeviceType+"\nScene: "+scene.path+"\nFloor: 24 x 28 = 672 m2 (original 144 m2), ratio 4.6667\n");
    }
    static void ConfigureProfile()
    {
        if(!AssetDatabase.IsValidFolder("Assets/Settings/Build Profiles"))AssetDatabase.CreateFolder("Assets/Settings","Build Profiles");
        const string path="Assets/Settings/Build Profiles/TechStore-Windows-DX11.asset";
        var profile=AssetDatabase.LoadAssetAtPath<BuildProfile>(path);
        // Unity 6.3's platform-aware factory initializes Windows platform settings; a bare
        // ScriptableObject has buildTarget=-2 and is not a valid build profile.
        var factory=typeof(BuildProfile).GetMethod("CreateInstance",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic,null,new[]{typeof(BuildTarget),typeof(StandaloneBuildSubtarget)},null);
        var configured=(BuildProfile)factory.Invoke(null,new object[]{BuildTarget.StandaloneWindows64,StandaloneBuildSubtarget.Player});
        if(!profile){profile=configured;AssetDatabase.CreateAsset(profile,path);}
        else{EditorUtility.CopySerialized(configured,profile);Object.DestroyImmediate(configured);}
        profile.name="Tech Store Windows x64 DX11";
        profile.overrideGlobalScenes=true;profile.scenes=new[]{new EditorBuildSettingsScene(MainScene,true)};
        BuildProfile.SetActiveBuildProfile(profile);
        EditorUtility.SetDirty(profile);
    }
    static void Bake(GameManager manager)
    {
        var surface=manager.GetComponent<NavMeshSurface>();surface.RemoveData();surface.navMeshData=null;
        surface.useGeometry=NavMeshCollectGeometry.PhysicsColliders;surface.collectObjects=CollectObjects.All;
        Physics.SyncTransforms();surface.BuildNavMesh();if(!surface.navMeshData)throw new Exception("Main NavMesh bake failed");
        string path="Assets/Scenes/TechStoreExpandedNavigation.asset";
        var existing=AssetDatabase.LoadAssetAtPath<NavMeshData>(path);
        if(existing){EditorUtility.CopySerialized(surface.navMeshData,existing);surface.RemoveData();surface.navMeshData=existing;surface.AddData();EditorUtility.SetDirty(existing);}
        else AssetDatabase.CreateAsset(surface.navMeshData,path);
        EditorUtility.SetDirty(surface);
    }
    static Material Load(string name)=>AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder+name+".mat");
    static Material MakeMaterial(string name,Color color,float metallic,float smooth,bool transparent=false)
    {
        string path=MaterialFolder+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m)return m;
        m=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name};m.SetColor("_BaseColor",color);m.SetFloat("_Metallic",metallic);m.SetFloat("_Smoothness",smooth);
        if(transparent){m.SetFloat("_Surface",1);m.SetFloat("_ZWrite",0);m.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);m.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");m.SetOverrideTag("RenderType","Transparent");m.renderQueue=3000;}
        AssetDatabase.CreateAsset(m,path);return m;
    }
    static void SetBox(string name,Vector3 p,Vector3 size){var t=GameObject.Find(name).transform;t.position=p;t.localScale=size;}
    static GameObject Box(string name,Vector3 p,Vector3 size,Material m,bool collision=false)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(root,false);g.transform.position=p;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=m;
        if(!collision)Object.DestroyImmediate(g.GetComponent<Collider>());
        else {var modifier=g.AddComponent<NavMeshModifier>();modifier.overrideArea=true;modifier.area=1;}
        GameObjectUtility.SetStaticEditorFlags(g,StaticEditorFlags.BatchingStatic);return g;
    }
    static void Footprint(string name,Vector3 p,Vector3 size)
    {
        var g=new GameObject(name+" collision");g.transform.SetParent(root,false);g.transform.position=p;
        g.AddComponent<BoxCollider>().size=size;var modifier=g.AddComponent<NavMeshModifier>();modifier.overrideArea=true;modifier.area=1;
    }
    static void Rack(string name,Vector3 p,Vector3 size,bool warehouse)
    {
        Footprint(name,p+Vector3.up*size.y*.5f,size);
        for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2)Box(name+" upright",p+new Vector3(x*(size.x*.5f-.05f),size.y*.5f,z*(size.z*.5f-.05f)),new Vector3(.08f,size.y,.08f),metal);
        for(int tier=0;tier<4;tier++)
        {float y=.38f+tier*(size.y-.55f)/3;Box(name+" shelf",p+new Vector3(0,y,0),new Vector3(size.x,.05f,size.z),wood);if(!warehouse)Box("Gallery shelf LED",p+new Vector3(0,y+.035f,-size.z*.5f),new Vector3(size.x-.1f,.018f,.018f),cyan);}
    }
    static void Desk(Vector3 p)
    {
        Footprint("Gaming desk",p+Vector3.up*.53f,new Vector3(3,1.06f,1.4f));
        Box("Chamfer-style desktop",p+Vector3.up*1.04f,new Vector3(3.1f,.08f,1.5f),wood);
        for(int x=-1;x<=1;x+=2){Box("Steel desk leg",p+new Vector3(x*1.35f,.51f,0),new Vector3(.09f,1.02f,1.22f),metal);Box("Desk foot",p+new Vector3(x*1.35f,.05f,0),new Vector3(.16f,.1f,1.35f),dark);}
        Box("Desk edge RGB",p+new Vector3(0,1.04f,-.758f),new Vector3(2.95f,.018f,.018f),cyan);
    }
    static void Monitor(Vector3 p)
    {
        Box("Monitor stand foot",p+new Vector3(0,.025f,0),new Vector3(.38f,.05f,.25f),dark);Box("Monitor stem",p+new Vector3(0,.22f,0),new Vector3(.055f,.4f,.06f),metal);
        Box("Ultrawide display bezel",p+new Vector3(0,.57f,0),new Vector3(1.22f,.65f,.055f),dark);Box("Ultrawide display",p+new Vector3(0,.57f,-.031f),new Vector3(1.15f,.58f,.008f),wall);
        for(int i=0;i<7;i++)Box("Screen spectrum",p+new Vector3(-.42f+i*.14f,.5f,-.04f),new Vector3(.06f,.12f+i%3*.08f,.006f),i%2==0?cyan:purple);
        Label("Display title","NEXT / 144 Hz",p+new Vector3(0,.75f,-.045f),.013f,Color.white);
    }
    static void Keyboard(Vector3 p)
    {
        Box("RGB keyboard base",p+Vector3.up*.025f,new Vector3(.66f,.05f,.23f),dark);
        for(int row=0;row<4;row++)for(int col=0;col<12;col++)Box("Sculpted keycap",p+new Vector3((col-5.5f)*.05f,.059f,(row-1.5f)*.049f),new Vector3(.041f,.022f,.039f),col%4==0?cyan:metal);
    }
    static void Mouse(Vector3 p)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Sphere);g.name="Gaming mouse body";g.transform.SetParent(root,false);g.transform.position=p+Vector3.up*.04f;g.transform.localScale=new Vector3(.11f,.08f,.19f);Object.DestroyImmediate(g.GetComponent<Collider>());g.GetComponent<Renderer>().sharedMaterial=dark;
        Box("Mouse wheel",p+new Vector3(0,.083f,.035f),new Vector3(.015f,.012f,.04f),cyan);
        Box("Mouse mat",p+new Vector3(0,.004f,0),new Vector3(.28f,.008f,.3f),wall);
    }
    static void Label(string name,string text,Vector3 p,float size,Color color,float yaw=0,float pitch=0)
    {
        var go=new GameObject(name);go.transform.SetParent(root,false);go.transform.position=p;go.transform.rotation=Quaternion.Euler(pitch,yaw,0);
        var label=go.AddComponent<TextMesh>();label.text=text;label.fontSize=80;label.characterSize=size;label.anchor=TextAnchor.MiddleCenter;label.alignment=TextAlignment.Center;label.color=color;
    }
    static void Light(string name,Vector3 p,Color color,float intensity,float range)
    {var g=new GameObject(name);g.transform.SetParent(root,false);g.transform.position=p;var l=g.AddComponent<Light>();l.type=LightType.Point;l.color=color;l.intensity=intensity;l.range=range;l.shadows=LightShadows.None;}
    public static void Validate()
    {
        int missing=0,materials=0;foreach(var g in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None)){missing+=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(g.gameObject);foreach(var r in g.GetComponents<Renderer>())materials+=r.sharedMaterials.Count(m=>!m || !m.shader);}
        File.WriteAllText("Logs/main-upgrade-validation.txt",$"Missing scripts: {missing}\nMissing materials/shaders: {materials}\n");if(missing+materials>0)throw new Exception("Scene validation failed");
    }
    public static void Capture()
    {
        ShaderUtil.allowAsyncCompilation=false;
        foreach(string name in new[]{"LED_Cyan","LED_Purple","LED_White"})
        {var material=Load(name);for(int pass=0;pass<material.passCount;pass++)ShaderUtil.CompilePass(material,pass,true);}
        Directory.CreateDirectory("Docs/MainUpgrade");
        Render("Showroom",new Vector3(7.2f,3.4f,-8.8f),new Vector3(-1,1.6f,4));
        Render("Warehouse",new Vector3(0,3.3f,12.2f),new Vector3(4,1.5f,16));
        Render("Entrance",new Vector3(-8,2.5f,-3),new Vector3(0,2,-9.8f));
    }
    static void ApplyIndoorAmbient()
    {
        RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.62f,.68f,.8f);
        var probe=new SphericalHarmonicsL2();probe.AddAmbientLight(new Color(.62f,.68f,.8f));RenderSettings.ambientProbe=probe;
    }
    public static void FinalizeLighting()
    {
        var scene=EditorSceneManager.OpenScene(MainScene);ApplyIndoorAmbient();
        root=GameObject.Find("__TS_MainStore_24x28__").transform;
        dark=Load("Product_Dark");metal=Load("Fixture_Slate");glass=Load("ArchitecturalGlass");
        if(!GameObject.Find("Entrance pavement"))AddEntranceApron();
        var doors=Object.FindFirstObjectByType<TechStoreSlidingDoors>();
        GameObjectUtility.SetStaticEditorFlags(doors.left.gameObject,0);GameObjectUtility.SetStaticEditorFlags(doors.right.gameObject,0);
        Bake(Object.FindFirstObjectByType<GameManager>());
        // Move the stockroom caption clear of the retail brand sign.
        var sign=GameObject.Find("Warehouse sign");if(sign)sign.transform.position=new Vector3(0,3.15f,11.38f);
        EditorSceneManager.SaveScene(scene,MainScene);AssetDatabase.SaveAssets();Validate();Capture();
    }
    static void AddEntranceApron()
    {
        var apron=Box("Entrance pavement",new Vector3(0,-.25f,-12.5f),new Vector3(24,.5f,6),metal,true);
        apron.GetComponent<NavMeshModifier>().overrideArea=false;
        Box("Forecourt safety glazing",new Vector3(0,1.2f,-15.5f),new Vector3(24,2.4f,.12f),glass,true);
        for(int side=-1;side<=1;side+=2)Box("Forecourt side guard",new Vector3(side*12,1.2f,-12.6f),new Vector3(.12f,2.4f,5.8f),glass,true);
    }
    public static void OpenMain()
    {
        EditorSceneManager.OpenScene(MainScene);Validate();
        Debug.Log("MAIN STORE READY: "+Application.dataPath+" / "+MainScene+" / "+SystemInfo.graphicsDeviceType);
    }
    public static void InspectProfileAPI()
    {
        var flags=System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Instance;
        var types=typeof(BuildProfile).Assembly.GetTypes().Where(t=>t.Name.Contains("BuildProfile") || t.Name.Contains("PlatformBuild"));
        File.WriteAllLines("Logs/build-profile-api.txt",types.SelectMany(t=>t.GetMethods(flags).Where(m=>m.Name.Contains("Create") || m.Name.Contains("Target") || m.Name.Contains("Platform") || m.Name.Contains("Active")).Select(m=>t.FullName+" :: "+m.ToString())));
    }
    static void Render(string name,Vector3 p,Vector3 target)
    {
        var go=new GameObject("Evidence camera");var cam=go.AddComponent<Camera>();go.transform.position=p;go.transform.LookAt(target);cam.fieldOfView=75;cam.allowHDR=true;cam.GetUniversalAdditionalCameraData().renderPostProcessing=true;
        var rt=new RenderTexture(1920,1080,24);var previous=RenderTexture.active;cam.targetTexture=rt;cam.Render();cam.Render();RenderTexture.active=rt;var image=new Texture2D(1920,1080,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1920,1080),0,0);image.Apply();File.WriteAllBytes("Docs/MainUpgrade/"+name+".png",image.EncodeToPNG());RenderTexture.active=previous;cam.targetTexture=null;rt.Release();Object.DestroyImmediate(rt);Object.DestroyImmediate(image);Object.DestroyImmediate(go);
    }
    public static void BuildWindows()
    {
        EditorSceneManager.OpenScene(MainScene);Validate();
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,false);PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,new[]{GraphicsDeviceType.Direct3D11});
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{MainScene},target=BuildTarget.StandaloneWindows64,locationPathName="Builds/Windows/TechStoreSimulator.exe",options=BuildOptions.Development});
        Directory.CreateDirectory("Docs/MainUpgrade");File.WriteAllText("Docs/MainUpgrade/build-result.txt",$"Result: {report.summary.result}\nErrors: {report.summary.totalErrors}\nWarnings: {report.summary.totalWarnings}\nBytes: {report.summary.totalSize}\nDuration: {report.summary.totalTime}\nGraphics: Direct3D11 only\n");
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Windows build failed");
    }
}
