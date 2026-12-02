using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Operates exclusively on the backed-up preview. Geometry stays within existing furniture.
public static class TechStoreVisualPolish
{
    const string Preview = "Assets/Scenes/TechStore_VisualPreview.unity";
    static Transform root;
    static Material shell, cyan, violet, white, screen;

    [MenuItem("Tools/Tech Store/Visual Upgrade/Polish Existing Preview")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play Mode first.");
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!File.Exists(Preview)) throw new FileNotFoundException("Create the safe preview first", Preview);
        Directory.CreateDirectory("Backups/SceneSnapshots");
        File.Copy(Preview, "Backups/SceneSnapshots/TechStore_VisualPreview-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + ".unity");
        EditorSceneManager.OpenScene(Preview);
        var old = GameObject.Find("__TS_ShowroomPolish");
        if (old) UnityEngine.Object.DestroyImmediate(old);
        root = new GameObject("__TS_ShowroomPolish").transform;
        shell = Material("Product_Dark"); cyan = Material("LED_Cyan");
        violet = Material("LED_Purple"); white = Material("LED_White");
        screen = Material("Wall_Navy");
        const string jacketPath="Assets/TechStoreVisuals/Materials/NPC_VioletJacket.mat";
        var jacket=AssetDatabase.LoadAssetAtPath<Material>(jacketPath);
        if(!jacket){jacket=new Material(shell){name="NPC_VioletJacket"};jacket.SetColor("_BaseColor",new Color(.28f,.18f,.48f));jacket.DisableKeyword("_EMISSION");AssetDatabase.CreateAsset(jacket,jacketPath);}
        var styler=UnityEngine.Object.FindFirstObjectByType<TechStoreNpcVisuals>();if(styler)styler.altShirtMaterial=jacket;

        // Shelf tiers stay inside the original collider footprint, with product-free headroom.
        foreach (string name in new[] { "Shelf Left", "Shelf Right" })
        {
            var shelf = GameObject.Find(name);
            if (!shelf) continue;
            Bounds b = shelf.GetComponent<Collider>().bounds;
            shelf.GetComponent<Renderer>().enabled=false;
            for(int x=-1;x<=1;x+=2)
                for(int z=-1;z<=1;z+=2)
                    Box(name+" support",new Vector3(b.center.x+x*(b.extents.x-.055f),b.center.y,b.center.z+z*(b.extents.z-.055f)),new Vector3(.075f,b.size.y,.075f),shell);
            Box(name+" display surface",new Vector3(b.center.x,b.max.y-.025f,b.center.z),new Vector3(b.size.x,.05f,b.size.z),shell);
            for (int tier = 0; tier < 2; tier++)
            {
                float y = b.min.y + .18f + tier * .43f;
                Box(name + " inset tier", new Vector3(b.center.x,y,b.center.z), new Vector3(b.size.x*.9f,.035f,b.size.z*.94f), shell);
                Box(name + " tier LED", new Vector3(b.min.x+.025f,y+.025f,b.center.z), new Vector3(.018f,.018f,b.size.z*.9f), cyan);
            }
            Text(name + " label", name.Contains("Left") ? "01 / GAMING KEYBOARDS" : "02 / MOUSE + STORAGE",
                new Vector3(b.center.x,b.max.y-.16f,b.min.z-.012f), .018f, Color.cyan);
        }
        Monitor(new Vector3(-.65f,1.14f,3.8f), .8f);
        Box("Checkout keyboard", new Vector3(-.65f,1.155f,3.43f), new Vector3(.55f,.035f,.18f), shell);
        Box("Payment terminal", new Vector3(.9f,1.23f,3.52f), new Vector3(.22f,.19f,.30f), shell);
        Box("Payment display", new Vector3(.9f,1.331f,3.52f), new Vector3(.17f,.012f,.19f), cyan);
        Monitor(new Vector3(-.7f,1.05f,-2.4f), .65f);
        Tower(new Vector3(.65f,1.05f,-2.4f));
        Text("Workbench zone", "03 / CUSTOM PC LAB", new Vector3(0,.65f,-3.19f), .024f, Color.cyan);
        Text("Store full title", "MÔ PHỎNG CỬA HÀNG CÔNG NGHỆ", new Vector3(0,3.65f,5.64f), .029f, Color.white);
        for (int side = -1; side <= 1; side += 2)
        {
            var panel = Box("Gaming campaign panel", new Vector3(side*3.9f,2.7f,5.73f), new Vector3(1.45f,1.35f,.035f), shell);
            Box("Campaign glow", panel.transform.position+new Vector3(0,.56f,-.03f), new Vector3(1.2f,.025f,.015f), side<0?cyan:violet);
            Text("Campaign title", side<0?"PLAY\nBEYOND":"BUILD\nYOUR NEXT", new Vector3(side*3.9f,2.86f,5.69f), .045f, side<0?Color.cyan:new Color(.7f,.6f,1));
            Text("Campaign footer", side<0?"RGB / LOW LATENCY":"PERFORMANCE / PRECISION", new Vector3(side*3.9f,2.24f,5.68f), .011f, Color.white);
        }
        // Ambient fill avoids black ceilings and excessive neon contrast.
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(.45f,.51f,.65f);
        RenderSettings.ambientEquatorColor = new Color(.3f,.35f,.46f);
        RenderSettings.ambientGroundColor = new Color(.18f,.22f,.3f);
        var volume = root.gameObject.AddComponent<Volume>(); volume.isGlobal = true; volume.priority = 5;
        const string profilePath = "Assets/TechStoreVisuals/ShowroomVolume.asset";
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
        if (!profile)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, profilePath);
            var bloom = profile.Add<Bloom>(); bloom.threshold.Override(1.2f); bloom.intensity.Override(.18f); bloom.scatter.Override(.55f);
            AssetDatabase.AddObjectToAsset(bloom, profile);
            var tone = profile.Add<Tonemapping>(); tone.mode.Override(TonemappingMode.ACES);
            AssetDatabase.AddObjectToAsset(tone, profile);
        }
        volume.sharedProfile = profile;
        foreach (var camera in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
        { camera.GetUniversalAdditionalCameraData().renderPostProcessing = true; camera.allowHDR = true; }
        root.gameObject.AddComponent<TechStorePreviewTheme>();
        var manager=UnityEngine.Object.FindFirstObjectByType<TechStoreSimulator.GameManager>();
        if(manager){var data=new SerializedObject(manager);data.FindProperty("showPrototypeHUD").boolValue=false;data.ApplyModifiedPropertiesWithoutUndo();}
        var canvas = new GameObject("Preview branding", typeof(Canvas), typeof(UnityEngine.UI.CanvasScaler));
        canvas.transform.SetParent(root,false);
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920,1080); scaler.matchWidthOrHeight=.5f;
        var brand = new GameObject("Brand",typeof(RectTransform),typeof(TMPro.TextMeshProUGUI)); brand.transform.SetParent(canvas.transform,false);
        var rect=brand.GetComponent<RectTransform>(); rect.anchorMin=rect.anchorMax=new Vector2(1,1); rect.pivot=new Vector2(1,1); rect.anchoredPosition=new Vector2(-28,-22); rect.sizeDelta=new Vector2(450,60);
        var label=brand.GetComponent<TMPro.TextMeshProUGUI>(); label.text="CỬA HÀNG CÔNG NGHỆ <color=#29E8E0> / </color> MÔ PHỎNG"; label.fontSize=24; label.alignment=TMPro.TextAlignmentOptions.Right; label.raycastTarget=false;
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(),Preview);
        AssetDatabase.SaveAssets();
        Validate();
        Capture(1280,720); Capture(1920,1080);
    }
    static Material Material(string name)
    {
        var m=AssetDatabase.LoadAssetAtPath<Material>("Assets/TechStoreVisuals/Materials/"+name+".mat");
        if (!m) throw new InvalidOperationException("Missing preview material: "+name);
        return m;
    }
    static GameObject Box(string name, Vector3 p, Vector3 s, Material m)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube); g.name=name; g.transform.SetParent(root,false);
        g.transform.position=p; g.transform.localScale=s; UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>()); g.GetComponent<Renderer>().sharedMaterial=m; return g;
    }
    static void Text(string name,string content,Vector3 p,float size,Color color)
    {
        var g=new GameObject(name); g.transform.SetParent(root,false); g.transform.position=p;
        var text=g.AddComponent<TextMesh>(); text.text=content; text.fontSize=80; text.characterSize=size;
        text.anchor=TextAnchor.MiddleCenter; text.alignment=TextAlignment.Center; text.color=color;
    }
    static void Monitor(Vector3 p,float scale)
    {
        Box("Monitor foot",p+Vector3.up*.025f*scale,new Vector3(.42f,.05f,.27f)*scale,shell);
        Box("Monitor stand",p+Vector3.up*.22f*scale,new Vector3(.08f,.4f,.08f)*scale,shell);
        Box("Monitor bezel",p+Vector3.up*.58f*scale,new Vector3(1.05f,.62f,.07f)*scale,shell);
        Box("Monitor screen",p+new Vector3(0,.58f,-.041f)*scale,new Vector3(.97f,.54f,.012f)*scale,screen);
        for(int i=0;i<5;i++) Box("Screen telemetry",p+new Vector3(-.12f,.4f+i*.075f,-.05f)*scale,new Vector3(.6f-i*.07f,.018f,.008f)*scale,i%2==0?cyan:violet);
    }
    static void Tower(Vector3 p)
    {
        int start=root.childCount;
        Box("PC chassis",p+Vector3.up*.38f,new Vector3(.48f,.76f,.65f),shell);
        Box("PC smoked window",p+new Vector3(0,.4f,-.331f),new Vector3(.41f,.65f,.014f),screen);
        for(int fan=0;fan<3;fan++)
        {
            var center=p+new Vector3(0,.16f+fan*.22f,-.345f);
            for(int n=0;n<12;n++)
            {
                float a=n*Mathf.PI/6;
                var segment=Box("RGB fan ring",center+new Vector3(Mathf.Cos(a)*.072f,Mathf.Sin(a)*.072f,0),new Vector3(.035f,.035f,.012f),fan%2==0?cyan:violet);
                segment.transform.rotation=Quaternion.Euler(0,0,n*30);
            }
        }
        var group=new GameObject("Gaming PC Display"); group.transform.SetParent(root,false); group.transform.position=p;
        var pieces=Enumerable.Range(start,root.childCount-start-1).Select(i=>root.GetChild(i)).ToArray();
        foreach(var piece in pieces)piece.SetParent(group.transform,true);
        if(!AssetDatabase.IsValidFolder("Assets/TechStoreVisuals/Prefabs"))AssetDatabase.CreateFolder("Assets/TechStoreVisuals","Prefabs");
        PrefabUtility.SaveAsPrefabAssetAndConnect(group,"Assets/TechStoreVisuals/Prefabs/GamingPC.prefab",InteractionMode.AutomatedAction);
    }
    public static void Validate()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        int missing=0,materials=0;
        foreach(var go in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Select(t=>t.gameObject))
        {
            missing+=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
            foreach(var r in go.GetComponents<Renderer>()) materials+=r.sharedMaterials.Count(m=>!m || !m.shader);
        }
        Directory.CreateDirectory("Logs");
        File.WriteAllText("Logs/visual-validation.txt",$"Scene: {scene.path}\nMissing scripts: {missing}\nMissing materials/shaders: {materials}\nDecorative colliders: {GameObject.Find("__TS_ShowroomPolish").GetComponentsInChildren<Collider>().Length}\n");
        if(missing+materials>0) throw new Exception("Visual validation failed; see Logs/visual-validation.txt");
    }
    static void Capture(int width,int height)
    {
        var go=new GameObject("Temporary preview capture"); var cam=go.AddComponent<Camera>();
        go.transform.position=new Vector3(3.1f,2.65f,-5.2f); go.transform.LookAt(new Vector3(0,1.75f,2)); cam.fieldOfView=68;
        var rt=new RenderTexture(width,height,24); cam.targetTexture=rt; cam.Render();
        var prev=RenderTexture.active; RenderTexture.active=rt;
        var tex=new Texture2D(width,height,TextureFormat.RGB24,false); tex.ReadPixels(new Rect(0,0,width,height),0,0); tex.Apply();
        Directory.CreateDirectory("Docs"); File.WriteAllBytes($"Docs/VisualPreview-{width}x{height}.png",tex.EncodeToPNG());
        RenderTexture.active=prev; cam.targetTexture=null; rt.Release(); UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(tex); UnityEngine.Object.DestroyImmediate(go);
    }
}
