using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object=UnityEngine.Object;

// Incremental upgrade of the CURRENT main scene. Does not open or copy the old preview.
public static class TechStorePremiumDistrict
{
    const string ScenePath="Assets/Scenes/TechStore.unity",Folder="Assets/TechStoreVisuals/Premium";
    static Transform district,signs;
    static Material ivory,stone,navy,steel,cyan,lightWhite,asphalt,concrete,grass,bark,leaf,glass,brick,cream,red,yellow;
    static TMP_FontAsset font;
    static Material fontMaterial;
    static readonly List<StoreMapRegion> regions=new List<StoreMapRegion>();

    [MenuItem("Tools/Tech Store/Visual Upgrade/Premium Store and Walkable District")]
    public static void Run()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play Mode first");
        if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        Directory.CreateDirectory("Backups/PremiumSceneSnapshots");File.Copy(ScenePath,"Backups/PremiumSceneSnapshots/TechStore-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".unity");
        var scene=EditorSceneManager.OpenScene(ScenePath);
        if(!GameObject.Find("__TS_MainStore_24x28__"))throw new InvalidOperationException("Expected existing upgraded main store. Migration cancelled.");
        if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/TechStoreVisuals","Premium");
        MakeMaterials();
        foreach(string name in new[]{"__TS_PremiumDistrict__","__TS_PremiumSigns__"}){var old=GameObject.Find(name);if(old)Object.DestroyImmediate(old);}
        district=new GameObject("__TS_PremiumDistrict__").transform;signs=new GameObject("__TS_PremiumSigns__").transform;regions.Clear();
        CleanSigns();PremiumInterior();Street();Buildings();StreetFurniture();Lighting();
        var oldMap=Object.FindFirstObjectByType<TechStoreMiniMap>();if(oldMap)Object.DestroyImmediate(oldMap);
        var mini=district.gameObject.AddComponent<TechStoreMiniMap>();mini.regions=regions.ToArray();
        var brand=GameObject.Find("Brand");if(brand)brand.SetActive(false); // Mini map owns the top-right area.
        Bake();
        EditorSceneManager.SaveScene(scene,ScenePath);AssetDatabase.SaveAssets();TechStoreMainUpgrade.Validate();Capture();
        Directory.CreateDirectory("Docs/PremiumDistrict");
        var allText=Object.FindObjectsByType<TextMeshPro>(FindObjectsInactive.Include,FindObjectsSortMode.None);
        File.WriteAllLines("Docs/PremiumDistrict/sign-audit-after.txt",allText.Select(t=>$"{t.name} | {t.text} | {t.transform.position} | {t.rectTransform.sizeDelta}"));
        File.WriteAllText("Docs/PremiumDistrict/project-validation.txt",$"Project: {Application.dataPath}\nUnity: {Application.unityVersion}\nGraphics: {SystemInfo.graphicsDeviceType}\nScene: {scene.path}\nDistrict: 120 x 100 m\nWorld sign count: {allText.Length}\nLegacy TextMesh count: {Object.FindObjectsByType<TextMesh>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length}\nMini map regions: {regions.Count}\n");
    }
    static void MakeMaterials()
    {
        ivory=Mat("PorcelainWhite",new Color(.78f,.8f,.81f),.08f,.38f);stone=Mat("StoneFloor",new Color(.54f,.58f,.61f),.12f,.42f);
        navy=Mat("PremiumNavy",new Color(.065f,.11f,.17f),.15f,.35f);steel=Mat("BrushedSteel",new Color(.35f,.4f,.44f),.65f,.42f);
        cyan=Mat("SoftCyan",new Color(.10f,.65f,.68f),.1f,.4f,new Color(.08f,.35f,.36f));lightWhite=Mat("NeutralLED",new Color(.85f,.87f,.88f),0,.3f,new Color(.5f,.51f,.52f));
        asphalt=Mat("Asphalt",new Color(.12f,.14f,.15f),0,.12f);concrete=Mat("Concrete",new Color(.52f,.53f,.51f),0,.2f);
        grass=Mat("Lawn",new Color(.22f,.36f,.18f),0,.1f);bark=Mat("Bark",new Color(.24f,.17f,.12f),0,.1f);leaf=Mat("Leaves",new Color(.16f,.3f,.15f),0,.15f);
        glass=Mat("CityGlass",new Color(.18f,.36f,.43f),.55f,.8f);brick=Mat("Terracotta",new Color(.50f,.28f,.19f),0,.2f);cream=Mat("WarmFacade",new Color(.65f,.61f,.5f),0,.2f);
        red=Mat("TrafficRed",new Color(.65f,.06f,.05f),.1f,.35f);yellow=Mat("RoadPaint",new Color(.88f,.74f,.26f),0,.25f);
        font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        const string textPath=Folder+"/SignTypography.mat";fontMaterial=AssetDatabase.LoadAssetAtPath<Material>(textPath);
        if(!fontMaterial){fontMaterial=new Material(font.material){name="SignTypography"};fontMaterial.SetFloat("_CullMode",2);AssetDatabase.CreateAsset(fontMaterial,textPath);}
    }
    static Material Mat(string name,Color color,float metal,float smooth,Color? emission=null)
    {
        string path=Folder+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name};AssetDatabase.CreateAsset(m,path);}
        m.SetColor("_BaseColor",color);m.SetFloat("_Metallic",metal);m.SetFloat("_Smoothness",smooth);m.enableInstancing=true;
        if(emission.HasValue){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",emission.Value);}EditorUtility.SetDirty(m);return m;
    }
    static void CleanSigns()
    {
        Directory.CreateDirectory("Docs/PremiumDistrict");var audit=new List<string>();
        foreach(var label in Object.FindObjectsByType<TextMesh>(FindObjectsInactive.Include,FindObjectsSortMode.None))
        {audit.Add(label.name+" | "+label.text+" | "+label.transform.position);Object.DestroyImmediate(label.gameObject);}
        foreach(var label in Object.FindObjectsByType<TextMeshPro>(FindObjectsInactive.Include,FindObjectsSortMode.None))
        {audit.Add(label.name+" | "+label.text+" | "+label.transform.position);Object.DestroyImmediate(label.gameObject);}
        foreach(var canvas in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            if(canvas.renderMode==RenderMode.WorldSpace)audit.Add("World-space canvas retained for review: "+canvas.name);
        if(!File.Exists("Docs/PremiumDistrict/sign-audit-before.txt"))File.WriteAllLines("Docs/PremiumDistrict/sign-audit-before.txt",audit);
        foreach(string name in new[]{"Sign backdrop","Gaming campaign panel","Campaign glow","Forecourt safety glazing","Forecourt side guard"})
            foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None).Where(t=>t.name==name).ToArray())Object.DestroyImmediate(t.gameObject);
        foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None).Where(t=>t.name.StartsWith("Floor grid")).ToArray())Object.DestroyImmediate(t.gameObject);
    }
    static void PremiumInterior()
    {
        foreach(var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include,FindObjectsSortMode.None))
        {
            if(r.name=="Floor")r.sharedMaterial=stone;
            else if(r.name=="Back Wall" || r.name=="Left Wall" || r.name=="Right Wall" || r.name.StartsWith("Stockroom partition") || r.name=="Stockroom lintel" || r.name=="Full ceiling")r.sharedMaterial=ivory;
            else if(r.name.Contains("tile seam") || r.name.StartsWith("Floor grid"))r.sharedMaterial=concrete;
            else if(r.name=="Counter" || r.name.Contains("desktop") || r.name.Contains("display surface") || r.name=="Assembly Table")r.sharedMaterial=ivory;
            else if(r.sharedMaterial && (r.sharedMaterial.name.StartsWith("LED_Cyan") || r.sharedMaterial.name.StartsWith("LED_Purple")))r.sharedMaterial=cyan;
            else if(r.sharedMaterial && r.sharedMaterial.name.StartsWith("LED_White"))r.sharedMaterial=lightWhite;
            else if(r.name=="Acoustic wall panel")r.sharedMaterial=navy;
            else if(r.name=="Acoustic diffuser" || r.name.Contains("ribbed front"))r.sharedMaterial=steel;
        }
        Sign("Primary indoor brand","CỬA HÀNG CÔNG NGHỆ",new Vector3(0,4.28f,11.35f),new Vector2(5.8f,.75f),7,0,navy,Color.white);
        Sign("Exterior store brand","CỬA HÀNG CÔNG NGHỆ",new Vector3(0,4.5f,-10.02f),new Vector2(6,.72f),7,0,navy,Color.white);
        Sign("Checkout wayfinding","CHECKOUT",new Vector3(0,.57f,3.19f),new Vector2(1.55f,.3f),3,0,navy,Color.white);
        Sign("Assembly wayfinding","PC LAB",new Vector3(0,.56f,-3.225f),new Vector2(1.45f,.28f),3,0,navy,Color.white);
        Sign("Warehouse wayfinding","STOCKROOM",new Vector3(-2.4f,2.3f,11.375f),new Vector2(1.65f,.32f),2.8f,0,navy,Color.white);
        Sign("Left department","PERIPHERALS",new Vector3(-6.8f,3.55f,11.375f),new Vector2(3,.38f),3.2f,0,navy,Color.white);
        Sign("Right department","COMPONENTS",new Vector3(6.8f,3.55f,11.375f),new Vector2(3,.38f),3.2f,0,navy,Color.white);
        // Dedicated display lighting, kept unshadowed for predictable mid-range cost.
        for(int side=-1;side<=1;side+=2)for(int bay=0;bay<3;bay++)
        {
            Vector3 p=new Vector3(side*9.25f,3.2f,-4.5f+bay*4.7f);var go=new GameObject("Display downlight");go.transform.SetParent(district,false);go.transform.position=p;go.transform.rotation=Quaternion.Euler(90,0,0);
            var l=go.AddComponent<Light>();l.type=LightType.Spot;l.spotAngle=85;l.range=5;l.intensity=5;l.color=new Color(1,.98f,.94f);l.shadows=LightShadows.None;
        }
        Region(new Vector2(0,4),new Vector2(24,28),new Color(.12f,.43f,.47f));
        Region(new Vector2(0,14.75f),new Vector2(23.5f,6),new Color(.3f,.34f,.38f));
    }
    static void Street()
    {
        // A single continuous ground collider prevents cracks or falls between road and sidewalk.
        var ground=Box("District ground",new Vector3(0,-.3f,-10),new Vector3(120,.5f,100),concrete,true,true);
        Box("Two way asphalt road",new Vector3(0,-.035f,-24),new Vector3(119.8f,.025f,12),asphalt);
        Region(new Vector2(0,-24),new Vector2(120,12),new Color(.12f,.16f,.2f));
        Box("North sidewalk",new Vector3(0,.015f,-14),new Vector3(119.8f,.12f,8),concrete,true,true);
        Box("South sidewalk",new Vector3(0,.015f,-33),new Vector3(119.8f,.12f,6),concrete,true,true);
        Region(new Vector2(0,-14),new Vector2(120,8),new Color(.46f,.5f,.49f));Region(new Vector2(0,-33),new Vector2(120,6),new Color(.46f,.5f,.49f));
        // Flush accessible crossing ramps, no high step for the existing CharacterController.
        for(int x=-55;x<=55;x+=8)Box("Center lane dash",new Vector3(x,-.016f,-24),new Vector3(3,.008f,.13f),yellow);
        for(int lane=-1;lane<=1;lane+=2)Box("Road edge line",new Vector3(0,-.015f,-24+lane*5.6f),new Vector3(119,.008f,.12f),ivory);
        for(int z=-29;z<=-19;z+=2)Box("Pedestrian crossing stripe",new Vector3(0,-.01f,z),new Vector3(4.5f,.012f,.8f),ivory);
        Region(new Vector2(0,-24),new Vector2(4.5f,12),new Color(.75f,.78f,.74f));
        Box("Customer parking",new Vector3(26,-.025f,-3),new Vector3(23,.03f,20),asphalt);
        Region(new Vector2(26,-3),new Vector2(23,20),new Color(.21f,.26f,.29f));
        for(int bay=0;bay<5;bay++)
        {float x=17+bay*4.5f;Box("Parking bay line",new Vector3(x,-.003f,-5),new Vector3(.1f,.012f,5.8f),ivory);if(bay<4)Car(new Vector3(x+2,0,-5),bay);}
        Box("Parking stop line",new Vector3(26,-.003f,-8),new Vector3(22,.012f,.1f),ivory);
        for(int side=-1;side<=1;side+=2)
        {
            Box("District side boundary",new Vector3(side*59.6f,1.7f,-10),new Vector3(.5f,3.4f,100),navy,true);
            Box("District end boundary",new Vector3(0,1.7f,side<0?-59.7f:39.7f),new Vector3(120,3.4f,.5f),navy,true);
        }
        // Green courtyards behind neighboring buildings break up the paved block.
        Box("North courtyard lawn",new Vector3(0,-.01f,29),new Vector3(116,.04f,18),grass);
    }
    static void Buildings()
    {
        string[] names={"NORTH CAFE","DAILY MARKET","CITY WORKSPACE","HOME & LIVING","STUDIO 24","CORNER BOOKS"};
        for(int i=0;i<6;i++)Building(new Vector3(-45+i*18,0,-43),15,14,2+i%3,names[i],i%2==0?ivory:cream,180);
        Building(new Vector3(-39,0,9),24,24,3,"CITY RESIDENCES",cream,0);
        Building(new Vector3(42,0,21),25,24,4,"DESIGN HOUSE",ivory,0);
        // Tech Store's exterior side walls get a premium plinth, parapet and vertical pilasters.
        Box("Store roof parapet",new Vector3(0,5.3f,4),new Vector3(24.4f,.45f,28.2f),navy);
        for(int side=-1;side<=1;side+=2)
        {
            Box("Store exterior plinth",new Vector3(side*12.18f,.4f,4),new Vector3(.15f,.8f,28),steel);
            for(int z=-8;z<=16;z+=6)Box("Store facade pier",new Vector3(side*12.18f,2.6f,z),new Vector3(.2f,5.2f,.2f),navy);
        }
    }
    static void Building(Vector3 p,float width,float depth,int floors,string title,Material facade,float yaw)
    {
        float h=floors*3.2f+1.2f;Box(title+" building",p+Vector3.up*h*.5f,new Vector3(width,h,depth),facade,true);
        Region(new Vector2(p.x,p.z),new Vector2(width,depth),new Color(.48f,.54f,.57f));
        float face=yaw==180?p.z+depth*.5f:p.z-depth*.5f;float outward=yaw==180?1:-1;
        Box(title+" ground shopfront",new Vector3(p.x,1.7f,face+outward*.035f),new Vector3(width-.6f,2.8f,.08f),glass);
        Box(title+" door",new Vector3(p.x,1.45f,face+outward*.09f),new Vector3(1.4f,2.6f,.08f),navy);
        Box("Door glass inset",new Vector3(p.x,1.65f,face+outward*.14f),new Vector3(1.14f,1.8f,.025f),glass);
        Box("Door handle",new Vector3(p.x+.44f,1.3f,face+outward*.18f),new Vector3(.035f,.4f,.045f),steel);
        for(int mullion=-2;mullion<=2;mullion++)Box("Shopfront mullion",new Vector3(p.x+mullion*(width-.8f)/4,1.7f,face+outward*.1f),new Vector3(.07f,2.85f,.08f),navy);
        for(int floor=1;floor<floors;floor++)
        {
            float y=3.5f+floor*3.15f;
            Box("Facade floor cornice",new Vector3(p.x,y-1.5f,face+outward*.13f),new Vector3(width+.1f,.15f,.3f),concrete);
            for(int bay=-2;bay<=2;bay++)
            {
                Vector3 wp=new Vector3(p.x+bay*(width/6),y,face+outward*.045f);
                Box("Window surround",wp,new Vector3(1.9f,2,.12f),navy);Box("Upper window glazing",wp+Vector3.forward*outward*.08f,new Vector3(1.67f,1.77f,.025f),glass);
                Box("Window sill",wp+new Vector3(0,-1.03f,outward*.14f),new Vector3(2.1f,.12f,.35f),ivory);
                Box("Window vertical bar",wp+Vector3.forward*outward*.105f,new Vector3(.055f,1.77f,.02f),steel);
            }
        }
        Box("Roof cap",p+Vector3.up*(h+.15f),new Vector3(width+.45f,.3f,depth+.45f),navy);
        for(int side=-1;side<=1;side+=2)Box("Roof parapet wall",p+new Vector3(side*(width*.5f-.1f),h+.4f,0),new Vector3(.2f,.5f,depth),facade);
        Box("Shop canopy",new Vector3(p.x,3.35f,face+outward*.7f),new Vector3(width+.1f,.16f,1.4f),title.Contains("CAFE")?brick:navy);
        Sign(title+" fascia",title,new Vector3(p.x,3.85f,face+outward*.16f),new Vector2(width*.65f,.55f),5,yaw,navy,Color.white);
        // Side window reliefs make the oblique street view read as a building, not a blank cube.
        for(int side=-1;side<=1;side+=2)for(int level=1;level<floors;level++)for(int bay=-1;bay<=1;bay++)
            Box("Side elevation window",p+new Vector3(side*(width*.5f+.025f),4+level*3.1f,bay*depth*.25f),new Vector3(.05f,1.65f,1.6f),glass);
    }
    static void StreetFurniture()
    {
        for(int x=-51;x<=51;x+=17)
        {
            if(Mathf.Abs(x)>6)foreach(float z in new[]{-15.3f,-33.4f})Tree(new Vector3(x,0,z));
            StreetLamp(new Vector3(x+5,0,-16.4f));StreetLamp(new Vector3(x+5,0,-31.5f));
            Bench(new Vector3(x-3,0,-12.5f));Bin(new Vector3(x-5,0,-12.5f));
        }
        for(int i=0;i<5;i++)Tree(new Vector3(-50+i*24,0,30));
        for(int i=0;i<4;i++)Car(new Vector3(-42+i*25,0,-20.8f),i+1).transform.rotation=Quaternion.Euler(0,90,0);
        // Low planters define the parking edge while keeping the entrance/crossing clear.
        for(int side=-1;side<=1;side+=2)
        {
            Box("Planter retaining wall",new Vector3(side*8,.35f,-11.7f),new Vector3(4,.7f,1.2f),ivory,true);
            Box("Planter greenery",new Vector3(side*8,.8f,-11.7f),new Vector3(3.75f,.35f,.95f),leaf);
        }
        foreach(float z in new[]{-17.2f,-30.8f})
        {
            Pole("Crossing sign post",new Vector3(3.8f,1.4f,z),.08f,2.8f,steel,true);
            Box("Crossing traffic sign",new Vector3(3.8f,2.6f,z),new Vector3(.65f,.65f,.065f),navy);
            Box("Crossing icon stripe",new Vector3(3.8f,2.6f,z-.045f),new Vector3(.45f,.08f,.02f),ivory);
        }
        Pole("Stop sign post",new Vector3(56,1.4f,-17),.075f,2.8f,steel,true);
        Sign("Stop sign","STOP",new Vector3(56,2.6f,-17.1f),new Vector2(.75f,.55f),3,0,red,Color.white);
        // Cafe terrace outside the facade, off the pedestrian crossing.
        for(int i=0;i<3;i++)
        {
            var p=new Vector3(-49+i*4,0,-33.8f);Pole("Cafe table top",p+Vector3.up*.8f,.85f,.07f,cream);Pole("Cafe pedestal",p+Vector3.up*.4f,.12f,.8f,steel,true);
            for(int side=-1;side<=1;side+=2){Box("Cafe seat",p+new Vector3(side*.8f,.45f,0),new Vector3(.45f,.09f,.45f),brick,true);Box("Cafe chair back",p+new Vector3(side*1.02f,.72f,0),new Vector3(.075f,.55f,.45f),steel);}
        }
    }
    static void Tree(Vector3 p)
    {
        Box("Tree pit border",p+new Vector3(0,.1f,0),new Vector3(1.9f,.2f,1.9f),navy,true);Box("Tree pit soil",p+new Vector3(0,.21f,0),new Vector3(1.65f,.03f,1.65f),bark);
        Pole("Street tree trunk",p+Vector3.up*1.9f,.24f,3.8f,bark,true);
        Sphere("Tree canopy",p+Vector3.up*4.7f,new Vector3(3.8f,3.3f,3.8f),leaf);Sphere("Tree crown",p+new Vector3(.6f,5.5f,0),new Vector3(2.6f,2.4f,2.6f),leaf);
    }
    static void StreetLamp(Vector3 p)
    {
        Pole("Street light pole",p+Vector3.up*3,.075f,6,steel,true);Box("Street lamp arm",p+new Vector3(0,5.9f,.65f),new Vector3(.1f,.1f,1.3f),steel);
        Box("Street lamp housing",p+new Vector3(0,5.85f,1.3f),new Vector3(.4f,.15f,.7f),navy);Box("Street lamp lens",p+new Vector3(0,5.765f,1.3f),new Vector3(.31f,.015f,.55f),lightWhite);
    }
    static void Bench(Vector3 p)
    {
        for(int slat=0;slat<4;slat++){Box("Bench seat slat",p+new Vector3(0,.55f,(slat-1.5f)*.13f),new Vector3(1.9f,.08f,.10f),cream);Box("Bench back slat",p+new Vector3(0,.76f+slat*.13f,.28f),new Vector3(1.9f,.1f,.075f),cream);}
        Box("Public bench collider",p+new Vector3(0,.6f,0),new Vector3(2,1.2f,.7f),navy,true).GetComponent<Renderer>().enabled=false;
        for(int side=-1;side<=1;side+=2)Box("Bench steel leg",p+new Vector3(side*.72f,.3f,0),new Vector3(.09f,.6f,.65f),steel);
    }
    static void Bin(Vector3 p){Pole("Street waste bin",p+Vector3.up*.55f,.55f,1.1f,navy,true);Pole("Waste bin lid",p+Vector3.up*1.13f,.62f,.08f,steel);Box("Bin slot",p+new Vector3(0,.93f,-.28f),new Vector3(.32f,.15f,.02f),asphalt);}
    static GameObject Car(Vector3 p,int style)
    {
        int start=district.childCount;
        var paint=style%3==0?ivory:style%3==1?navy:brick;
        Box("Parked car collision",p+Vector3.up*.75f,new Vector3(1.9f,1.5f,4.3f),paint,true).GetComponent<Renderer>().enabled=false;
        Box("Car lower body",p+Vector3.up*.6f,new Vector3(1.85f,.65f,4.2f),paint);Box("Car hood",p+new Vector3(0,.92f,-1.38f),new Vector3(1.78f,.15f,1.2f),paint);
        Box("Car cabin glass",p+new Vector3(0,1.2f,.2f),new Vector3(1.61f,.65f,2.1f),glass);Box("Car roof",p+new Vector3(0,1.55f,.3f),new Vector3(1.55f,.1f,1.8f),paint);
        Box("Car front bumper",p+new Vector3(0,.45f,-2.12f),new Vector3(1.75f,.18f,.08f),steel);Box("Car rear bumper",p+new Vector3(0,.45f,2.12f),new Vector3(1.75f,.18f,.08f),steel);
        for(int side=-1;side<=1;side+=2)
        {
            for(int axle=-1;axle<=1;axle+=2){var wheel=Pole("Car wheel",p+new Vector3(side*.94f,.4f,axle*1.35f),.66f,.20f,asphalt);wheel.transform.rotation=Quaternion.Euler(0,0,90);var rim=Pole("Alloy wheel",p+new Vector3(side*1.05f,.4f,axle*1.35f),.39f,.015f,steel);rim.transform.rotation=Quaternion.Euler(0,0,90);}
            Box("Headlight",p+new Vector3(side*.64f,.77f,-2.115f),new Vector3(.42f,.18f,.025f),lightWhite);Box("Rear lamp",p+new Vector3(side*.64f,.77f,2.115f),new Vector3(.42f,.15f,.025f),red);
            Box("Car door pillar",p+new Vector3(side*.82f,1.2f,.25f),new Vector3(.055f,.6f,.07f),paint);Box("Side mirror",p+new Vector3(side*1.03f,1.15f,-.55f),new Vector3(.22f,.13f,.26f),paint);
        }
        var parts=Enumerable.Range(start,district.childCount-start).Select(i=>district.GetChild(i)).ToArray();
        var group=new GameObject("Parked city car");group.transform.SetParent(district,false);group.transform.position=p;foreach(var part in parts)part.SetParent(group.transform,true);return group;
    }
    static void Lighting()
    {
        foreach(var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))if(light.type!=LightType.Directional && !light.name.Contains("Display downlight")){light.color=new Color(1,.98f,.95f);light.intensity=light.name.Contains("Stockroom")?12:6;}
        var sun=GameObject.Find("Sun Light").GetComponent<Light>();sun.transform.rotation=Quaternion.Euler(48,-32,0);sun.color=new Color(1,.97f,.92f);sun.intensity=1.5f;sun.shadows=LightShadows.Soft;sun.shadowStrength=.6f;
        RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.75f,.78f,.82f);var sh=new SphericalHarmonicsL2();sh.AddAmbientLight(new Color(.75f,.78f,.82f));RenderSettings.ambientProbe=sh;
        RenderSettings.fog=false;
        var sky=AssetDatabase.LoadAssetAtPath<Material>(Folder+"/DaySky.mat");if(!sky){sky=new Material(Shader.Find("Skybox/Procedural")){name="DaySky"};AssetDatabase.CreateAsset(sky,Folder+"/DaySky.mat");}
        sky.SetColor("_SkyTint",new Color(.52f,.65f,.8f));sky.SetColor("_GroundColor",new Color(.46f,.49f,.5f));sky.SetFloat("_Exposure",1.1f);sky.SetFloat("_AtmosphereThickness",1);RenderSettings.skybox=sky;RenderSettings.sun=sun;
        foreach(var volume in Object.FindObjectsByType<Volume>(FindObjectsSortMode.None))
        {
            if(!volume.sharedProfile)continue;
            const string path=Folder+"/PremiumVolume.asset";var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if(!profile){profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,path);var bloom=profile.Add<Bloom>();bloom.intensity.Override(.06f);bloom.threshold.Override(1.4f);AssetDatabase.AddObjectToAsset(bloom,profile);var tone=profile.Add<Tonemapping>();tone.mode.Override(TonemappingMode.ACES);AssetDatabase.AddObjectToAsset(tone,profile);}
            volume.sharedProfile=profile;
        }
        var probeObject=new GameObject("Premium showroom reflection");probeObject.transform.SetParent(district,false);probeObject.transform.position=new Vector3(0,2,3);
        var probe=probeObject.AddComponent<ReflectionProbe>();probe.mode=ReflectionProbeMode.Realtime;probe.refreshMode=ReflectionProbeRefreshMode.OnAwake;probe.timeSlicingMode=ReflectionProbeTimeSlicingMode.AllFacesAtOnce;probe.resolution=128;probe.size=new Vector3(24,5,28);probe.boxProjection=true;probe.intensity=.5f;
    }
    static void Bake()
    {
        var surface=Object.FindFirstObjectByType<NavMeshSurface>();surface.RemoveData();surface.navMeshData=null;
        // Exterior navigation connects through the automatic entrance: exclude movable leaves from bake.
        foreach(var door in Object.FindObjectsByType<TechStoreSlidingDoors>(FindObjectsSortMode.None))foreach(var t in new[]{door.left,door.right}){var modifier=t.GetComponent<NavMeshModifier>();if(modifier)modifier.ignoreFromBuild=true;}
        surface.overrideVoxelSize=true;surface.voxelSize=.12f;Physics.SyncTransforms();surface.BuildNavMesh();
        if(!surface.navMeshData)throw new Exception("District navigation bake failed");
        const string path="Assets/Scenes/TechStoreDistrictNavigation.asset";var old=AssetDatabase.LoadAssetAtPath<NavMeshData>(path);
        if(old){EditorUtility.CopySerialized(surface.navMeshData,old);surface.RemoveData();surface.navMeshData=old;surface.AddData();EditorUtility.SetDirty(old);}else AssetDatabase.CreateAsset(surface.navMeshData,path);
        EditorUtility.SetDirty(surface);
    }
    static void Region(Vector2 p,Vector2 size,Color color)=>regions.Add(new StoreMapRegion{center=p,size=size,color=color});
    static GameObject Box(string name,Vector3 p,Vector3 size,Material m,bool collision=false,bool walkable=false)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(district,false);g.transform.position=p;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=m;
        if(!collision)Object.DestroyImmediate(g.GetComponent<Collider>());else if(!walkable){var mod=g.AddComponent<NavMeshModifier>();mod.overrideArea=true;mod.area=1;}
        GameObjectUtility.SetStaticEditorFlags(g,StaticEditorFlags.BatchingStatic);return g;
    }
    static GameObject Pole(string name,Vector3 p,float diameter,float height,Material m,bool collision=false)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cylinder);g.name=name;g.transform.SetParent(district,false);g.transform.position=p;g.transform.localScale=new Vector3(diameter,height*.5f,diameter);g.GetComponent<Renderer>().sharedMaterial=m;
        if(!collision)Object.DestroyImmediate(g.GetComponent<Collider>());else{var mod=g.AddComponent<NavMeshModifier>();mod.overrideArea=true;mod.area=1;}GameObjectUtility.SetStaticEditorFlags(g,StaticEditorFlags.BatchingStatic);return g;
    }
    static void Sphere(string name,Vector3 p,Vector3 size,Material m){var g=GameObject.CreatePrimitive(PrimitiveType.Sphere);g.name=name;g.transform.SetParent(district,false);g.transform.position=p;g.transform.localScale=size;Object.DestroyImmediate(g.GetComponent<Collider>());g.GetComponent<Renderer>().sharedMaterial=m;GameObjectUtility.SetStaticEditorFlags(g,StaticEditorFlags.BatchingStatic);}
    static void Sign(string name,string text,Vector3 p,Vector2 size,float fontsize,float yaw,Material panel,Color color)
    {
        var back=Box(name+" panel",p+Quaternion.Euler(0,yaw,0)*new Vector3(0,0,.04f),new Vector3(size.x+.12f,size.y+.1f,.06f),panel);back.transform.rotation=Quaternion.Euler(0,yaw,0);
        var g=new GameObject(name);g.transform.SetParent(signs,false);g.transform.position=p;g.transform.rotation=Quaternion.Euler(0,yaw,0);
        var label=g.AddComponent<TextMeshPro>();label.font=font;label.fontSharedMaterial=fontMaterial;label.text=text;label.fontSize=fontsize;label.enableAutoSizing=true;label.fontSizeMin=1;label.fontSizeMax=fontsize;label.rectTransform.sizeDelta=size;label.alignment=TextAlignmentOptions.Center;label.color=color;label.enableWordWrapping=false;
    }
    public static void Capture()
    {
        ShaderUtil.allowAsyncCompilation=false;Directory.CreateDirectory("Docs/PremiumDistrict");
        Shot("Interior",new Vector3(7,2.9f,-8),new Vector3(-1,1.8f,5));Shot("Street",new Vector3(9,3,-13),new Vector3(-12,4,-39));Shot("Storefront",new Vector3(2,3,-32),new Vector3(0,2,-8));Shot("District",new Vector3(49,38,-53),new Vector3(0,0,-9));
    }
    static void Shot(string name,Vector3 p,Vector3 target)
    {
        var g=new GameObject("Premium evidence camera");var c=g.AddComponent<Camera>();g.transform.position=p;g.transform.LookAt(target);c.fieldOfView=68;c.farClipPlane=250;c.allowHDR=true;c.GetUniversalAdditionalCameraData().renderPostProcessing=true;
        var rt=new RenderTexture(1600,900,24);var prev=RenderTexture.active;c.targetTexture=rt;c.Render();c.Render();RenderTexture.active=rt;var image=new Texture2D(1600,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1600,900),0,0);image.Apply();File.WriteAllBytes("Docs/PremiumDistrict/"+name+".png",image.EncodeToPNG());c.targetTexture=null;RenderTexture.active=prev;rt.Release();Object.DestroyImmediate(rt);Object.DestroyImmediate(image);Object.DestroyImmediate(g);
    }
}
