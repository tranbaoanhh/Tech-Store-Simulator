using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using TechStoreSimulator;

// Canvas presentation calls the existing MainMenuUI; save data and lifecycle stay in that component.
public sealed class TechStoreMainMenuCanvas : MonoBehaviour
{
    MainMenuUI menu;
    GameObject content;
    TMP_Text status;
    Button continueButton,resumeButton,saveButton,assemblyButton,inventoryButton;
    IEnumerator Start()
    {
        yield return null;yield return null;
        menu=GameManager.Instance.GetComponent<MainMenuUI>();menu.UseCanvasMenu=true;
        if(!FindFirstObjectByType<EventSystem>())new GameObject("Store UI EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));
        var canvasObject=new GameObject("MainMenuCanvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform,false);var canvas=canvasObject.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=50;
        var scaler=canvasObject.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
        content=Panel("Menu backdrop",canvasObject.transform,new Color(.015f,.025f,.055f,.72f));Stretch(content.GetComponent<RectTransform>());
        var panel=Panel("Menu card",content.transform,new Color(.035f,.055f,.095f,.98f));var r=panel.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.sizeDelta=new Vector2(1050,900);r.anchoredPosition=Vector2.zero;
        Text(panel.transform,"TECH STORE",new Vector2(42,-32),new Vector2(630,85),60,Color.white);
        Text(panel.transform,"S I M U L A T O R",new Vector2(46,-113),new Vector2(600,42),25,new Color(.2f,.94f,.9f));
        Text(panel.transform,"FROM GRADUATE TO TECH ENTREPRENEUR",new Vector2(46,-164),new Vector2(620,42),19,new Color(.65f,.74f,.86f));
        Button(panel.transform,"TRÒ CHƠI MỚI",224,()=>menu.NewGame());
        continueButton=Button(panel.transform,"TIẾP TỤC",292,()=>menu.ContinueGame());
        resumeButton=Button(panel.transform,"TRỞ LẠI TRÒ CHƠI",360,()=>menu.ResumeGame());
        saveButton=Button(panel.transform,"LƯU TRÒ CHƠI",428,()=>menu.SaveGame());
        Button(panel.transform,"TẢI TRÒ CHƠI",496,()=>menu.ContinueGame());
        inventoryButton=Button(panel.transform,"QUẢN LÝ CỬA HÀNG",564,()=>menu.OpenInventory());
        assemblyButton=Button(panel.transform,"LẮP RÁP PC",632,()=>menu.OpenAssembly());
        Button(panel.transform,"THOÁT TRÒ CHƠI",700,()=>menu.QuitGame());
        var campaign=GameManager.Instance.GetComponent<BusinessCampaign>();
        if(campaign){UtilityButton(panel.transform,"CÀI ĐẶT",224,()=>campaign.UI.Show("settings"));UtilityButton(panel.transform,"THÀNH TỰU",292,()=>campaign.UI.Show("achievements"));UtilityButton(panel.transform,"GIỚI THIỆU",360,()=>campaign.UI.Show("about"));}
        status=Text(panel.transform,"",new Vector2(46,-780),new Vector2(620,52),18,new Color(.65f,.85f,.9f));
        Text(panel.transform,"WASD DI CHUYỂN / E TƯƠNG TÁC / TAB QUẢN LÝ / ESC MENU",new Vector2(46,-850),new Vector2(950,30),16,new Color(.48f,.59f,.73f));
    }
    static void UtilityButton(Transform parent,string title,float y,UnityEngine.Events.UnityAction action)
    {
        var button=Button(parent,title,y,action);var rect=button.GetComponent<RectTransform>();rect.anchoredPosition=new Vector2(730,-y);rect.sizeDelta=new Vector2(270,56);var text=button.GetComponentInChildren<TMP_Text>();text.rectTransform.sizeDelta=new Vector2(240,38);text.fontSize=22;
    }
    void Update()
    {
        if(!menu || !content)return;content.SetActive(MainMenuUI.IsOpen);
        continueButton.interactable=menu.HasSave;resumeButton.interactable=saveButton.interactable=assemblyButton.interactable=inventoryButton.interactable=menu.HasStarted;
        status.text=menu.Message;
    }
    void OnDestroy(){if(menu)menu.UseCanvasMenu=false;}
    static GameObject Panel(string name,Transform parent,Color color){var g=new GameObject(name,typeof(RectTransform),typeof(Image));g.transform.SetParent(parent,false);g.GetComponent<Image>().color=color;return g;}
    static void Stretch(RectTransform r){r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;}
    static TMP_Text Text(Transform parent,string text,Vector2 p,Vector2 size,float font,Color color)
    {
        var g=new GameObject("Text "+text,typeof(RectTransform),typeof(TextMeshProUGUI));g.transform.SetParent(parent,false);var r=g.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=p;r.sizeDelta=size;var t=g.GetComponent<TextMeshProUGUI>();t.text=text;t.fontSize=font;t.color=color;t.raycastTarget=false;return t;
    }
    static Button Button(Transform parent,string title,float y,UnityEngine.Events.UnityAction action)
    {
        var g=Panel(title,parent,new Color(.085f,.16f,.23f));var r=g.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(46,-y);r.sizeDelta=new Vector2(618,56);
        var b=g.AddComponent<Button>();b.targetGraphic=g.GetComponent<Image>();var colors=b.colors;colors.highlightedColor=new Color(.25f,.9f,.95f);colors.pressedColor=new Color(.5f,.6f,1);b.colors=colors;b.onClick.AddListener(action);
        Text(g.transform,title,new Vector2(18,-11),new Vector2(580,38),24,Color.white);return b;
    }
}
