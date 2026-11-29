#if UNITY_EDITOR
using System.IO;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using TechStoreSimulator;

/// <summary>Edits only the existing store; never creates/replaces the scene.</summary>
public static class TechStoreLayoutRepair
{
    public static void Apply()
    {
        const string scenePath = "Assets/Scenes/TechStore.unity";
        const string bakePath = "Assets/Scenes/TechStoreNavigation.asset";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        ConfigureShelf("Shelf Left", new [] { "Keyboard" }, new [] { new Vector3(-4.2f, 1.4f, 1.5f) });
        ConfigureShelf("Shelf Right", new [] { "Mouse", "SSD" }, new [] { new Vector3(4.2f, 1.4f, 1.2f), new Vector3(4.2f, 1.4f, 0.25f) });
        foreach (string name in new [] { "Shelf Left", "Shelf Right", "Counter", "Assembly Table", "Left Wall", "Right Wall", "Back Wall" })
        {
            var furniture = GameObject.Find(name);
            if (furniture == null || furniture.GetComponent<Collider>() == null) throw new System.InvalidOperationException("Missing furniture collider: " + name);
            var modifier = furniture.GetComponent<NavMeshModifier>() ?? furniture.AddComponent<NavMeshModifier>();
            modifier.overrideArea = true;
            modifier.area = 1; // Built-in Not Walkable: do not bake routes on top of furniture.
        }
        var player = Object.FindFirstObjectByType<PlayerController>();
        if (player != null) IgnoreFromBake(player.gameObject);
        foreach (var product in Object.FindObjectsByType<ProductInteraction>(FindObjectsInactive.Include, FindObjectsSortMode.None)) IgnoreFromBake(product.gameObject);

        var manager = GameObject.Find("GameManager");
        if (manager == null) throw new System.InvalidOperationException("Existing GameManager is required.");
        var surface = manager.GetComponent<NavMeshSurface>() ?? manager.AddComponent<NavMeshSurface>();
        surface.agentTypeID = 0;
        surface.collectObjects = CollectObjects.All;
        surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        surface.ignoreNavMeshAgent = true;
        surface.ignoreNavMeshObstacle = true;
        surface.overrideVoxelSize = true;
        surface.voxelSize = 0.08f;
        surface.minRegionArea = 0.5f;
        if (manager.GetComponent<StoreNavigation>() == null) manager.AddComponent<StoreNavigation>();
        Physics.SyncTransforms();
        surface.BuildNavMesh();
        if (surface.navMeshData == null) throw new System.InvalidOperationException("NavMesh bake failed.");
        // An accidental repeat must not silently overwrite an earlier bake.
        if (File.Exists(bakePath)) throw new System.InvalidOperationException("Bake already exists. Use the surface Inspector to rebake after backing it up.");
        AssetDatabase.CreateAsset(surface.navMeshData, bakePath);
        EditorUtility.SetDirty(surface);
        if (!EditorSceneManager.SaveScene(scene, scenePath)) throw new System.IO.IOException("Could not save existing scene.");
        AssetDatabase.SaveAssets();
        Debug.Log("Existing TechStore repaired: shelf slots aligned and collider NavMesh baked.");
    }

    static void IgnoreFromBake(GameObject obj)
    {
        var modifier = obj.GetComponent<NavMeshModifier>() ?? obj.AddComponent<NavMeshModifier>();
        modifier.ignoreFromBuild = true;
    }

    static void ConfigureShelf(string name, string[] products, Vector3[] positions)
    {
        var shelf = GameObject.Find(name);
        if (shelf == null) throw new System.InvalidOperationException("Missing shelf: " + name);
        var controller = shelf.GetComponent<ShelfController>() ?? shelf.AddComponent<ShelfController>();
        var serialized = new SerializedObject(controller);
        serialized.FindProperty("shelfTop").objectReferenceValue = shelf.GetComponent<Collider>();
        var slots = serialized.FindProperty("displaySlots");
        slots.arraySize = products.Length;
        for (int i = 0; i < products.Length; i++)
        {
            var product = GameObject.Find(products[i]);
            if (product == null) throw new System.InvalidOperationException("Missing existing product: " + products[i]);
            var anchor = shelf.transform.Find(products[i] + " Display Slot");
            if (anchor == null) { anchor = new GameObject(products[i] + " Display Slot").transform; anchor.SetParent(shelf.transform, false); }
            anchor.position = positions[i];
            var slot = slots.GetArrayElementAtIndex(i);
            slot.FindPropertyRelative("anchor").objectReferenceValue = anchor;
            slot.FindPropertyRelative("product").objectReferenceValue = product.GetComponent<ProductInteraction>();
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
        controller.AlignDisplays();
        EditorUtility.SetDirty(controller);
    }
}
#endif
