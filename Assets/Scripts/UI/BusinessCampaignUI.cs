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
        Canvas canvas;RectTransform panel;TMP_Text detail,notice,paymentPrompt,paymentActionLabel;TMP_InputField change;
        string page="";readonly Dictionary<string,int> cart=new Dictionary<string,int>();
        string checkoutInputTicketId;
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
            Text("CỬA HÀNG / "+Title(),28,24,1200,58,34);Button("Đóng",1070,24,160,48,Close);
            notice=Text(campaign.Notice,28,858,1200,65,21);detail=null;change=null;paymentPrompt=null;paymentActionLabel=null;checkoutInputTicketId=null;
            if(page=="furniture"||page=="owned"||page=="maintenance"){FurniturePage();return;}
            if(page=="staff"){StaffPage();return;}
            if(page=="intro")Intro();else if(page=="bank")Bank();else if(page=="supplier")Supplier();else if(page=="licenses")LicensePage();else if(page=="checkout")Checkout();else if(page=="report")DayReport();else if(page=="settings")Settings();else if(page=="achievements")Achievements();else if(page=="about")Text("Từ sinh viên đến chủ cửa hàng công nghệ\n\nXây dựng và vận hành cửa hàng của bạn. Nhấn ESC để xem hướng dẫn, điều khiển và cài đặt.",36,120,1170,580,27);else Overview();
        }
        string Title()=>page=="furniture"?"CỬA HÀNG NỘI THẤT":page=="owned"?"NỘI THẤT ĐÃ SỞ HỮU":page=="intro"?"BẮT ĐẦU":page=="supplier"?"NHÀ CUNG CẤP":page=="licenses"?"GIẤY PHÉP BÁN HÀNG":page=="checkout"?"THANH TOÁN":page=="report"?"BÁO CÁO NGÀY":page=="settings"?"CÀI ĐẶT":page=="achievements"?"THÀNH TÍCH":page=="staff"?"NHÂN VIÊN":"QUẢN LÝ CỬA HÀNG";
        void Intro()
        {
            Text("Từ sinh viên đến chủ cửa hàng công nghệ",36,110,1160,55,32);
            Text($"Hãy xây dựng cửa hàng công nghệ đầu tiên của bạn.\n\nTiền tiết kiệm: {campaign.balance.savings:N0} VND\nKhoản vay khởi nghiệp: {campaign.balance.loan:N0} VND\nTiền thuê tháng đầu: {campaign.balance.monthlyRent:N0} VND\n\nBắt đầu chơi không tự vay tiền hay trả tiền thuê. Hãy đến quầy ngân hàng bên ngoài và nhấn E để nhận vốn. Tiền thuê được thu lại sau mỗi {BusinessCampaign.RentCycleDays} ngày trong game; chi phí điện và lương được tính khi kết thúc mỗi ngày. Bạn sẽ tự đặt hàng, nhận thùng, xếp hàng lên kệ và phục vụ khách.\n\nNhấn ESC bất cứ lúc nào để mở lại hướng dẫn và điều khiển.",36,185,1160,450,27);
            Button("Bắt đầu / Đến ngân hàng",36,675,760,60,()=>GetComponent<MainMenuUI>().BeginAcceptedCampaign());
            Button("Đồng ý / Bỏ qua hướng dẫn",36,752,760,60,()=>{GetComponent<MainMenuUI>().BeginAcceptedCampaign();campaign.Data.tutorial=4;});
        }
        void Bank()
        {
            Text($"NGÂN HÀNG / Vay khởi nghiệp\n\nKhoản vay: {campaign.balance.loan:N0} VND\nTiền thuê tháng đầu: {campaign.balance.monthlyRent:N0} VND\n\nXác nhận tại đây để nhận vốn và trả tiền thuê tháng đầu. Tiền thuê tiếp theo được thu sau mỗi {BusinessCampaign.RentCycleDays} ngày trong game; điện và lương thu ngân được tính vào cuối ngày. Chỉ có thể nhận vốn một lần tại quầy này.",36,120,1160,450,27);
            Button("Nhận khoản vay và trả tiền thuê",36,675,760,60,()=>{campaign.AcceptBankFunding();Render();});
        }
        void Supplier(){ShopCatalog(false);}
        void Checkout()
        {
            detail=Text("",40,120,1170,300,29);
            Button("1 / Quét sản phẩm",40,440,550,65,()=>{campaign.Scan();});Button("2 / Xác nhận khách thanh toán",640,440,550,65,()=>{campaign.Receive();});
            paymentPrompt=Text("3 / Nhập tiền thừa (VND)",40,545,1150,50,23);
            var go=new GameObject("Change",typeof(RectTransform),typeof(Image),typeof(TMP_InputField));go.transform.SetParent(panel,false);Place(go.GetComponent<RectTransform>(),40,600,550,65);go.GetComponent<Image>().color=new Color(.13f,.2f,.26f);
            change=go.GetComponent<TMP_InputField>();var label=new GameObject("Input text",typeof(RectTransform),typeof(TextMeshProUGUI));label.transform.SetParent(go.transform,false);var r=label.GetComponent<RectTransform>();r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=new Vector2(12,8);r.offsetMax=new Vector2(-12,-8);var text=label.GetComponent<TextMeshProUGUI>();text.fontSize=28;text.color=Color.white;change.textComponent=text;change.textViewport=r;change.contentType=TMP_InputField.ContentType.IntegerNumber;change.text="0";
            var payButton=Button("4 / Hoàn tất tiền mặt",640,600,550,65,()=>{
                var ticket=campaign.Front;
                if(ticket==null){campaign.Tell("Chưa có khách ở quầy thanh toán.");return;}
                if(!int.TryParse(change.text,out int value)){campaign.Tell("Hãy nhập số tiền hợp lệ.");return;}
                if(ticket.card)campaign.PayCard(value);else campaign.Pay(value);
            });
            paymentActionLabel=payButton.GetComponentInChildren<TMP_Text>();
            Text("Thanh toán thẻ yêu cầu nhập đúng tổng hóa đơn vào POS. Tiền mặt yêu cầu nhập tiền thừa chính xác.",40,720,1150,95,24);
            RefreshCheckout();
        }
        void Overview()
        {
            detail=Text("",40,120,1170,460,25);
            detail.enableAutoSizing=true;detail.fontSizeMin=18;detail.fontSizeMax=25;
            Button("Đặt hàng",30,615,280,60,()=>Show("supplier"));Button("Mở / Đóng cửa",330,615,280,60,()=>campaign.ToggleStore());Button("Kết thúc ngày",630,615,280,60,()=>campaign.EndDay());Button("Báo cáo ngày",930,615,280,60,()=>Show("report"));
            Button("Lưu trò chơi",30,710,280,60,()=>GetComponent<MainMenuUI>().SaveGame());Button("Thành tích",330,710,280,60,()=>Show("achievements"));Button("Cửa hàng nội thất",630,710,280,60,()=>Show("furniture"));Button("Nhân viên",930,710,280,60,()=>Show("staff"));
            if(campaign.Data.expansionLevel>=campaign.MaximumExpansionLevel)
                Text($"Kích thước cửa hàng: {campaign.StoreWidth:0} × {campaign.StoreDepth:0} m • Đã mở rộng tối đa",40,790,1170,52,23);
            else
                Button($"Mở rộng cửa hàng lên {campaign.StoreWidth+2:0} × {campaign.StoreDepth+2:0} m • {campaign.NextExpansionCost:N0} VND",40,790,1170,60,()=>{campaign.PurchaseExpansion();Render();});
        }
        void DayReport()
        {
            string report=string.IsNullOrWhiteSpace(campaign.Data.lastSummary)?"Chưa có báo cáo ngày. Hãy kết thúc một ngày để xem doanh thu và chi phí chi tiết.":campaign.Data.lastSummary;
            var text=Text(report,40,120,1170,600,26);text.enableAutoSizing=true;text.fontSizeMin=20;text.fontSizeMax=26;
            Button("Quay lại",40,770,350,60,()=>Show("overview"));
        }
        void Achievements(){Text("Đơn hàng đầu tiên: "+(campaign.Data.achievements.Contains("first_order")?"ĐÃ ĐẠT":"Đặt đơn đầu tiên từ nhà cung cấp")+"\n\nLần bán đầu tiên: "+(campaign.Data.achievements.Contains("first_sale")?"ĐÃ ĐẠT":"Hoàn tất giao dịch đầu tiên tại quầy"),40,130,1160,580,28);}
        void Settings()
        {
            Text("Âm lượng tổng",40,125,700,45,27);Slider(40,185,AudioListener.volume,v=>{AudioListener.volume=v;PlayerPrefs.SetFloat("BusinessVolume",v);});
            var player=FindFirstObjectByType<PlayerController>();Text("Độ nhạy chuột",40,270,700,45,27);Slider(40,330,player.MouseSensitivity/5,v=>{player.SetMouseSensitivity(Mathf.Max(.1f,v*5));PlayerPrefs.SetFloat("BusinessMouse",player.MouseSensitivity);});
            Button("1280 × 720",40,450,350,60,()=>Screen.SetResolution(1280,720,Screen.fullScreen));Button("1920 × 1080",440,450,350,60,()=>Screen.SetResolution(1920,1080,Screen.fullScreen));Button("Toàn màn hình / Cửa sổ",840,450,350,60,()=>Screen.fullScreen=!Screen.fullScreen);
            Button("Đồ họa thấp",40,555,550,60,()=>QualitySettings.SetQualityLevel(0,true));Button("Đồ họa cao",640,555,550,60,()=>QualitySettings.SetQualityLevel(QualitySettings.names.Length-1,true));
            Text("Cài đặt áp dụng cho âm thanh, độ nhạy chuột và chất lượng đồ họa.",40,685,1140,110,24);
        }
        void Slider(float x,float y,float value,UnityEngine.Events.UnityAction<float> action)
        {
            var go=new GameObject("Settings slider",typeof(RectTransform),typeof(Image),typeof(Slider));go.transform.SetParent(panel,false);Place(go.GetComponent<RectTransform>(),x,y,1120,35);go.GetComponent<Image>().color=new Color(.16f,.23f,.28f);
            var handle=new GameObject("Handle",typeof(RectTransform),typeof(Image));handle.transform.SetParent(go.transform,false);handle.GetComponent<Image>().color=Color.cyan;var slider=go.GetComponent<Slider>();slider.handleRect=handle.GetComponent<RectTransform>();slider.targetGraphic=handle.GetComponent<Image>();slider.handleRect.sizeDelta=new Vector2(24,45);slider.value=value;slider.onValueChanged.AddListener(action);
        }
        void Update()
        {
            if(!panel || Time.unscaledTime<refresh)return;refresh=Time.unscaledTime+.2f;if(notice)notice.text=campaign.Notice;
            if(page=="checkout"&&detail)RefreshCheckout();
            if(page=="overview" && detail)
            {
                var d=campaign.Data;string shipping=string.Join("\n",d.shipments.Select(s=>$"{GameLanguage.ProductName(s.productId,campaign.Offer(s.productId)?.title)}: {s.quantity} • {(s.arrived?"Đã giao":"Đang vận chuyển")} • Mã {s.id.Substring(0,6)}"));
                string progression=d.level>=campaign.MaximumStoreLevel?"Cửa hàng đã đạt cấp tối đa.":$"Còn {campaign.SalesToNextLevel} lượt bán để lên cấp tiếp theo.";
                string rentSchedule=!d.bankFundingAccepted?"chưa thanh toán kỳ thuê đầu tiên":d.rentScheduleInitialized?$"{d.rentDaysRemaining} ngày tới kỳ thuê tiếp theo":$"{BusinessCampaign.RentCycleDays} ngày tới kỳ thuê tiếp theo";
                string lastReport=string.IsNullOrWhiteSpace(d.lastSummary)?"Chưa có báo cáo ngày":d.lastSummary.Split('\n')[0];
                detail.text=$"Tiền mặt: {GameManager.Instance.Money:N0} VND / Nợ: {d.debt:N0} VND\nNgày {d.day} / Giờ {campaign.CurrentTime} / Cửa hàng {(d.open?"đang mở":"đang đóng")} / Cấp {d.level}/{campaign.MaximumStoreLevel}\n{progression}\nKích thước cửa hàng: {campaign.StoreWidth:0} × {campaign.StoreDepth:0} m • Mở rộng {d.expansionLevel}/{campaign.MaximumExpansionLevel} • Đã đầu tư {d.expansionSpent:N0} VND\nDoanh thu: {GameManager.Instance.Finance.Revenue:N0} / Vốn hàng: {d.costOfGoods:N0}\nChi phí tích lũy: {d.expenses:N0} / Lợi nhuận ròng: {campaign.NetProfit:N0} VND\nThuê mặt bằng: {campaign.balance.monthlyRent:N0} VND / {BusinessCampaign.RentCycleDays} ngày • {rentSchedule}\nĐiện / vận hành hằng ngày: {campaign.balance.operatingCost:N0} VND\nThị trường: {campaign.MarketHeadline}\nNhân viên thu ngân: {(d.cashierHired?"có":"chưa thuê")}\nBáo cáo gần nhất: {lastReport}\n\n{campaign.Objective}\n\n{shipping}";
            }
        }
        void RefreshCheckout()
        {
            var t=campaign.Front;
            if(t==null)
            {
                detail.text="Chưa có khách tại quầy thanh toán.";
                paymentPrompt.text=GameLanguage.Translate("3 / Nhập tiền thừa hoặc số tiền POS");
                paymentActionLabel.text=GameLanguage.Translate("4 / Hoàn tất thanh toán");
                if(change&&checkoutInputTicketId!=null){change.text="0";checkoutInputTicketId=null;}
                return;
            }

            var p=GameManager.Instance.Products.GetProduct(t.productId);
            if(checkoutInputTicketId!=t.id){change.text=t.card?"":"0";checkoutInputTicketId=t.id;}
            paymentPrompt.text=GameLanguage.Translate(t.card
                ? "3 / POS cần nhập chính xác: "+p.price.ToString("N0")+" VND"
                : "3 / Khách đưa: "+t.tender.ToString("N0")+" VND • Tiền thừa cần trả: "+(t.tender-p.price).ToString("N0")+" VND");
            paymentActionLabel.text=GameLanguage.Translate(t.card?"4 / Xác nhận thanh toán POS":"4 / Hoàn tất tiền mặt");
            string nextStep=!t.scanned?"Bước tiếp theo: nhấn 1 để quét sản phẩm.":!t.received?"Bước tiếp theo: nhấn 2 để xác nhận khách đã trả tiền.":t.card?"Nhập đúng tổng hóa đơn vào POS rồi nhấn 4.":"Nhập tiền thừa chính xác rồi nhấn 4.";
            string productName=GameLanguage.ProductName(p.id,p.displayName);
            detail.text=$"{GameLanguage.Translate(t.customer)}\n{(t.scanned?"Đã quét":"Sản phẩm")}: {productName} - {p.price:N0} VND\nTổng tiền: {p.price:N0} VND\n{(t.card?"Thanh toán bằng thẻ • POS":"Khách đưa: "+t.tender.ToString("N0")+" VND")}\nĐã quét: {(t.scanned?"Rồi":"Chưa")} / {(t.received?"Đã xác nhận thanh toán":"Chưa xác nhận")}\n{nextStep}";
        }
        TMP_Text Text(string value,float x,float y,float w,float h,float size){var go=new GameObject("Business text",typeof(RectTransform),typeof(TextMeshProUGUI));go.transform.SetParent(panel,false);Place(go.GetComponent<RectTransform>(),x,y,w,h);var t=go.GetComponent<TextMeshProUGUI>();t.text=GameLanguage.Translate(value);t.fontSize=size;t.color=new Color(.88f,.94f,.97f);t.raycastTarget=false;return t;}
        UnityEngine.UI.Button Button(string title,float x,float y,float w,float h,UnityEngine.Events.UnityAction action){title=GameLanguage.Translate(title);var go=new GameObject(title,typeof(RectTransform),typeof(Image),typeof(Button));go.transform.SetParent(panel,false);Place(go.GetComponent<RectTransform>(),x,y,w,h);go.GetComponent<Image>().color=new Color(.1f,.23f,.3f);var button=go.GetComponent<Button>();button.onClick.AddListener(action);var text=Text(title,x+12,y+12,w-24,h-12,24);text.alignment=TextAlignmentOptions.Center;return button;}
        static void Place(RectTransform r,float x,float y,float w,float h){r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);}
    }
}
