using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TechStoreSimulator;
using UnityEngine;

// Opt-in development capture only. Normal launches never run this routine or touch files.
public sealed class TechStoreRuntimeEvidence : MonoBehaviour
{
    readonly List<float> frames=new List<float>();
    readonly List<string> errors=new List<string>();
    bool sampling;
    IEnumerator Start()
    {
        var args=Environment.GetCommandLineArgs();int option=Array.IndexOf(args,"-techstore-evidence");
        if(option<0)yield break;
        string output=option+1<args.Length?args[option+1]:Application.temporaryCachePath;
        Directory.CreateDirectory(output);Application.runInBackground=true;
        Application.logMessageReceived+=Log;
        yield return new WaitForSecondsRealtime(2);
        yield return Capture(output,"Runtime-Menu");
        var menu=GameManager.Instance.GetComponent<MainMenuUI>();menu.NewGame();
        yield return new WaitForSecondsRealtime(3);
        yield return Capture(output,"Runtime-Gameplay");
        var miniMap=FindFirstObjectByType<TechStoreMiniMap>();
        if(miniMap){miniMap.ToggleMap();yield return null;yield return Capture(output,"Runtime-DistrictMap");miniMap.ToggleMap();}
        sampling=true;yield return new WaitForSecondsRealtime(15);sampling=false;
        yield return Capture(output,"Runtime-Gameplay-Later");
        if(miniMap)
        {
            var player=FindFirstObjectByType<PlayerController>();var body=player.GetComponent<CharacterController>();float elapsed=0;
            while(player.transform.position.z>-25 && elapsed<10){body.Move(new Vector3(0,-4,-3)*Time.fixedDeltaTime);elapsed+=Time.fixedDeltaTime;yield return new WaitForFixedUpdate();}
            yield return Capture(output,"Runtime-Outside");
            if(player.transform.position.z>-20)errors.Add("Evidence player failed to exit store");
            player.transform.rotation=Quaternion.Euler(0,180,0);yield return null;yield return Capture(output,"Runtime-Street");
        }
        menu.OpenInventory();yield return new WaitForSecondsRealtime(.3f);yield return Capture(output,"Runtime-Inventory");menu.OpenInventory();
        menu.OpenAssembly();yield return new WaitForSecondsRealtime(1.5f);yield return Capture(output,"Runtime-Assembly");
        var manager=GameManager.Instance;
        frames.Sort();float average=frames.Count>0?frames.Average():0;
        string report=$"Project build: TechStoreSimulator\nScene: {UnityEngine.SceneManagement.SceneManager.GetActiveScene().path}\nUnity: {Application.unityVersion}\nGraphics: {SystemInfo.graphicsDeviceType}\nGPU: {SystemInfo.graphicsDeviceName}\nResolution: {Screen.width}x{Screen.height}\nMainMenu Canvas: {menu.UseCanvasMenu}\nMap area: {GameObject.Find("Floor").GetComponent<Collider>().bounds.size.x*GameObject.Find("Floor").GetComponent<Collider>().bounds.size.z} m2\nCapture: explicit runtime camera render including Canvas; hidden window screen captures are invalid\nFPS: NOT VALIDATED (hidden window can skip normal rendering)\nCompleted sales (random NPC budgets): {manager.Finance.CompletedSales}\nProducts registered: {manager.Products.Products.Count()}\nRuntime error/exception count: {errors.Count}\n";
        File.WriteAllText(Path.Combine(output,"runtime-result.txt"),report+string.Join("\n",errors));Application.Quit(errors.Count==0?0:1);
    }
    public IEnumerator Capture(string folder,string name)
    {
        yield return new WaitForEndOfFrame();
        var camera=Camera.main;
        var canvases=FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c=>c.isRootCanvas && c.renderMode==RenderMode.ScreenSpaceOverlay).ToArray();
        var oldCameras=canvases.Select(c=>c.worldCamera).ToArray();
        var oldDistances=canvases.Select(c=>c.planeDistance).ToArray();
        var target=new RenderTexture(Screen.width,Screen.height,24);var previous=RenderTexture.active;var oldTarget=camera.targetTexture;
        camera.targetTexture=target;
        for(int i=0;i<canvases.Length;i++){canvases[i].renderMode=RenderMode.ScreenSpaceCamera;canvases[i].worldCamera=camera;canvases[i].planeDistance=.5f+i*.01f;}
        Canvas.ForceUpdateCanvases();camera.Render();camera.Render();RenderTexture.active=target;
        var texture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);texture.Apply();
        File.WriteAllBytes(Path.Combine(folder,name+".png"),texture.EncodeToPNG());
        var pixels=texture.GetPixels32();bool visible=false;for(int i=0;i<pixels.Length;i+=64)if(pixels[i].r+pixels[i].g+pixels[i].b>30){visible=true;break;}
        if(!visible)errors.Add("Evidence image is blank: "+name);
        for(int i=0;i<canvases.Length;i++){canvases[i].renderMode=RenderMode.ScreenSpaceOverlay;canvases[i].worldCamera=oldCameras[i];canvases[i].planeDistance=oldDistances[i];}
        camera.targetTexture=oldTarget;RenderTexture.active=previous;target.Release();Destroy(target);Destroy(texture);
    }
    void Update(){if(sampling)frames.Add(Time.unscaledDeltaTime);}
    void Log(string message,string stack,LogType type){if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert)errors.Add(message+"\n"+stack);}
    void OnDestroy(){Application.logMessageReceived-=Log;}
}
