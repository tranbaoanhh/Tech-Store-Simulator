using System;
using System.IO;
using System.Linq;
using TechStoreSimulator;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class StockingSceneRepair
{
    // Repairs existing components only. Never runs a scene generator or NavMesh bake.
    public static void Run()
    {
        const string path = "Assets/Scenes/TechStore.unity";
        Directory.CreateDirectory("Backups/StockingSceneRepair");
        File.Copy(path,"Backups/StockingSceneRepair/TechStore-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".unity");
        var scene = EditorSceneManager.OpenScene(path);
        var displays = UnityEngine.Object.FindObjectsByType<ProductInteraction>(FindObjectsInactive.Include,FindObjectsSortMode.None);
        int repaired = 0;
        foreach (var collider in UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsSortMode.None))
        {
            // These are the existing enclosing interaction colliders in the startup store.
            if (collider.name != "Starter left shelf" && collider.name != "Starter right shelf") continue;
            var nearby = displays.Where(d => d.name.StartsWith("Starter ") &&
                Mathf.Abs(d.transform.position.x-collider.transform.position.x)<.7f &&
                Mathf.Abs(d.transform.position.z-collider.transform.position.z)<1.2f).ToArray();
            if (nearby.Length == 0) throw new Exception("No displays for "+collider.name);
            var shelf = collider.GetComponent<ShelfController>() ?? collider.gameObject.AddComponent<ShelfController>();
            shelf.BindDisplays(nearby); EditorUtility.SetDirty(shelf); repaired++;
        }
        if (repaired != 2) throw new Exception("Expected both existing startup shelf frames.");
        foreach (var display in displays)
        {
            // Their original placement already fits the shelf; keep the models and IDs.
            EditorUtility.SetDirty(display);
        }
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Docs/StockingFix");
        File.WriteAllText("Docs/StockingFix/scene-repair.txt","Bound two existing shelf colliders to existing product displays. No map or NavMesh rebuild.\n");
    }
}
