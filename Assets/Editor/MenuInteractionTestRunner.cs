using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TechStoreSimulator;
[InitializeOnLoad]
public static class MenuInteractionTestRunner
{
    static double deadline;
    static bool failed;
    static MenuInteractionTestRunner(){if(SessionState.GetBool("MenuInput.Active",false))Hook();}
    static void Hook()
    {
        deadline=EditorApplication.timeSinceStartup+120;
        Application.logMessageReceived+=(message,trace,type)=>{if(type==LogType.Exception || type==LogType.Error){failed=true;Debug.Log("MENU_INPUT_FAILURE: "+message);}};
        EditorApplication.playModeStateChanged+=state=>{if(state==PlayModeStateChange.EnteredPlayMode){EditorWindow.GetWindow(System.Type.GetType("UnityEditor.GameView,UnityEditor")).Focus();Object.FindFirstObjectByType<GameManager>().gameObject.AddComponent<MenuInteractionRuntimeTests>();}};
        EditorApplication.update+=()=>{if(failed || MenuInteractionRuntimeTests.Finished || EditorApplication.timeSinceStartup>deadline){SessionState.SetBool("MenuInput.Active",false);EditorApplication.Exit(MenuInteractionRuntimeTests.Finished&&!failed?0:1);}};
    }
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/TechStore.unity");
        SessionState.SetBool("MenuInput.Active",true);Hook();EditorApplication.isPlaying=true;
    }
}
