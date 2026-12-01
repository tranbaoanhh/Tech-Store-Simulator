using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TechStoreSimulator
{
    public sealed partial class BusinessCampaignUI : MonoBehaviour
    {
        public BusinessCampaign campaign;
        Canvas canvas;RectTransform panel;TMP_Text detail,notice;TMP_InputField change;
        string page="";readonly Dictionary<string,int> cart=new Dictionary<string,int>();
        float refresh;
        public void Show(string name)
        {
            StoreUIInput.EnsureEventSystem();
            if(!canvas)
            {
                var go=new GameObject("BusinessCampaignCanvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));go.transform.SetParent(transform,false);canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=70;
                var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            }
            page=name;campaign.SetUI(true);Render();
        }
        public void Close(){page="";if(panel){panel.gameObject.SetActive(false);Destroy(panel.gameObject);}panel=null;campaign.SetUI(false);}
        void Render()
        {
            if(panel){panel.gameObject.SetActive(false);Destroy(panel.gameObject);}
            var go=new GameObject("Business modal",typeof(RectTransform),typeof(Image));go.transform.SetParent(canvas.transform,false);panel=go.GetComponent<RectTransform>();panel.anchorMin=panel.anchorMax=new Vector2(.5f,.5f);panel.sizeDelta=new Vector2(1260,940);go.GetComponent<Image>().color=new Color(.025f,.05f,.08f,.98f);
            Text("TECH STORE / "+Title(),28,24,1200,58,34);Button("Close",1070,24,160,48,Close);
            notice=Text(campaign.Notice,28,858,1200,65,21);detail=null;change=null;
            if(page=="furniture"||page=="owned"||page=="maintenance"){FurniturePage();return;}
            if(page=="intro")Intro();else if(page=="bank")Bank();else if(page=="supplier")Supplier();else if(page=="checkout")Checkout();else if(page=="settings")Settings();else if(page=="achievements")Achievements();else if(page=="about")Text("From Graduate to Tech Entrepreneur\n\nBuild and operate your technology store. Use ESC for How to Play, Controls and Settings.",36,120,1170,580,27);else Overview();
        }
        string Title()=>page=="furniture"?"FURNITURE SHOP":page=="owned"?"OWNED FURNITURE":page=="intro"?"GETTING STARTED":page=="supplier"?"SUPPLIER":page=="checkout"?"CHECKOUT":page=="settings"?"SETTINGS":page=="achievements"?"ACHIEVEMENTS":"STORE MANAGEMENT";
        void Intro()
        {
            Text("From Graduate to Tech Entrepreneur",36,110,1160,55,32);
            Text($"Build your first technology store.\n\nSavings: {campaign.balance.savings:N0} VND\nStartup bank loan: {campaign.balance.loan:N0} VND\nFirst month's rent: {campaign.balance.monthlyRent:N0} VND\n\nStarting does not borrow money or pay rent. Walk to the BANK desk outside the store and press E to apply for startup funding. You operate the store yourself: order products, receive boxes, stock shelves and serve customers.\n\nYou can reopen How to Play and Controls at any time through ESC.",36,185,1160,450,27);
            Button("Start Game / Visit Bank",36,675,760,60,()=>GetComponent<MainMenuUI>().BeginAcceptedCampaign());
            Button("Accept / Skip Tutorial",36,752,760,60,()=>{GetComponent<MainMenuUI>().BeginAcceptedCampaign();campaign.Data.tutorial=4;});
        }
        void Bank()
        {
            Text($"BANK / Startup funding\n\nLoan: {campaign.balance.loan:N0} VND\nFirst month lease: {campaign.balance.monthlyRent:N0} VND\n\nConfirm here to receive funding and pay the first lease. This can only be accepted once, at this desk.",36,120,1160,450,27);
            Button("Accept Loan and Lease",36,675,760,60,()=>{campaign.AcceptBankFunding();Render();});
        }
        void Supplier(){ShopCatalog(false);}
        void Checkout()
        {
            detail=Text("",40,120,1170,300,29);
            Button("1 / Scan Product",40,440,550,65,()=>{campaign.Scan();});Button("2 / Receive Payment",640,440,550,65,()=>{campaign.Receive();});
            Text("3 / Enter Change (card: 0 VND)",40,545,850,50,26);
            var go=new GameObject("Change",typeof(RectTransform),typeof(Image),typeof(TMP_InputField));go.transform.SetParent(panel,false);Place(go.GetComponent<RectTransform>(),40,600,550,65);go.GetComponent<Image>().color=new Color(.13f,.2f,.26f);
            change=go.GetComponent<TMP_InputField>();var label=new GameObject("Input text",typeof(RectTransform),typeof(TextMeshProUGUI));label.transform.SetParent(go.transform,false);var r=label.GetComponent<RectTransform>();r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=new Vector2(12,8);r.offsetMax=new Vector2(-12,-8);var text=label.GetComponent<TextMeshProUGUI>();text.fontSize=28;text.color=Color.white;change.textComponent=text;change.textViewport=r;change.contentType=TMP_InputField.ContentType.IntegerNumber;change.text="0";
            Button("4 / Complete Transaction",640,600,550,65,()=>{if(int.TryParse(change.text,out int value))campaign.Pay(value);});
            Text("Only valid completed transactions update stock and revenue. Serve customers manually.",40,720,1150,95,24);
        }
        void Overview()
        {
            detail=Text("",40,120,1170,460,25);
            detail.enableAutoSizing=true;detail.fontSizeMin=18;detail.fontSizeMax=25;
            Button("Order Products",40,615,350,60,()=>Show("supplier"));Button("Open / Close Store",440,615,350,60,()=>campaign.ToggleStore());Button("End Day",840,615,350,60,()=>campaign.EndDay());
            Button("Save Game",40,710,350,60,()=>GetComponent<MainMenuUI>().SaveGame());Button("Achievements",440,710,350,60,()=>Show("achievements"));Button("Furniture Shop",840,710,350,60,()=>Show("furniture"));
        }
        void Achievements(){Text("First Order: "+(campaign.Data.achievements.Contains("first_order")?"UNLOCKED":"Place your first supplier order")+"\n\nFirst Sale: "+(campaign.Data.achievements.Contains("first_sale")?"UNLOCKED":"Complete your first checkout transaction"),40,130,1160,580,28);}
        void Settings()
        {
            Text("Master Volume",40,125,700,45,27);Slider(40,185,AudioListener.volume,v=>{AudioListener.volume=v;PlayerPrefs.SetFloat("BusinessVolume",v);});
            var player=FindFirstObjectByType<PlayerController>();Text("Mouse Sensitivity",40,270,700,45,27);Slider(40,330,player.MouseSensitivity/5,v=>{player.SetMouseSensitivity(Mathf.Max(.1f,v*5));PlayerPrefs.SetFloat("BusinessMouse",player.MouseSensitivity);});
            Button("1280 × 720",40,450,350,60,()=>Screen.SetResolution(1280,720,Screen.fullScreen));Button("1920 × 1080",440,450,350,60,()=>Screen.SetResolution(1920,1080,Screen.fullScreen));Button("Fullscreen / Windowed",840,450,350,60,()=>Screen.fullScreen=!Screen.fullScreen);
            Button("Low Quality",40,555,550,60,()=>QualitySettings.SetQualityLevel(0,true));Button("High Quality",640,555,550,60,()=>QualitySettings.SetQualityLevel(QualitySettings.names.Length-1,true));
            Text("Settings apply to audio, mouse sensitivity and graphics quality.",40,685,1140,110,24);
        }
        void Slider(float x,float y,float value,UnityEngine.Events.UnityAction<float> action)
        {
            var go=new GameObject("Settings slider",typeof(RectTransform),typeof(Image),typeof(Slider));go.transform.SetParent(panel,false);Place(go.GetComponent<RectTransform>(),x,y,1120,35);go.GetComponent<Image>().color=new Color(.16f,.23f,.28f);
            var handle=new GameObject("Handle",typeof(RectTransform),typeof(Image));handle.transform.SetParent(go.transform,false);handle.GetComponent<Image>().color=Color.cyan;var slider=go.GetComponent<Slider>();slider.handleRect=handle.GetComponent<RectTransform>();slider.targetGraphic=handle.GetComponent<Image>();slider.handleRect.sizeDelta=new Vector2(24,45);slider.value=value;slider.onValueChanged.AddListener(action);
        }
        void Update()
        {
            if(!panel || Time.unscaledTime<refresh)return;refresh=Time.unscaledTime+.2f;if(notice)notice.text=campaign.Notice;
            if(page=="checkout" && detail)
            {
                var t=campaign.Front;if(t==null)detail.text="No customer at checkout.";else{var p=GameManager.Instance.Products.GetProduct(t.productId);detail.text=$"{t.customer}\nProduct: {p.displayName} / Total {p.price:N0} VND\n{(t.card?"Card Payment":"Cash tendered: "+t.tender.ToString("N0")+" VND")}\nScanned: {(t.scanned?"Yes":"No")} / Payment received: {(t.received?"Yes":"No")}";}
            }
            if(page=="overview" && detail)
            {
                var d=campaign.Data;string shipping=string.Join("\n",d.shipments.Select(s=>$"{campaign.Offer(s.productId)?.title}: {s.quantity} • {(s.arrived?"Delivered":"In transit")} • ID {s.id.Substring(0,6)}"));
                string progression=d.level>=campaign.MaximumStoreLevel?"Maximum store level reached.":$"{campaign.SalesToNextLevel} sale(s) until the next store level.";
                detail.text=$"Cash: {GameManager.Instance.Money:N0} VND / Debt: {d.debt:N0} VND\nDay {d.day} / Store {(d.open?"open":"closed")} / Level {d.level}/{campaign.MaximumStoreLevel}\n{progression}\nRevenue: {GameManager.Instance.Finance.Revenue:N0} / Cost of goods: {d.costOfGoods:N0}\nExpenses: {d.expenses:N0} / Net profit: {campaign.NetProfit:N0} VND\n\n{campaign.Objective}\n\n{shipping}\n{d.lastSummary}";
            }
        }
        TMP_Text Text(string value,float x,float y,float w,float h,float size){var go=new GameObject("Business text",typeof(RectTransform),typeof(TextMeshProUGUI));go.transform.SetParent(panel,false);Place(go.GetComponent<RectTransform>(),x,y,w,h);var t=go.GetComponent<TextMeshProUGUI>();t.text=value;t.fontSize=size;t.color=new Color(.88f,.94f,.97f);t.raycastTarget=false;return t;}
        void Button(string title,float x,float y,float w,float h,UnityEngine.Events.UnityAction action){var go=new GameObject(title,typeof(RectTransform),typeof(Image),typeof(Button));go.transform.SetParent(panel,false);Place(go.GetComponent<RectTransform>(),x,y,w,h);go.GetComponent<Image>().color=new Color(.1f,.23f,.3f);go.GetComponent<Button>().onClick.AddListener(action);var text=Text(title,x+12,y+12,w-24,h-12,24);text.alignment=TextAlignmentOptions.Center;}
        static void Place(RectTransform r,float x,float y,float w,float h){r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);}
    }
}
