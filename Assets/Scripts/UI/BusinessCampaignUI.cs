using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TechStoreSimulator
{
    public sealed class BusinessCampaignUI : MonoBehaviour
    {
        public BusinessCampaign campaign;
        Canvas canvas;RectTransform panel;TMP_Text detail,notice;TMP_InputField change;
        string page="";readonly Dictionary<string,int> cart=new Dictionary<string,int>();
        float refresh;
        public void Show(string name)
        {
            if(!canvas)
            {
                var go=new GameObject("BusinessCampaignCanvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));go.transform.SetParent(transform,false);canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=70;
                var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            }
            page=name;campaign.SetUI(true);Render();
        }
        public void Close(){page="";if(panel)Destroy(panel.gameObject);panel=null;campaign.SetUI(false);}
        void Render()
        {
            if(panel){panel.gameObject.SetActive(false);Destroy(panel.gameObject);}
            var go=new GameObject("Business modal",typeof(RectTransform),typeof(Image));go.transform.SetParent(canvas.transform,false);panel=go.GetComponent<RectTransform>();panel.anchorMin=panel.anchorMax=new Vector2(.5f,.5f);panel.sizeDelta=new Vector2(1260,940);go.GetComponent<Image>().color=new Color(.025f,.05f,.08f,.98f);
            Text("TECH STORE / "+Title(),28,24,1200,58,34);Button("Đóng",1070,24,160,48,Close);
            notice=Text(campaign.Notice,28,858,1200,65,21);detail=null;change=null;
            if(page=="intro")Intro();else if(page=="supplier")Supplier();else if(page=="checkout")Checkout();else if(page=="settings")Settings();else if(page=="achievements")Achievements();else if(page=="about")Text("From Graduate to Tech Entrepreneur\n\nBạn vừa tốt nghiệp ngành công nghệ thông tin. Hãy tự tay xây dựng cửa hàng từ lô hàng đầu tiên.\n\nWASD: di chuyển • Chuột: nhìn • E: tương tác\nF: mở thùng • Q: đặt thùng • Tab: quản lý\nM: bản đồ • Esc: tạm dừng",36,120,1170,580,27);else Overview();
        }
        string Title()=>page=="intro"?"KHỞI NGHIỆP":page=="supplier"?"NHÀ CUNG CẤP":page=="checkout"?"THANH TOÁN":page=="settings"?"CÀI ĐẶT":page=="achievements"?"THÀNH TỰU":page=="about"?"GIỚI THIỆU":"QUẢN LÝ CỬA HÀNG";
        void Intro()
        {
            Text("Từ giảng đường đến cửa hàng đầu tiên",36,110,1160,55,32);
            Text("Bạn vừa tốt nghiệp ngành CNTT. Với kiến thức phần cứng và ước mơ khởi nghiệp, bạn quyết định bắt đầu từ một cửa hàng nhỏ 30 m².\n\nTiền tiết kiệm: 10.000.000 VNĐ\nKhoản vay ngân hàng: 50.000.000 VNĐ\nThuê tháng đầu: 5.000.000 VNĐ\nNhân viên: 0\n\nBạn tự đặt hàng, nhận thùng, xếp kệ và tính tiền. Showroom lớn chưa thuộc sở hữu của bạn.\n\nBản lưu cũ không bị ghi đè khi xem giới thiệu; lưu mới chỉ thực hiện qua nút Lưu hoặc cuối ngày.",36,185,1160,450,27);
            Button("Xác nhận vay và thuê • Bắt đầu",36,675,760,60,()=>{GetComponent<MainMenuUI>().BeginAcceptedCampaign();});
            Button("Đồng ý, bỏ qua hướng dẫn",36,752,760,60,()=>{GetComponent<MainMenuUI>().BeginAcceptedCampaign();campaign.Data.tutorial=4;});
        }
        void Supplier()
        {
            Text("Hàng giao tới khu nhận hàng sau "+campaign.balance.deliverySeconds+" giây trong game. Phí vận chuyển: "+campaign.balance.shipping.ToString("N0")+" VNĐ/đơn.",32,105,1190,65,24);
            int row=0;
            foreach(var p in campaign.balance.catalog.Where(p=>p.unlockLevel<=campaign.Data.level && new[]{"mouse","keyboard","ssd"}.Contains(p.id)))
            {
                int y=190+row++*155;int quantity=cart.TryGetValue(p.id,out int n)?n:0;
                if(p.icon){var image=new GameObject("Ảnh "+p.title,typeof(RectTransform),typeof(Image));image.transform.SetParent(panel,false);Place(image.GetComponent<RectTransform>(),40,y,125,115);image.GetComponent<Image>().sprite=p.icon;image.GetComponent<Image>().preserveAspect=true;}
                Text($"{p.title}\nGiá nhập {p.cost:N0} • Bán tham khảo {p.retail:N0} VNĐ\nTrên kệ: {GameManager.Instance.Products.GetStock(p.id)} • Trong giỏ: {quantity}",190,y,720,130,25);
                string id=p.id;Button("+1",930,y,110,50,()=>{cart[id]=Math.Min(50,(cart.TryGetValue(id,out int v)?v:0)+1);Render();});Button("−1",1055,y,110,50,()=>{if(cart.TryGetValue(id,out int v)){if(v<=1)cart.Remove(id);else cart[id]=v-1;}Render();});
            }
            long total=cart.Count==0?0:campaign.balance.shipping+cart.Sum(i=>(long)campaign.Offer(i.Key).cost*i.Value);
            Text("Tổng giỏ: "+total.ToString("N0")+" VNĐ",40,665,1130,55,27);
            Button("Xác nhận đặt hàng",40,740,460,65,()=>{if(campaign.Order(cart))cart.Clear();Render();});Button("Báo cáo và đơn vận chuyển",535,740,600,65,()=>Show("overview"));
        }
        void Checkout()
        {
            detail=Text("",40,120,1170,300,29);
            Button("1 • Quét sản phẩm",40,440,550,65,()=>{campaign.Scan();});Button("2 • Nhận tiền / thẻ",640,440,550,65,()=>{campaign.Receive();});
            Text("3 • Nhập tiền thừa (thẻ: 0 VNĐ)",40,545,850,50,26);
            var go=new GameObject("Tiền thừa",typeof(RectTransform),typeof(Image),typeof(TMP_InputField));go.transform.SetParent(panel,false);Place(go.GetComponent<RectTransform>(),40,600,550,65);go.GetComponent<Image>().color=new Color(.13f,.2f,.26f);
            change=go.GetComponent<TMP_InputField>();var label=new GameObject("Input text",typeof(RectTransform),typeof(TextMeshProUGUI));label.transform.SetParent(go.transform,false);var r=label.GetComponent<RectTransform>();r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=new Vector2(12,8);r.offsetMax=new Vector2(-12,-8);var text=label.GetComponent<TextMeshProUGUI>();text.fontSize=28;text.color=Color.white;change.textComponent=text;change.textViewport=r;change.contentType=TMP_InputField.ContentType.IntegerNumber;change.text="0";
            Button("4 • Hoàn tất giao dịch",640,600,550,65,()=>{if(int.TryParse(change.text,out int value))campaign.Pay(value);});
            Text("Chỉ bước 4 hợp lệ mới trừ hàng và cộng doanh thu. Không có nhân viên tự thanh toán.",40,720,1150,95,24);
        }
        void Overview()
        {
            detail=Text("",40,120,1170,460,25);
            detail.enableAutoSizing=true;detail.fontSizeMin=18;detail.fontSizeMax=25;
            Button("Nhập hàng",40,615,350,60,()=>Show("supplier"));Button("Mở / đóng cửa",440,615,350,60,()=>campaign.ToggleStore());Button("Kết thúc ngày",840,615,350,60,()=>campaign.EndDay());
            Button("Lưu trò chơi",40,710,350,60,()=>GetComponent<MainMenuUI>().SaveGame());Button("Thành tựu",440,710,350,60,()=>Show("achievements"));Button("Cài đặt",840,710,350,60,()=>Show("settings"));
        }
        void Achievements()
        {
            Text("Bước chân đầu tiên: "+(campaign.Data.achievements.Contains("first_sale")?"ĐÃ MỞ KHÓA":"Hoàn thành giao dịch hợp lệ đầu tiên")+"\n\nNhà kinh doanh trẻ: "+(campaign.Data.achievements.Contains("first_order")?"ĐÃ MỞ KHÓA":"Đặt lô hàng đầu tiên")+"\n\nCác mốc nâng cấp, sửa chữa, nhân viên và thành tựu cuối game chưa được triển khai trong checkpoint Phase 1. Không dùng số liệu giả để mở khóa.",40,130,1160,580,28);
        }
        void Settings()
        {
            Text("Âm lượng tổng",40,125,700,45,27);Slider(40,185,AudioListener.volume,v=>{AudioListener.volume=v;PlayerPrefs.SetFloat("BusinessVolume",v);});
            var player=FindFirstObjectByType<PlayerController>();Text("Độ nhạy chuột",40,270,700,45,27);Slider(40,330,player.MouseSensitivity/5,v=>{player.SetMouseSensitivity(Mathf.Max(.1f,v*5));PlayerPrefs.SetFloat("BusinessMouse",player.MouseSensitivity);});
            Button("1280 × 720",40,450,350,60,()=>Screen.SetResolution(1280,720,Screen.fullScreen));Button("1920 × 1080",440,450,350,60,()=>Screen.SetResolution(1920,1080,Screen.fullScreen));Button("Toàn màn hình / cửa sổ",840,450,350,60,()=>Screen.fullScreen=!Screen.fullScreen);
            Button("Chất lượng thấp",40,555,550,60,()=>QualitySettings.SetQualityLevel(0,true));Button("Chất lượng cao",640,555,550,60,()=>QualitySettings.SetQualityLevel(QualitySettings.names.Length-1,true));
            Text("Thiết lập tác động trực tiếp tới AudioListener, PlayerController và QualitySettings. Graphics API giữ DirectX 11.",40,685,1140,110,24);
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
                var t=campaign.Front;if(t==null)detail.text="Chưa có khách tại quầy.";else{var p=GameManager.Instance.Products.GetProduct(t.productId);detail.text=$"{t.customer}\nSản phẩm: {p.displayName} • Tổng {p.price:N0} VNĐ\n{(t.card?"Thanh toán thẻ":"Tiền mặt khách đưa: "+t.tender.ToString("N0")+" VNĐ")}\nĐã quét: {(t.scanned?"Có":"Chưa")} • Đã nhận thanh toán: {(t.received?"Có":"Chưa")}";}
            }
            if(page=="overview" && detail)
            {
                var d=campaign.Data;string shipping=string.Join("\n",d.shipments.Select(s=>$"{campaign.Offer(s.productId)?.title}: {s.quantity} • {(s.arrived?"Đã giao":"Đang vận chuyển")} • ID {s.id.Substring(0,6)}"));
                detail.text=$"Tiền: {GameManager.Instance.Money:N0} VNĐ • Nợ: {d.debt:N0} VNĐ\nNgày {d.day} • Cửa hàng {(d.open?"đang mở":"đang đóng")} • Cấp {d.level}/5\nDoanh thu: {GameManager.Instance.Finance.Revenue:N0} • Giá vốn: {d.costOfGoods:N0}\nChi phí: {d.expenses:N0} • Lợi nhuận ròng: {campaign.NetProfit:N0} VNĐ\n\n{campaign.Objective}\n\n{shipping}\n{d.lastSummary}";
            }
        }
        TMP_Text Text(string value,float x,float y,float w,float h,float size){var go=new GameObject("Business text",typeof(RectTransform),typeof(TextMeshProUGUI));go.transform.SetParent(panel,false);Place(go.GetComponent<RectTransform>(),x,y,w,h);var t=go.GetComponent<TextMeshProUGUI>();t.text=value;t.fontSize=size;t.color=new Color(.88f,.94f,.97f);t.raycastTarget=false;return t;}
        void Button(string title,float x,float y,float w,float h,UnityEngine.Events.UnityAction action){var go=new GameObject(title,typeof(RectTransform),typeof(Image),typeof(Button));go.transform.SetParent(panel,false);Place(go.GetComponent<RectTransform>(),x,y,w,h);go.GetComponent<Image>().color=new Color(.1f,.23f,.3f);go.GetComponent<Button>().onClick.AddListener(action);var text=Text(title,x+12,y+12,w-24,h-12,24);text.alignment=TextAlignmentOptions.Center;}
        static void Place(RectTransform r,float x,float y,float w,float h){r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);}
    }
}
