#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using TechStoreSimulator;
using UnityEngine;

public sealed class PauseMenuRuntimeTests : MonoBehaviour
{
    public static bool Finished;
    public static string Failure;
    static void Check(bool ok,string name){if(!ok)throw new Exception(name);Debug.Log("PAUSE_TEST_PASS: "+name);}
    IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(.5f);
        var manager=GameManager.Instance;var menu=manager.GetComponent<MainMenuUI>();var campaign=manager.GetComponent<BusinessCampaign>();
        menu.BeginAcceptedCampaign();yield return null;
        Check(!MainMenuUI.IsOpen && Time.timeScale>0,"Start campaign");
        var box=new Shipment{id="pause-test-box",orderId="pause-order",productId="mouse",quantity=2,arrived=true,position=campaign.loadingPoint+Vector3.up*.28f};campaign.Data.shipments.Add(box);
        var player=FindFirstObjectByType<PlayerController>();var capsule=player.GetComponent<CharacterController>();capsule.enabled=false;player.transform.position=box.position+Vector3.up;capsule.enabled=true;yield return null;
        Check(campaign.PickBox(box.id),"Pick actual delivery box");
        manager.Products.AddStock("mouse",5);manager.Products.AddStock("keyboard",5);manager.Products.AddStock("ssd",5);
        Check(campaign.OpenHeld() && box.opened,"Open held box");Check(campaign.StockHeld("mouse"),"Stock actual shelf");Check(campaign.UnstockHeld("mouse") && box.quantity==2,"Remove product into held box without duplication");Check(campaign.OpenHeld() && !box.opened,"Close held box");
        var npcObject=GameObject.CreatePrimitive(PrimitiveType.Capsule);npcObject.transform.position=campaign.exitPoint+Vector3.up;var testCustomer=npcObject.AddComponent<CustomerAI>();typeof(CustomerAI).GetField("minBudget",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(testCustomer,1000000);typeof(CustomerAI).GetField("maxBudget",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(testCustomer,1000001);yield return null;
        var npc=FindFirstObjectByType<CustomerAI>();Check(npc!=null,"Live NPC spawned");Vector3 npcPosition=npc.transform.position;
        var pending=new Shipment{id="pending-test",orderId="pending-order",productId="mouse",quantity=1,due=campaign.Data.clock+.2f,position=campaign.loadingPoint};campaign.Data.shipments.Add(pending);
        string held=campaign.HeldBoxId;float clock=campaign.Data.clock;Vector3 pos=player.transform.position;Quaternion rot=player.transform.rotation;
        Time.timeScale=.75f;menu.HandleEscape();
        Check(MainMenuUI.IsOpen && Time.timeScale==0 && Cursor.visible && Cursor.lockState==CursorLockMode.None,"ESC pause state and cursor");
        yield return new WaitForSecondsRealtime(.4f);
        Check(campaign.Data.clock==clock && !pending.arrived,"Business clock and deliveries frozen");
        Check(npc.transform.position==npcPosition,"Live NPC frozen during pause");
        Check(player.transform.position==pos && player.transform.rotation==rot,"Player position and look frozen");
        Check(campaign.HeldBoxId==held,"Held box preserved during pause");
        var ui=FindFirstObjectByType<TechStoreMainMenuCanvas>();var open=typeof(TechStoreMainMenuCanvas).GetMethod("Open",BindingFlags.Instance|BindingFlags.NonPublic);
        foreach(string page in new[]{"How to Play","Controls","Settings","Objectives","Achievements"}){open.Invoke(ui,new object[]{page});Check(ui.Back(),page+" returns to Pause Menu");Check(MainMenuUI.IsOpen && Time.timeScale==0,page+" keeps game paused");}
        Check(!ui.Back(),"Pause Menu back resumes via menu");
        var guides=(string[])typeof(TechStoreMainMenuCanvas).GetField("guides",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(ui);Check(guides.Length==12,"All implemented guide categories present");
        menu.HandleEscape();Check(Time.timeScale==.75f && !MainMenuUI.IsOpen,"Resume restores original time scale");Check(campaign.HeldBoxId==held,"Resume preserves held delivery");
        yield return new WaitForSecondsRealtime(.4f);Check(campaign.Data.clock>clock && pending.arrived,"Delivery and business resume");
        var map=FindFirstObjectByType<TechStoreMiniMap>();map.SetExpanded(true);Check(map.Expanded,"Full Map opens");menu.HandleEscape();Check(!map.Expanded && !MainMenuUI.IsOpen,"ESC closes Full Map before Pause Menu");
        campaign.UI.Show("overview");menu.HandleEscape();Check(!campaign.UIOpen && !MainMenuUI.IsOpen,"ESC closes interaction before Pause Menu");
        string file=Path.Combine(Application.temporaryCachePath,"pause-menu-roundtrip.json");var save=new SaveGameService(file);Check(save.Save(manager.Capture(),out var error),"Save campaign: "+error);Check(save.Load(out var data,out error),"Load campaign: "+error);int balance=manager.Money;manager.Restore(data);Check(manager.Money==balance && campaign.Data.shipments.Count==2,"Restore wallet and delivery records");File.Delete(file);
        PlayerPrefs.SetFloat("Pause.TestSetting",.42f);PlayerPrefs.Save();Check(Mathf.Approximately(PlayerPrefs.GetFloat("Pause.TestSetting"),.42f),"Settings persistence");PlayerPrefs.DeleteKey("Pause.TestSetting");
        float oldVolume=PlayerPrefs.GetFloat("BusinessVolume",1);bool hadVolume=PlayerPrefs.HasKey("BusinessVolume");PlayerPrefs.SetFloat("BusinessVolume",.37f);PlayerPrefs.Save();AudioListener.volume=1;typeof(TechStoreMainMenuCanvas).GetMethod("ApplySettings",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(ui,null);Check(Mathf.Approximately(AudioListener.volume,.37f),"Saved master volume reapplies to actual AudioListener");if(hadVolume)PlayerPrefs.SetFloat("BusinessVolume",oldVolume);else PlayerPrefs.DeleteKey("BusinessVolume");AudioListener.volume=oldVolume;PlayerPrefs.Save();
        if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null){menu.PauseGame();yield return null;ScreenCapture.CaptureScreenshot(Path.Combine(Application.dataPath,"../Logs/PauseMenu.png"));yield return new WaitForSecondsRealtime(.4f);menu.ResumeGame();map.SetExpanded(true);yield return null;ScreenCapture.CaptureScreenshot(Path.Combine(Application.dataPath,"../Logs/FullMap.png"));
        yield return null;var texture=(RenderTexture)typeof(TechStoreMiniMap).GetField("mapTexture",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(map);var previous=RenderTexture.active;RenderTexture.active=texture;var snapshot=new Texture2D(texture.width,texture.height,TextureFormat.RGB24,false);snapshot.ReadPixels(new Rect(0,0,texture.width,texture.height),0,0);snapshot.Apply();File.WriteAllBytes(Path.Combine(Application.dataPath,"../Logs/MapWorldTexture.png"),snapshot.EncodeToPNG());RenderTexture.active=previous;Destroy(snapshot);yield return new WaitForSecondsRealtime(.4f);map.SetExpanded(false);}
        Debug.Log("PAUSE_MENU_RUNTIME_TESTS_COMPLETE");Finished=true;
    }
}

#endif
