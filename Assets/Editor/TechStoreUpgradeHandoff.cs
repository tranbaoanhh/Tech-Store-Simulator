using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// One-shot handoff requested explicitly by a file outside Assets. Never exits on normal imports.
[InitializeOnLoad]
public static class TechStoreUpgradeHandoff
{
    static TechStoreUpgradeHandoff(){EditorApplication.delayCall+=Check;}
    static void Check()
    {
        const string request="Temp/MainUpgrade-RestartDX11.request";
        if(Application.isBatchMode || !File.Exists(request))return;
        File.Delete(request);
        if(EditorApplication.isPlaying){EditorApplication.isPlaying=false;EditorApplication.delayCall+=Close;return;}
        Close();
    }
    static void Close()
    {
        string folder="Backups/OpenScenes-"+System.DateTime.Now.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        for(int i=0;i<SceneManager.sceneCount;i++)
        {
            var scene=SceneManager.GetSceneAt(i);
            if(scene.isLoaded && scene.isDirty && !EditorSceneManager.SaveScene(scene,folder+"/"+i+"-"+scene.name+".unity",true))
                throw new IOException("Could not back up dirty scene; restart cancelled.");
        }
        File.WriteAllText("Logs/main-upgrade-editor-handoff.txt","Project: "+Application.dataPath+"\nEditor: "+Application.unityVersion+"\nGraphics before restart: "+SystemInfo.graphicsDeviceType+"\nUnsaved scenes copied to "+folder);
        EditorApplication.Exit(0);
    }
}
