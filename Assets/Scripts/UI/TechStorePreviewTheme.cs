using UnityEngine;
using UnityEngine.UI;

// Presentation only. Existing menu callbacks, saves and shared services remain authoritative.
[DefaultExecutionOrder(-10000)]
public sealed class TechStorePreviewTheme : MonoBehaviour
{
    static TechStorePreviewTheme active;
    void Awake(){active=this;}
    public static void Apply(){if(active && active.theme)GUI.skin=active.theme;}
    GUISkin theme;
    Texture2D panel,button,hover;
    float nextScan;
    TMPro.TextMeshProUGUI hud;
    System.Collections.IEnumerator Start()
    {
        yield return null;
        var canvas=transform.Find("Preview branding");
        if(!canvas)yield break;
        var panelObject=new GameObject("Live store HUD",typeof(RectTransform),typeof(Image));
        panelObject.transform.SetParent(canvas,false);
        var pr=panelObject.GetComponent<RectTransform>();pr.anchorMin=pr.anchorMax=new Vector2(0,1);pr.pivot=new Vector2(0,1);pr.anchoredPosition=new Vector2(24,-22);pr.sizeDelta=new Vector2(600,225);
        panelObject.GetComponent<Image>().color=new Color(.025f,.045f,.085f,.92f);panelObject.GetComponent<Image>().raycastTarget=false;
        var textObject=new GameObject("Service values",typeof(RectTransform),typeof(TMPro.TextMeshProUGUI));textObject.transform.SetParent(panelObject.transform,false);
        var tr=textObject.GetComponent<RectTransform>();tr.anchorMin=Vector2.zero;tr.anchorMax=Vector2.one;tr.offsetMin=new Vector2(18,12);tr.offsetMax=new Vector2(-18,-12);
        hud=textObject.GetComponent<TMPro.TextMeshProUGUI>();hud.fontSize=23;hud.enableAutoSizing=true;hud.fontSizeMin=18;hud.fontSizeMax=23;hud.raycastTarget=false;
        var sales=FindFirstObjectByType<TechStoreSimulator.SalesUI>();if(sales)sales.enabled=false;
    }
    Texture2D Texture(Color color)
    { var t=new Texture2D(1,1); t.SetPixel(0,0,color); t.Apply(); return t; }
    void OnGUI()
    {
        if(!theme)
        {
            theme=Instantiate(GUI.skin);
            panel=Texture(new Color(.035f,.055f,.10f,.96f)); button=Texture(new Color(.10f,.16f,.25f)); hover=Texture(new Color(.13f,.29f,.38f));
            theme.box.normal.background=panel; theme.box.normal.textColor=new Color(.35f,.95f,.95f);
            theme.box.padding=new RectOffset(12,12,10,10);
            theme.label.normal.textColor=new Color(.87f,.92f,1); theme.label.fontSize=13;
            theme.button.normal.background=button; theme.button.hover.background=hover; theme.button.active.background=hover;
            theme.button.normal.textColor=Color.white; theme.button.hover.textColor=Color.cyan;
            theme.button.fontSize=14; theme.button.margin=new RectOffset(3,3,4,4);
        }
        GUI.skin=theme;
    }
    void Update()
    {
        var uiManager=TechStoreSimulator.GameManager.Instance;var business=uiManager?uiManager.GetComponent<TechStoreSimulator.BusinessCampaign>():null;
        if(hud && business)hud.transform.parent.gameObject.SetActive(!business.UIOpen && !TechStoreSimulator.MainMenuUI.IsOpen);
        if(Time.unscaledTime<nextScan)return; nextScan=Time.unscaledTime+.2f;
        var manager=TechStoreSimulator.GameManager.Instance;
        if(hud && manager && manager.Finance!=null)
        {
            var campaign=manager.GetComponent<TechStoreSimulator.BusinessCampaign>();
            if(campaign && campaign.Data.started)
            {
                int minutes=480+(int)(campaign.Data.clock/campaign.balance.secondsPerGameMinute);
                hud.text=$"<color=#29E8E0>{manager.Money:N0} VND</color>\nNgày {campaign.Data.day} • {minutes/60%24:00}:{minutes%60:00} • {(campaign.Data.open?"Đang mở":"Đang đóng")}\n{campaign.Objective}";
                return;
            }
            var text=new System.Text.StringBuilder("<color=#29E8E0>VẬN HÀNH CỬA HÀNG</color>\n");
            text.Append("Tiền mặt  ").Append(manager.Money.ToString("N0")).Append(" VND    |    Đã mua  ").Append(manager.ItemsPurchased);
            text.Append("\nDoanh thu  ").Append(manager.Finance.Revenue.ToString("N0")).Append(" VND    |    Lượt bán  ").Append(manager.Finance.CompletedSales);
            text.Append("\n");foreach(var product in manager.Products.Products)text.Append(product.displayName).Append(": ").Append(product.stock).Append("   ");
            text.Append("\n").Append(manager.Status);hud.text=text.ToString();
        }
        var canvas=GameObject.Find("PCAssemblyCanvas"); if(!canvas || canvas.GetComponent<PreviewCanvasStyled>())return;
        canvas.AddComponent<PreviewCanvasStyled>();
        var scaler=canvas.GetComponent<CanvasScaler>(); if(scaler){scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;}
        foreach(var image in canvas.GetComponentsInChildren<Image>(true)) image.color=new Color(.065f,.10f,.18f,.98f);
        foreach(var text in canvas.GetComponentsInChildren<Text>(true)) text.color=new Color(.82f,.95f,1);
        foreach(var b in canvas.GetComponentsInChildren<Button>(true)){var c=b.colors;c.normalColor=new Color(.15f,.3f,.42f);c.highlightedColor=new Color(.3f,.85f,.9f);b.colors=c;}
    }
    void OnDestroy(){if(theme)Destroy(theme);if(panel)Destroy(panel);if(button)Destroy(button);if(hover)Destroy(hover);}
}
public sealed class PreviewCanvasStyled : MonoBehaviour { }
