#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>
/// Non-destructive visual preview builder. Never writes to the original TechStore scene.
/// All new geometry is visual only: no colliders, no physics or NavMesh changes.
/// </summary>
public static class TechStoreVisualUpgrade
{
    const string SourceScene = "Assets/Scenes/TechStore.unity";
    const string PreviewScene = "Assets/Scenes/TechStore_VisualPreview.unity";
    const string RootPath = "Assets/TechStoreVisuals";
    const string MaterialsPath = RootPath + "/Materials";

    [MenuItem("Tools/Tech Store/Visual Upgrade/Create Preview Scene (Safe)")]
    public static void CreatePreview()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Tech Store Visual Upgrade", "Stop Play Mode before creating a visual preview.", "OK");
            return;
        }
        if (!File.Exists(SourceScene))
        {
            EditorUtility.DisplayDialog("Tech Store Visual Upgrade", "Cannot find Assets/Scenes/TechStore.unity", "OK");
            return;
        }
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(PreviewScene) != null)
        {
            if (EditorUtility.DisplayDialog("Preview exists", "A visual preview scene already exists. Open it without overwriting anything?", "Open preview", "Cancel"))
                EditorSceneManager.OpenScene(PreviewScene, OpenSceneMode.Single);
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!EditorUtility.DisplayDialog("Create safe visual preview",
            "A NEW scene will be created: TechStore_VisualPreview.unity. The original TechStore.unity, NavMesh and gameplay scripts will not be changed. Continue?", "Create preview", "Cancel")) return;

        // Save as copy, then open the copy. The original scene is never edited.
        Scene original = EditorSceneManager.OpenScene(SourceScene, OpenSceneMode.Single);
        if (!EditorSceneManager.SaveScene(original, PreviewScene, true))
        {
            EditorUtility.DisplayDialog("Error", "Could not save a preview copy of the scene.", "OK");
            return;
        }
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene(PreviewScene, OpenSceneMode.Single);
        EnsureFolders();

        Material wall = Mat("Wall_Navy", "#182235", 0.07f, 0.20f);
        Material floor = Mat("Floor_Graphite", "#252C3D", 0.17f, 0.54f);
        Material metal = Mat("Fixture_Slate", "#303C52", 0.40f, 0.55f);
        Material counter = Mat("Counter_Midnight", "#28364D", 0.34f, 0.56f);
        Material product = Mat("Product_Dark", "#131924", 0.23f, 0.64f);
        Material keys = Mat("Keys_Charcoal", "#30384D", 0.15f, 0.45f);
        Material cyan = Mat("LED_Cyan", "#17DCCF", 0.0f, 0.50f, "#17DCCF", 2.6f);
        Material purple = Mat("LED_Purple", "#8A70FF", 0.0f, 0.50f, "#8A70FF", 2.5f);
        Material white = Mat("LED_White", "#D8F4FA", 0.0f, 0.30f, "#D8F4FA", 1.8f);
        Material npcSkin = Mat("NPC_Skin", "#D5AB86", 0f, 0.38f);
        Material npcPants = Mat("NPC_Pants", "#171C2A", 0.08f, 0.40f);

        Paint("Floor", floor); Paint("Back Wall", wall);
        Paint("Left Wall", wall); Paint("Right Wall", wall);
        Paint("Counter", counter); Paint("Assembly Table", metal);
        Paint("Shelf Left", metal); Paint("Shelf Right", metal);

        var root = new GameObject("__TS_VisualUpgrade_ONLY__");
        var t = root.transform;
        // Decorative meshes have NO colliders: physics and baked navigation stay untouched.
        Cube(t, "Ceiling matte panel", new Vector3(0, 4.11f, 0), new Vector3(11.65f, .10f, 11.65f), wall);
        Cube(t, "Assembly top", new Vector3(0, 1.017f, -2.5f), new Vector3(2.75f, .035f, 1.35f), product);
        Cube(t, "Assembly edge cyan", new Vector3(0, 1.03f, -3.205f), new Vector3(2.8f, .045f, .027f), cyan);
        Cube(t, "Counter top", new Vector3(0, 1.11f, 3.8f), new Vector3(3.05f, .05f, 1.12f), product);
        Cube(t, "Counter front cyan", new Vector3(0, .92f, 3.226f), new Vector3(2.85f, .035f, .03f), cyan);
        Cube(t, "Counter front base", new Vector3(0, .12f, 3.226f), new Vector3(2.85f, .055f, .03f), purple);

        // Floor grid gives the box-shaped prototype a showroom look without changing the floor collider.
        for (int i = -5; i <= 5; i += 2)
        {
            Cube(t, "Floor grid X " + i, new Vector3(i, .009f, 0), new Vector3(.013f, .012f, 11.30f), metal);
            Cube(t, "Floor grid Z " + i, new Vector3(0, .009f, i), new Vector3(11.30f, .012f, .013f), metal);
        }
        for (int i = -1; i <= 1; i += 2)
        {
            float x = i * 4.2f;
            Cube(t, "Shelf left light strip " + i, new Vector3(x - .62f, 1.37f, 1.10f), new Vector3(.025f, .025f, 2.80f), cyan);
            Cube(t, "Shelf right light strip " + i, new Vector3(x + .62f, 1.37f, 1.10f), new Vector3(.025f, .025f, 2.80f), purple);
            Cube(t, "Wall LED " + i, new Vector3(i * 5.8f, 2.25f, 0), new Vector3(.04f, 2.80f, .065f), purple);
        }
        Cube(t, "Back accent line", new Vector3(0, 3.47f, 5.78f), new Vector3(8.2f, .04f, .04f), cyan);
        Cube(t, "Back lower line", new Vector3(0, .60f, 5.78f), new Vector3(9.8f, .035f, .04f), purple);
        Cube(t, "Sign backdrop", new Vector3(0, 2.82f, 5.77f), new Vector3(5.5f, .93f, .07f), product);
        Label(t, "Biển hiệu cửa hàng", "CỬA HÀNG CÔNG NGHỆ", new Vector3(0, 2.96f, 5.66f), .055f, white);
        Label(t, "Tagline", "PC BUILDS  /  GAMING GEAR  /  COMPONENTS", new Vector3(0, 2.57f, 5.65f), .019f, cyan);
        Label(t, "Checkout sign", "CHECKOUT", new Vector3(0, .52f, 3.217f), .026f, white);

        for (int x = -3; x <= 3; x += 3)
        {
            Cube(t, "Ceiling LED fixture " + x, new Vector3(x, 3.93f, -.3f), new Vector3(1.45f, .035f, .30f), white);
            Cube(t, "Ceiling frame " + x, new Vector3(x, 3.965f, -.3f), new Vector3(1.55f, .04f, .36f), metal);
        }
        PointLight(t, "Showroom fill cyan", new Vector3(-3.9f, 3.45f, .9f), new Color(.32f, .87f, 1f));
        PointLight(t, "Showroom fill violet", new Vector3(3.9f, 3.45f, .9f), new Color(.58f, .43f, 1f));
        PointLight(t, "Checkout warm fill", new Vector3(0, 3.35f, 3.1f), new Color(1f, .88f, .70f));
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(.34f, .39f, .52f);
        var sunlight = GameObject.Find("Sun Light")?.GetComponent<Light>();
        if (sunlight != null) { sunlight.intensity = .8f; sunlight.color = new Color(.84f,.91f,1f); }

        ProductVisual("Keyboard", ProductKind.Keyboard, product, keys, cyan, purple);
        ProductVisual("Mouse", ProductKind.Mouse, product, keys, cyan, purple);
        ProductVisual("SSD", ProductKind.Ssd, product, keys, cyan, purple);
        var npcStyler = root.AddComponent<TechStoreNpcVisuals>();
        npcStyler.shirtMaterial = metal;
        npcStyler.altShirtMaterial = purple;
        npcStyler.skinMaterial = npcSkin;
        npcStyler.pantsMaterial = npcPants;
        npcStyler.highlightMaterial = cyan;

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Visual preview created",
            "The preview scene is open. Press Play > New Game to inspect the visuals and NPC. Original TechStore.unity and NavMesh are unchanged. This preview is NOT added to Build Settings.", "OK");
    }

    enum ProductKind { Keyboard, Mouse, Ssd }

    static void ProductVisual(string objectName, ProductKind kind, Material shell, Material accent, Material cyan, Material purple)
    {
        var product = GameObject.Find(objectName);
        if (product == null) { Debug.LogWarning("Visual upgrade: missing display " + objectName); return; }
        var marker = new GameObject("__TS_VisualModel");
        marker.transform.SetParent(product.transform, false);
        var renderer = product.GetComponent<MeshRenderer>();
        if (renderer != null) renderer.enabled = false; // Keep original collider and interaction script.
        if (kind == ProductKind.Keyboard)
        {
            LocalCube(marker.transform, "Keyboard body", new Vector3(0,-.28f,0), new Vector3(.96f,.43f,.94f), shell);
            for (int row = 0; row < 4; row++)
                for (int col = 0; col < 10; col++)
                {
                    var mat = row == 0 && col % 3 == 0 ? cyan : (col == 0 ? purple : accent);
                    LocalCube(marker.transform, "Key", new Vector3((col - 4.5f)*.088f,.135f,(row - 1.5f)*.20f), new Vector3(.071f,.13f,.16f), mat);
                }
        }
        else if (kind == ProductKind.Mouse)
        {
            LocalPrimitive(marker.transform, PrimitiveType.Sphere, "Mouse shell", new Vector3(0,-.16f,0), new Vector3(.86f,.68f,.95f), shell);
            LocalCube(marker.transform, "Mouse LED", new Vector3(0,.19f,-.06f), new Vector3(.10f,.042f,.54f), cyan);
            LocalCube(marker.transform, "Mouse wheel", new Vector3(0,.23f,.24f), new Vector3(.13f,.10f,.13f), accent);
        }
        else
        {
            LocalCube(marker.transform, "SSD enclosure", new Vector3(0,-.20f,0), new Vector3(.95f,.60f,.94f), shell);
            LocalCube(marker.transform, "SSD top plate", new Vector3(0,.13f,0), new Vector3(.82f,.06f,.80f), accent);
            LocalCube(marker.transform, "SSD stripe", new Vector3(0,.20f,-.11f), new Vector3(.65f,.035f,.12f), cyan);
        }
    }

    static void Paint(string name, Material material)
    {
        var go = GameObject.Find(name);
        if (go == null) { Debug.LogWarning("Visual upgrade: missing " + name); return; }
        var r = go.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = material;
    }

    static GameObject Cube(Transform parent, string name, Vector3 position, Vector3 scale, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, true);
        go.transform.position = position;
        go.transform.localScale = scale;
        var collider = go.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static GameObject LocalPrimitive(Transform parent, PrimitiveType type, string name, Vector3 local, Vector3 scale, Material mat)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = local;
        go.transform.localScale = scale;
        var collider = go.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static void LocalCube(Transform parent, string name, Vector3 local, Vector3 scale, Material mat)
        => LocalPrimitive(parent, PrimitiveType.Cube, name, local, scale, mat);

    static void Label(Transform parent, string name, string text, Vector3 position, float size, Material mat)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = position;
        var label = go.AddComponent<TextMesh>();
        label.text = text;
        label.fontSize = 90;
        label.characterSize = size;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.color = Color.white;
        // TextMesh uses its font material. Material is intentionally not overwritten.
    }

    static void PointLight(Transform parent, string name, Vector3 pos, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        var l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.range = 5.0f;
        l.intensity = 2f;
        l.shadows = LightShadows.None;
    }

    static void EnsureFolders()
    {
        if (!AssetDatabase.IsValidFolder(RootPath)) AssetDatabase.CreateFolder("Assets", "TechStoreVisuals");
        if (!AssetDatabase.IsValidFolder(MaterialsPath)) AssetDatabase.CreateFolder(RootPath, "Materials");
    }

    static Material Mat(string name, string hex, float metallic, float smoothness, string emissionHex = null, float emissionIntensity = 0f)
    {
        string path = MaterialsPath + "/" + name + ".mat";
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var m = new Material(shader) { name = name };
        ColorUtility.TryParseHtmlString(hex, out var baseColor);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", baseColor);
        m.color = baseColor;
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
        if (!string.IsNullOrEmpty(emissionHex) && m.HasProperty("_EmissionColor"))
        {
            ColorUtility.TryParseHtmlString(emissionHex, out var emissionColor);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emissionColor * emissionIntensity);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        AssetDatabase.CreateAsset(m, path);
        return m;
    }
}
#endif
