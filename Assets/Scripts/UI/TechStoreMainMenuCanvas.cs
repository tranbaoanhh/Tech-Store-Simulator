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
    readonly string[] topics={"Bắt đầu chơi","Đặt hàng sản phẩm","Nhận hàng giao","Xử lý thùng hàng","Xếp hàng lên kệ","Vận hành cửa hàng","Thanh toán","Cửa hàng nội thất","Chế độ xây dựng","Quản lý tài chính","Thành tích","Lưu và tải trò chơi"};
    readonly string[] guides={
        "Bắt đầu trò chơi mới với số tiền tiết kiệm. Đi đến quầy ngân hàng bên ngoài và nhấn {E} để nhận khoản vay. Bắt đầu hoặc bỏ qua hướng dẫn không làm thay đổi khoản vay hay tiền thuê.\n\n1. Bắt đầu hoặc bỏ qua hướng dẫn.\n2. Đến ngân hàng và xác nhận khoản vay cùng tiền thuê tháng đầu.\n3. Dùng máy tính trong cửa hàng để đặt những sản phẩm đầu tiên.",
        "1. Đến máy tính quản lý và nhấn {E}.\n2. Mở trang Nhà cung cấp.\n3. Chọn số lượng sản phẩm đã mở khóa.\n4. Xác nhận đơn; tiền hàng và phí giao được trừ từ ví.\n\nChỉ đặt được sản phẩm nhà cung cấp đang bán. Hãy để dành đủ tiền vận hành.",
        "1. Xem đơn giao trong mục Quản lý cửa hàng.\n2. Chờ thời gian giao hàng trong game.\n3. Đến khu nhận hàng bên cạnh cửa hàng.\n4. Nhắm vào thùng hàng và nhấn {E}.\n\nThời gian giao hàng dừng khi trò chơi tạm dừng.",
        "1. Nhắm vào thùng đã giao và nhấn {E} để nhặt.\n2. Nhấn {F} để mở thùng.\n3. Nhấn {G} để đặt thùng xuống.\n4. Mang thùng rỗng đến điểm tái chế và nhấn {E}.\n\nTạm dừng trò chơi không làm rơi thùng đang cầm. Thùng đã mở vẫn giữ nguyên; nhấn {F} lần nữa không tạo thêm sản phẩm.",
        "1. Mua kệ trong Cửa hàng nội thất và đặt bằng Chế độ xây dựng.\n2. Mở thùng sản phẩm bằng {F}.\n3. Nhắm vào vị trí bất kỳ trên kệ đã mua rồi nhấn {E} để xếp từng món.\n4. Kệ lớn chứa tối đa 24 món khác loại; kệ nhỏ chứa tối đa 12 món.\n\nMỗi lần nhấn sẽ chuyển một món từ thùng lên kệ.",
        "1. Xếp hàng lên kệ trước khi mở cửa.\n2. Nhấn {E} ở bảng cửa hàng hoặc bật cửa trong mục Quản lý.\n3. Phục vụ khách tại quầy thanh toán.\n4. Đóng cửa và đợi khách rời đi.\n5. Chọn Kết thúc ngày trong mục Quản lý để trả chi phí vận hành và lưu tiến trình.",
        "1. Đợi khách đến quầy thanh toán.\n2. Nhấn {E} ở quầy.\n3. Quét sản phẩm.\n4. Nhận thanh toán.\n5. Nhập đúng tiền thừa; thanh toán thẻ thì nhập 0.\n6. Hoàn tất giao dịch.\n\nChỉ giao dịch hợp lệ mới trừ hàng trong kho và ghi nhận doanh thu.",
        "1. Mở Cửa hàng nội thất từ máy tính hoặc đến cửa hàng.\n2. Chọn món đồ vừa túi tiền và xem yêu cầu.\n3. Xác nhận mua bằng tiền trong game.\n4. Nhận kiện hàng.\n5. Nhấn {F} để mở kiện; chế độ đặt đồ sẽ tự bật.\n6. Nhắm xuống sàn, nhấn {R} để xoay rồi bấm chuột trái để đặt. Nhấn ESC để hủy; bạn vẫn giữ quyền sở hữu. Nhấn {B} để thử lại.",
        "1. Nhấn {B} để xem đồ nội thất đã sở hữu.\n2. Chọn Lắp đặt hoặc Di chuyển.\n3. Nhắm vào vị trí sàn trống trong cửa hàng.\n4. Nhấn {R} để xoay 90 độ.\n5. Bấm chuột trái để xác nhận vị trí hợp lệ.\n6. Bấm chuột phải để hủy.\n\nBản xem trước cho biết có đặt được hay không. Hãy đặt thùng đang cầm xuống trước khi xây dựng.",
        "1. Nhấn {Tab} để mở Quản lý cửa hàng.\n2. Xem tiền mặt, nợ, doanh thu, vốn hàng, chi phí và lợi nhuận ròng.\n3. Dự trù tiền giao hàng, nội thất và chi phí mỗi ngày.\n4. Đóng cửa và phục vụ hết khách trước khi kết thúc ngày.\n\nKhoản vay khởi nghiệp được ghi là nợ. Chức năng tự trả nợ hiện chưa có.",
        "Mở mục Thành tích trong menu tạm dừng để xem các mốc đã có.\n\nĐơn hàng đầu tiên: đặt đơn hợp lệ từ nhà cung cấp.\nLần bán đầu tiên: hoàn tất giao dịch tại quầy.\n\nTiến độ thành tích được lưu cùng chiến dịch.",
        "1. Nhấn ESC để mở menu tạm dừng.\n2. Chọn Lưu trò chơi để lưu chiến dịch hiện tại.\n3. Chọn Tải trò chơi để khôi phục tiến trình đã lưu.\n4. Có thể chọn Tiếp tục trò chơi ở menu chính.\n\nKết thúc ngày sẽ tự lưu. Tải trò chơi sẽ thay tiến trình hiện tại. Cài đặt và phím điều khiển được lưu riêng."};
    System.Collections.IEnumerator Start(){yield return null;yield return null;menu=GetComponent<MainMenuUI>();if(!menu && GameManager.Instance)menu=GameManager.Instance.GetComponent<MainMenuUI>();if(menu)menu.UseCanvasMenu=true;ApplySettings();}
    public bool Back(){if(page=="")return false;page="";rebind=-1;scroll=Vector2.zero;return true;}
    void Open(string value){page=value;scroll=Vector2.zero;rebind=-1;}
    void ApplySettings(){AudioListener.volume=PlayerPrefs.GetFloat("BusinessVolume",1);if(!PlayerPrefs.HasKey("Graphics.Quality"))PlayerPrefs.SetInt("Graphics.Quality",Mathf.Clamp(PlayerPrefs.GetInt("Pause.Quality",QualitySettings.GetQualityLevel()),0,2));if(!PlayerPrefs.HasKey("Graphics.Width")&&PlayerPrefs.HasKey("Pause.Width")){PlayerPrefs.SetInt("Graphics.Width",PlayerPrefs.GetInt("Pause.Width"));PlayerPrefs.SetInt("Graphics.Height",PlayerPrefs.GetInt("Pause.Height"));PlayerPrefs.SetInt("Graphics.DisplayMode",PlayerPrefs.GetInt("Pause.Fullscreen",(int)Screen.fullScreenMode));}TechStoreGraphicsOptions.ApplySaved();}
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
        GUILayout.Label(page==""?(menu.AtMainMenu?"MÔ PHỎNG CỬA HÀNG CÔNG NGHỆ":"ĐANG TẠM DỪNG"):page,title);
        if(page!=""){if(Btn("Quay lại "+(menu.AtMainMenu?"Menu chính":"Menu tạm dừng")+" [ESC]"))Back();}
        scroll=GUILayout.BeginScrollView(scroll);
        if(page=="")Home();else if(page=="Hướng dẫn chơi")Help();else if(page=="Điều khiển")Controls();else if(page=="Cài đặt")Settings();else if(page=="Mục tiêu")Objectives();else if(page=="Thành tích")Achievements();
        GUILayout.EndScrollView();GUILayout.Label(message,body);GUILayout.EndArea();GUI.matrix=Matrix4x4.identity;
    }
    void Home()
    {
        if(menu.AtMainMenu){if(Btn("Trò chơi mới"))menu.NewGame();GUI.enabled=menu.HasSave;if(Btn("Tiếp tục"))menu.ContinueGame();GUI.enabled=true;}
        if(menu.HasStarted && Btn("Tiếp tục chơi"))menu.ResumeGame();
        if(Btn("Hướng dẫn chơi"))Open("Hướng dẫn chơi");if(Btn("Điều khiển"))Open("Điều khiển");
        if(menu.HasStarted && Btn("Mục tiêu"))Open("Mục tiêu");if(Btn("Thành tích"))Open("Thành tích");if(Btn("Cài đặt"))Open("Cài đặt");
        if(menu.HasStarted && Btn("Lưu trò chơi")){menu.SaveGame();message=menu.Message;}
        GUI.enabled=menu.HasSave;if(Btn("Tải trò chơi")){menu.ContinueGame();message=menu.Message;}GUI.enabled=true;
        if(!menu.AtMainMenu && Btn("Menu chính"))menu.ReturnToMainMenu();if(Btn("Thoát trò chơi"))menu.QuitGame();
    }
    void Help()
    {
        GUILayout.BeginHorizontal();GUILayout.BeginVertical(GUILayout.Width(280));categories=GUILayout.BeginScrollView(categories,GUILayout.Height(490));
        for(int i=0;i<topics.Length;i++)if(Btn((topic==i?"> ":"")+topics[i]))topic=i;
        GUILayout.EndScrollView();GUILayout.EndVertical();GUILayout.BeginVertical();GUILayout.Label(topics[topic],title);var campaign=menu.GetComponent<BusinessCampaign>();if((topic==1 || topic==2 || topic==4) && campaign && campaign.balance.catalog.Length>0 && campaign.balance.catalog[0].icon){var sprite=campaign.balance.catalog[0].icon;var area=GUILayoutUtility.GetRect(72,72,GUILayout.Width(72));var uv=sprite.textureRect;GUI.DrawTextureWithTexCoords(area,sprite.texture,new Rect(uv.x/sprite.texture.width,uv.y/sprite.texture.height,uv.width/sprite.texture.width,uv.height/sprite.texture.height));}GUILayout.Label(Bind(guides[topic]),body);GUILayout.EndVertical();GUILayout.EndHorizontal();
    }
    void Controls()
    {
        GUILayout.Label("Di chuyển",title);for(int i=0;i<7;i++)GUILayout.Label(GameplayBindings.Label(GameplayBindings.Defaults[i])+" : "+GameplayBindings.Names[i],body);GUILayout.Label("Chuột : Nhìn xung quanh",body);
        GUILayout.Label("Tương tác",title);for(int i=7;i<10;i++)GUILayout.Label(GameplayBindings.Label(GameplayBindings.Defaults[i])+" : "+GameplayBindings.Names[i],body);
        GUILayout.Label("E : Xếp từng sản phẩm lên kệ đã mua",body);
        GUILayout.Label("Chế độ xây dựng",title);for(int i=10;i<12;i++)GUILayout.Label(GameplayBindings.Label(GameplayBindings.Defaults[i])+" : "+GameplayBindings.Names[i],body);GUILayout.Label("Chuột trái : Xác nhận đặt\nChuột phải : Hủy đặt\n"+GameplayBindings.Label(KeyCode.G)+" : Di chuyển đồ đang ngắm",body);
        GUILayout.Label("Điều hướng",title);for(int i=12;i<14;i++)GUILayout.Label(GameplayBindings.Label(GameplayBindings.Defaults[i])+" : "+GameplayBindings.Names[i],body);GUILayout.Label("ESC : Tạm dừng / Quay lại / Đóng giao diện",body);
    }
    void Objectives(){var c=menu.GetComponent<BusinessCampaign>();if(!c)return;GUILayout.Label("Mục tiêu hiện tại",title);GUILayout.Label(Bind(!c.Data.bankFundingAccepted && c.Data.debt==0?c.Objective:c.Data.tutorial==0?"Đến máy tính, đặt đơn hàng đầu tiên.":c.Data.tutorial==1?"Nhận thùng hàng bằng {E} rồi mở bằng {F}.":c.Data.tutorial==2?"Mang thùng đã mở đến kệ và xếp hàng bằng {E}.":c.Data.tutorial==3?"Đến bảng cửa hàng và nhấn {E} để mở cửa.":"Phục vụ khách ở quầy, đóng cửa rồi kết thúc ngày."),body);GUILayout.Label($"Cấp cửa hàng: {c.Data.level} / 5\nKhách đã phục vụ: {c.Data.served}\nĐơn hàng đã đặt: {c.Data.orders}",body);}
    void Achievements(){var c=menu.GetComponent<BusinessCampaign>();if(!c)return;GUILayout.Label("Đơn hàng đầu tiên: "+(c.Data.achievements.Contains("first_order")?"ĐÃ ĐẠT":"Đặt đơn đầu tiên từ nhà cung cấp")+"\n\nLần bán đầu tiên: "+(c.Data.achievements.Contains("first_sale")?"ĐÃ ĐẠT":"Hoàn tất giao dịch đầu tiên tại quầy"),body);}
    float Slider(string label,float value,float min,float max){GUILayout.Label(label+": "+value.ToString("0.00"),body);return GUILayout.HorizontalSlider(value,min,max,GUILayout.Height(25));}
    void Settings()
    {
        var player=FindFirstObjectByType<PlayerController>();if(player){float sensitivity=Slider("Độ nhạy chuột",player.MouseSensitivity,.1f,10);player.SetMouseSensitivity(sensitivity);PlayerPrefs.SetFloat("BusinessMouse",sensitivity);}
        AudioListener.volume=Slider("Âm lượng tổng",AudioListener.volume,0,1);PlayerPrefs.SetFloat("BusinessVolume",AudioListener.volume);
        float music=Slider("Âm lượng nhạc",PlayerPrefs.GetFloat("Pause.Music",1),0,1);PlayerPrefs.SetFloat("Pause.Music",music);
        float effects=Slider("Âm lượng hiệu ứng",PlayerPrefs.GetFloat("Pause.Effects",1),0,1);PlayerPrefs.SetFloat("Pause.Effects",effects);
        GUILayout.Label("Graphics",title);GUILayout.Label("Quality preset: "+TechStoreGraphicsOptions.QualityLabel(TechStoreGraphicsOptions.Quality),body);GUILayout.BeginHorizontal();for(int q=0;q<3;q++){int preset=q;if(Btn(TechStoreGraphicsOptions.QualityLabel(preset))){TechStoreGraphicsOptions.ApplyQuality(preset);PlayerPrefs.SetInt("Pause.Quality",preset);}}GUILayout.EndHorizontal();
        GUILayout.Label("Anti-aliasing: "+TechStoreGraphicsOptions.AntiAliasingLabel(TechStoreGraphicsOptions.AntiAliasing),body);GUILayout.BeginHorizontal();for(int aa=0;aa<4;aa++){int mode=aa;if(Btn(TechStoreGraphicsOptions.AntiAliasingLabel(mode)))TechStoreGraphicsOptions.ApplyAntiAliasing(mode);}GUILayout.EndHorizontal();
        GUILayout.Label("Resolution: "+Screen.width+" × "+Screen.height,body);GUILayout.BeginHorizontal();foreach(var size in TechStoreGraphicsOptions.AvailableResolutions())if(Btn(size.x+" × "+size.y)){TechStoreGraphicsOptions.ApplyResolution(size);PlayerPrefs.SetInt("Pause.Width",size.x);PlayerPrefs.SetInt("Pause.Height",size.y);}GUILayout.EndHorizontal();
        GUILayout.Label("Display mode: "+TechStoreGraphicsOptions.DisplayModeLabel(TechStoreGraphicsOptions.DisplayMode),body);GUILayout.BeginHorizontal();for(int mode=0;mode<3;mode++){int display=mode;if(Btn(TechStoreGraphicsOptions.DisplayModeLabel(display))){TechStoreGraphicsOptions.ApplyDisplayMode(display);PlayerPrefs.SetInt("Pause.Fullscreen",display);}}GUILayout.EndHorizontal();
        GUILayout.Label("VSync: "+(TechStoreGraphicsOptions.VSync==1?"On":"Off"),body);if(Btn("Toggle VSync"))TechStoreGraphicsOptions.ApplyVSync(TechStoreGraphicsOptions.VSync==1?0:1);
        GUILayout.Label("Frame rate limit: "+TechStoreGraphicsOptions.FrameRateLabel(TechStoreGraphicsOptions.FrameRate),body);GUILayout.BeginHorizontal();for(int fps=0;fps<6;fps++){int limit=fps;if(Btn(TechStoreGraphicsOptions.FrameRateLabel(limit)))TechStoreGraphicsOptions.ApplyFrameRate(limit);}GUILayout.EndHorizontal();
        GUILayout.Label("Đổi phím điều khiển",title);
        if(rebind>=0 && Event.current.type==EventType.KeyDown){if(GameplayBindings.Rebind(GameplayBindings.Defaults[rebind],Event.current.keyCode)){message="Đã lưu phím.";rebind=-1;}else message="Phím này đã dùng hoặc không thể gán. Hãy chọn phím khác.";Event.current.Use();}
        for(int i=0;i<GameplayBindings.Defaults.Length;i++)if(Btn(GameplayBindings.Names[i]+" : "+(rebind==i?"Nhấn một phím...":GameplayBindings.Label(GameplayBindings.Defaults[i]))))rebind=i;
        if(Btn("Khôi phục mặc định")){GameplayBindings.Reset();PlayerPrefs.SetFloat("BusinessMouse",2);if(player)player.SetMouseSensitivity(2);AudioListener.volume=1;PlayerPrefs.SetFloat("BusinessVolume",1);message="Đã khôi phục điều khiển mặc định.";}
        if(GUI.changed)PlayerPrefs.Save();
    }
    static string QualityName(string value)=>value=="Very Low"?"Rất thấp":value=="Low"?"Thấp":value=="Medium"?"Trung bình":value=="High"?"Cao":value=="Very High"?"Rất cao":value=="Ultra"?"Siêu cao":value;
    static string ModeName(FullScreenMode mode)=>mode==FullScreenMode.Windowed?"Cửa sổ":mode==FullScreenMode.FullScreenWindow?"Toàn màn hình":mode==FullScreenMode.ExclusiveFullScreen?"Toàn màn hình độc quyền":mode.ToString();
    readonly System.Collections.Generic.Dictionary<AudioSource,float> sourceVolumes=new System.Collections.Generic.Dictionary<AudioSource,float>();
    float nextAudio;
    void Update(){if(Time.unscaledTime<nextAudio)return;nextAudio=Time.unscaledTime+.25f;foreach(var source in FindObjectsByType<AudioSource>(FindObjectsInactive.Include,FindObjectsSortMode.None)){if(!sourceVolumes.TryGetValue(source,out float baseline)){baseline=source.volume;sourceVolumes[source]=baseline;}bool music=source.GetComponent<MusicChannel>()!=null;source.volume=baseline*PlayerPrefs.GetFloat(music?"Pause.Music":"Pause.Effects",1);}}
    void OnDestroy(){if(menu)menu.UseCanvasMenu=false;if(background)Destroy(background);if(normalButton)Destroy(normalButton);if(hoverButton)Destroy(hoverButton);}
}
