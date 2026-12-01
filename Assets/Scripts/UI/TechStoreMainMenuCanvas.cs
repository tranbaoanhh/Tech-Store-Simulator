using System;
using UnityEngine;
using TechStoreSimulator;

public sealed class TechStoreMainMenuCanvas : MonoBehaviour
{
    MainMenuUI menu;
    string page="",message="";
    int topic,rebind=-1;
    Vector2 scroll,categories;
    GUIStyle title,body,button,card;
    Texture2D background,normalButton,hoverButton;
    readonly string[] topics={"Getting Started","Ordering Products","Receiving Deliveries","Handling Boxes","Stocking Shelves","Store Operations","Checkout","Furniture Shop","Build Mode","Financial Management","Achievements","Saving and Loading"};
    readonly string[] guides={
        "Start a New Game with your savings. Walk to the BANK desk outside the store and press {E} to apply for funding. Starting or skipping the tutorial does not change your loan or rent.\n\n1. Start or skip the tutorial.\n2. Walk to BANK and confirm the loan and lease there.\n3. Use the store computer to order your first products.",
        "1. Approach the management computer and press {E}.\n2. Open the supplier page.\n3. Add quantities of unlocked products.\n4. Confirm the order; your wallet pays product costs and shipping.\n\nOnly products currently sold by the supplier are available. Keep enough money for operating costs.",
        "1. Check shipments in store management.\n2. Wait for the delivery timer in game time.\n3. Visit the loading area beside the store.\n4. Aim at the delivered box and press {E}.\n\nDelivery timers stop while the game is paused.",
        "1. Press {E} while aiming at a delivered box to pick it up.\n2. Press {F} to open it.\n3. Press {G} to place it on the ground.\n4. Bring empty boxes to the recycling station and press {E}.\n\nOpening Pause Menu preserves the box you are holding. An open box stays open; pressing {F} again never adds products.",
        "1. Open a product box with {F}.\n2. Carry it to the matching product shelf.\n3. Aim at the shelf and press {E} for each unit.\n4. Watch shelf capacity and remaining box quantity.\n\nEach press transfers one unit from the box to the matching shelf.",
        "1. Stock your shelves before opening.\n2. Press {E} at the store sign, or toggle opening in management.\n3. Serve customers at checkout.\n4. Close the store and wait for customers to leave.\n5. Select End Day in management to pay operating costs and save.",
        "1. Wait until a customer reaches the checkout.\n2. Press {E} at the counter.\n3. Scan the product.\n4. Receive the payment.\n5. Enter the exact change; card payments need 0.\n6. Complete the transaction.\n\nOnly a valid completed transaction removes stock and records revenue.",
        "1. Open Furniture Shop from store management or visit the shop.\n2. Select an affordable item and review its requirements.\n3. Confirm the purchase using game money.\n4. Collect the delivery.\n5. Press {F} to unpack the furniture; the placement preview starts automatically.\n6. Aim at the store floor, press {R} to rotate and Left Click to place. ESC cancels without losing ownership. Use {B} to retry.",
        "1. Press {B} to open owned furniture.\n2. Choose Install or Move on an eligible item.\n3. Aim at a clear floor location inside your store.\n4. Press {R} to rotate by 90 degrees.\n5. Left Mouse Button confirms a valid placement.\n6. Right Mouse Button cancels.\n\nThe preview indicates placement validity. Held deliveries must be put down before building.",
        "1. Open store management with {Tab}.\n2. Review cash, debt, revenue, product costs, expenses and net profit.\n3. Budget for deliveries, furniture and daily running costs.\n4. Close the store and finish serving customers before ending the day.\n\nThe startup loan is recorded as debt. Manual loan repayment is not implemented.",
        "Open Achievements in Pause Menu to track implemented milestones.\n\nFirst Order: place a valid supplier order.\nFirst Sale: complete a valid checkout transaction.\n\nThese milestones use the campaign's saved achievement records.",
        "1. Press ESC to open Pause Menu.\n2. Select Save Game to write the current campaign.\n3. Select Load Game to restore the saved progress.\n4. Continue Game is also available at the Main Menu.\n\nEnd Day saves automatically. Loading replaces the current progress. Settings and key bindings are saved separately."};
    System.Collections.IEnumerator Start(){yield return null;yield return null;menu=GetComponent<MainMenuUI>();if(!menu && GameManager.Instance)menu=GameManager.Instance.GetComponent<MainMenuUI>();if(menu)menu.UseCanvasMenu=true;ApplySettings();}
    public bool Back(){if(page=="")return false;page="";rebind=-1;scroll=Vector2.zero;return true;}
    void Open(string value){page=value;scroll=Vector2.zero;rebind=-1;}
    void ApplySettings(){AudioListener.volume=PlayerPrefs.GetFloat("BusinessVolume",1);QualitySettings.SetQualityLevel(Mathf.Clamp(PlayerPrefs.GetInt("Pause.Quality",QualitySettings.GetQualityLevel()),0,QualitySettings.names.Length-1),true);if(PlayerPrefs.HasKey("Pause.Width"))Screen.SetResolution(PlayerPrefs.GetInt("Pause.Width"),PlayerPrefs.GetInt("Pause.Height"),(FullScreenMode)PlayerPrefs.GetInt("Pause.Fullscreen",(int)Screen.fullScreenMode));if(PlayerPrefs.HasKey("Pause.Fullscreen"))Screen.fullScreenMode=(FullScreenMode)PlayerPrefs.GetInt("Pause.Fullscreen");}
    void Init()
    {
        if(background)return;background=new Texture2D(1,1);background.SetPixel(0,0,new Color(.025f,.045f,.085f,.98f));background.Apply();
        card=new GUIStyle(GUI.skin.box);card.normal.background=background;card.padding=new RectOffset(24,24,20,20);
        title=new GUIStyle(GUI.skin.label){fontSize=28,wordWrap=true};title.normal.textColor=Color.cyan;
        body=new GUIStyle(GUI.skin.label){fontSize=18,wordWrap=true,richText=true};body.normal.textColor=Color.white;
        button=new GUIStyle(GUI.skin.button){fontSize=18,wordWrap=true,margin=new RectOffset(4,4,4,4),padding=new RectOffset(12,12,10,10)};button.normal.textColor=Color.white;button.hover.textColor=Color.cyan;
        normalButton=new Texture2D(1,1);normalButton.SetPixel(0,0,new Color(.055f,.115f,.18f));normalButton.Apply();hoverButton=new Texture2D(1,1);hoverButton.SetPixel(0,0,new Color(.08f,.23f,.29f));hoverButton.Apply();button.normal.background=normalButton;button.hover.background=hoverButton;button.active.background=hoverButton;button.focused.background=hoverButton;button.border=new RectOffset();
    }
    bool Btn(string label)=>GUILayout.Button(label,button,GUILayout.MinHeight(40));
    string Bind(string s){foreach(var key in GameplayBindings.Defaults)s=s.Replace("{"+key+"}",GameplayBindings.Label(key));return s;}
    void OnGUI()
    {
        if(!menu || !MainMenuUI.IsOpen)return;var campaign=menu.GetComponent<BusinessCampaign>();if(campaign && campaign.UIOpen)return;Init();
        float scale=Mathf.Min(Screen.width/1100f,Screen.height/780f);GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));float w=Screen.width/scale,h=Screen.height/scale;
        GUI.Box(new Rect(0,0,w,h),GUIContent.none,card);
        GUILayout.BeginArea(new Rect((w-1060)/2,20,1060,h-40),card);
        GUILayout.Label(page==""?(menu.AtMainMenu?"TECH STORE SIMULATOR":"GAME PAUSED"):page,title);
        if(page!=""){if(Btn("Back to "+(menu.AtMainMenu?"Main Menu":"Pause Menu")+" [ESC]"))Back();}
        scroll=GUILayout.BeginScrollView(scroll);
        if(page=="")Home();else if(page=="How to Play")Help();else if(page=="Controls")Controls();else if(page=="Settings")Settings();else if(page=="Objectives")Objectives();else if(page=="Achievements")Achievements();
        GUILayout.EndScrollView();GUILayout.Label(message,body);GUILayout.EndArea();GUI.matrix=Matrix4x4.identity;
    }
    void Home()
    {
        if(menu.AtMainMenu){if(Btn("New Game"))menu.NewGame();GUI.enabled=menu.HasSave;if(Btn("Continue Game"))menu.ContinueGame();GUI.enabled=true;}
        if(menu.HasStarted && Btn("Resume Game"))menu.ResumeGame();
        if(Btn("How to Play"))Open("How to Play");if(Btn("Controls"))Open("Controls");
        if(menu.HasStarted && Btn("Objectives"))Open("Objectives");if(Btn("Achievements"))Open("Achievements");if(Btn("Settings"))Open("Settings");
        if(menu.HasStarted && Btn("Save Game")){menu.SaveGame();message=menu.Message;}
        GUI.enabled=menu.HasSave;if(Btn("Load Game")){menu.ContinueGame();message=menu.Message;}GUI.enabled=true;
        if(!menu.AtMainMenu && Btn("Main Menu"))menu.ReturnToMainMenu();if(Btn("Exit Game"))menu.QuitGame();
    }
    void Help()
    {
        GUILayout.BeginHorizontal();GUILayout.BeginVertical(GUILayout.Width(280));categories=GUILayout.BeginScrollView(categories,GUILayout.Height(490));
        for(int i=0;i<topics.Length;i++)if(Btn((topic==i?"> ":"")+topics[i]))topic=i;
        GUILayout.EndScrollView();GUILayout.EndVertical();GUILayout.BeginVertical();GUILayout.Label(topics[topic],title);var campaign=menu.GetComponent<BusinessCampaign>();if((topic==1 || topic==2 || topic==4) && campaign && campaign.balance.catalog.Length>0 && campaign.balance.catalog[0].icon){var sprite=campaign.balance.catalog[0].icon;var area=GUILayoutUtility.GetRect(72,72,GUILayout.Width(72));var uv=sprite.textureRect;GUI.DrawTextureWithTexCoords(area,sprite.texture,new Rect(uv.x/sprite.texture.width,uv.y/sprite.texture.height,uv.width/sprite.texture.width,uv.height/sprite.texture.height));}GUILayout.Label(Bind(guides[topic]),body);GUILayout.EndVertical();GUILayout.EndHorizontal();
    }
    void Controls()
    {
        GUILayout.Label("Movement",title);for(int i=0;i<7;i++)GUILayout.Label(GameplayBindings.Label(GameplayBindings.Defaults[i])+" : "+GameplayBindings.Names[i],body);GUILayout.Label("Mouse : Look Around",body);
        GUILayout.Label("Interaction",title);for(int i=7;i<10;i++)GUILayout.Label(GameplayBindings.Label(GameplayBindings.Defaults[i])+" : "+GameplayBindings.Names[i],body);
        GUILayout.Label("E : Stock one product on the matching shelf",body);
        GUILayout.Label("Build Mode",title);for(int i=10;i<12;i++)GUILayout.Label(GameplayBindings.Label(GameplayBindings.Defaults[i])+" : "+GameplayBindings.Names[i],body);GUILayout.Label("Left Mouse Button : Confirm Placement\nRight Mouse Button : Cancel Placement\n"+GameplayBindings.Label(KeyCode.G)+" : Move Aimed Furniture",body);
        GUILayout.Label("Navigation",title);for(int i=12;i<14;i++)GUILayout.Label(GameplayBindings.Label(GameplayBindings.Defaults[i])+" : "+GameplayBindings.Names[i],body);GUILayout.Label("ESC : Pause / Back / Close Active Interface",body);
    }
    void Objectives(){var c=menu.GetComponent<BusinessCampaign>();if(!c)return;GUILayout.Label("Current Objective",title);GUILayout.Label(Bind(!c.Data.bankFundingAccepted && c.Data.debt==0?c.Objective:c.Data.tutorial==0?"Use {E} at the computer and place your first order.":c.Data.tutorial==1?"Collect a delivery with {E} and open it with {F}.":c.Data.tutorial==2?"Carry an open box to its shelf and stock it with {E}.":c.Data.tutorial==3?"Use {E} at the store sign to open for business.":"Serve customers at checkout, close the store and finish the day."),body);GUILayout.Label($"Store Level: {c.Data.level} / 5\nCustomers served: {c.Data.served}\nOrders placed: {c.Data.orders}",body);}
    void Achievements(){var c=menu.GetComponent<BusinessCampaign>();if(!c)return;GUILayout.Label("First Order: "+(c.Data.achievements.Contains("first_order")?"UNLOCKED":"Place your first supplier order"),body);GUILayout.Label("First Sale: "+(c.Data.achievements.Contains("first_sale")?"UNLOCKED":"Complete your first checkout transaction"),body);}
    float Slider(string label,float value,float min,float max){GUILayout.Label(label+": "+value.ToString("0.00"),body);return GUILayout.HorizontalSlider(value,min,max,GUILayout.Height(25));}
    void Settings()
    {
        var player=FindFirstObjectByType<PlayerController>();if(player){float sensitivity=Slider("Mouse Sensitivity",player.MouseSensitivity,.1f,10);player.SetMouseSensitivity(sensitivity);PlayerPrefs.SetFloat("BusinessMouse",sensitivity);}
        AudioListener.volume=Slider("Master Volume",AudioListener.volume,0,1);PlayerPrefs.SetFloat("BusinessVolume",AudioListener.volume);
        float music=Slider("Music Volume",PlayerPrefs.GetFloat("Pause.Music",1),0,1);PlayerPrefs.SetFloat("Pause.Music",music);
        float effects=Slider("Sound Effects Volume",PlayerPrefs.GetFloat("Pause.Effects",1),0,1);PlayerPrefs.SetFloat("Pause.Effects",effects);
        GUILayout.Label("Graphics Quality",title);GUILayout.BeginHorizontal();for(int i=0;i<QualitySettings.names.Length;i++){int q=i;if(Btn(QualitySettings.names[i])){QualitySettings.SetQualityLevel(q,true);PlayerPrefs.SetInt("Pause.Quality",q);}}GUILayout.EndHorizontal();
        GUILayout.Label("Resolution",title);GUILayout.BeginHorizontal();foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1600,900),new Vector2Int(1920,1080),new Vector2Int(2560,1440)})if(Btn(size.x+" x "+size.y)){PlayerPrefs.SetInt("Pause.Width",size.x);PlayerPrefs.SetInt("Pause.Height",size.y);Screen.SetResolution(size.x,size.y,Screen.fullScreenMode);}GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();foreach(FullScreenMode mode in new[]{FullScreenMode.Windowed,FullScreenMode.FullScreenWindow,FullScreenMode.ExclusiveFullScreen})if(Btn(mode.ToString())){Screen.fullScreenMode=mode;PlayerPrefs.SetInt("Pause.Fullscreen",(int)mode);}GUILayout.EndHorizontal();
        GUILayout.Label("Key Bindings",title);
        if(rebind>=0 && Event.current.type==EventType.KeyDown){if(GameplayBindings.Rebind(GameplayBindings.Defaults[rebind],Event.current.keyCode)){message="Binding saved.";rebind=-1;}else message="Key already assigned or reserved. Choose another key.";Event.current.Use();}
        for(int i=0;i<GameplayBindings.Defaults.Length;i++)if(Btn(GameplayBindings.Names[i]+" : "+(rebind==i?"Press a key...":GameplayBindings.Label(GameplayBindings.Defaults[i]))))rebind=i;
        if(Btn("Reset to Default")){GameplayBindings.Reset();PlayerPrefs.SetFloat("BusinessMouse",2);if(player)player.SetMouseSensitivity(2);AudioListener.volume=1;PlayerPrefs.SetFloat("BusinessVolume",1);message="Default controls restored.";}
        if(GUI.changed)PlayerPrefs.Save();
    }
    readonly System.Collections.Generic.Dictionary<AudioSource,float> sourceVolumes=new System.Collections.Generic.Dictionary<AudioSource,float>();
    float nextAudio;
    void Update(){if(Time.unscaledTime<nextAudio)return;nextAudio=Time.unscaledTime+.25f;foreach(var source in FindObjectsByType<AudioSource>(FindObjectsInactive.Include,FindObjectsSortMode.None)){if(!sourceVolumes.TryGetValue(source,out float baseline)){baseline=source.volume;sourceVolumes[source]=baseline;}bool music=source.GetComponent<MusicChannel>()!=null;source.volume=baseline*PlayerPrefs.GetFloat(music?"Pause.Music":"Pause.Effects",1);}}
    void OnDestroy(){if(menu)menu.UseCanvasMenu=false;if(background)Destroy(background);if(normalButton)Destroy(normalButton);if(hoverButton)Destroy(hoverButton);}
}
