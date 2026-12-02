using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using TechStoreSimulator;

[Serializable]
public struct StoreMapRegion
{
    public Vector2 center,size;
    public Color color;
}

// Full Map uses a live orthographic district camera with navigation markers. No permanent HUD map.
public sealed class TechStoreMiniMap : MonoBehaviour
{
    public StoreMapRegion[] regions=Array.Empty<StoreMapRegion>();
    public Vector2 worldCenter=new Vector2(0,-10),worldSize=new Vector2(120,100);
    public Vector3 storePoint=new Vector3(-8,0,5),entryPoint=new Vector3(0,0,-9.8f),warehousePoint=new Vector3(0,0,15),checkoutPoint=new Vector3(0,0,2.2f),labPoint=new Vector3(0,0,-2.5f);
    public string labLabel="P",legend="T CỬA HÀNG   E LỐI VÀO   W KHO HÀNG   $ QUẦY THU NGÂN   P KHU LẮP PC";
    public bool Expanded { get; private set; }
    public Vector2 PlayerPosition { get; private set; }
    public float PlayerYaw { get; private set; }
    public Vector2 WorldToNormalized(Vector3 p)=>new Vector2((p.x-worldCenter.x)/worldSize.x+.5f,(p.z-worldCenter.y)/worldSize.y+.5f);
    Transform player;
    GameObject panel;
    RectTransform frame;
    StoreMapGraphic graphic;
    TMP_Text footer;
    Texture2D cornerTexture;
    Camera mapCamera; RenderTexture mapTexture; RawImage terrain;
    Sprite cornerSprite;
    IEnumerator Start()
    {
        yield return null;
        var controller=FindFirstObjectByType<PlayerController>();if(!controller)yield break;player=controller.transform;
        var canvasObject=new GameObject("MiniMapCanvas",typeof(Canvas),typeof(CanvasScaler));canvasObject.transform.SetParent(transform,false);
        var canvas=canvasObject.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=20;
        var scaler=canvasObject.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
        panel=new GameObject("District map panel",typeof(RectTransform),typeof(Image));panel.transform.SetParent(canvasObject.transform,false);frame=panel.GetComponent<RectTransform>();
        panel.GetComponent<Image>().color=new Color(.04f,.075f,.11f,.96f);panel.GetComponent<Image>().raycastTarget=false;
        cornerTexture=new Texture2D(32,32,TextureFormat.RGBA32,false);
        for(int y=0;y<32;y++)for(int x=0;x<32;x++){float dx=Mathf.Max(8-x,0,x-23),dy=Mathf.Max(8-y,0,y-23);cornerTexture.SetPixel(x,y,new Color(1,1,1,dx*dx+dy*dy<=64?1:0));}cornerTexture.Apply();
        cornerSprite=Sprite.Create(cornerTexture,new Rect(0,0,32,32),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(9,9,9,9));panel.GetComponent<Image>().sprite=cornerSprite;panel.GetComponent<Image>().type=Image.Type.Sliced;
        var go=new GameObject("Live district map",typeof(RectTransform),typeof(StoreMapGraphic));go.transform.SetParent(panel.transform,false);
        var rect=go.GetComponent<RectTransform>();rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=new Vector2(12,48);rect.offsetMax=new Vector2(-12,-40);
        graphic=go.GetComponent<StoreMapGraphic>();graphic.map=this;graphic.raycastTarget=false;
        var terrainObject=new GameObject("Actual district view",typeof(RectTransform),typeof(RawImage));terrainObject.transform.SetParent(panel.transform,false);terrainObject.transform.SetSiblingIndex(go.transform.GetSiblingIndex());terrain=terrainObject.GetComponent<RawImage>();terrain.raycastTarget=false;var tr=terrain.rectTransform;tr.anchorMin=Vector2.zero;tr.anchorMax=Vector2.one;tr.offsetMin=new Vector2(12,48);tr.offsetMax=new Vector2(-12,-40);
        mapTexture=new RenderTexture(1024,1024,24);mapTexture.Create();terrain.texture=mapTexture;
        var cameraObject=new GameObject("Full Map world camera",typeof(Camera));cameraObject.transform.SetParent(transform,false);mapCamera=cameraObject.GetComponent<Camera>();mapCamera.enabled=false;mapCamera.orthographic=true;mapCamera.orthographicSize=worldSize.y*.5f;mapCamera.aspect=worldSize.x/worldSize.y;mapCamera.transform.SetPositionAndRotation(new Vector3(worldCenter.x,110,worldCenter.y),Quaternion.Euler(90,0,0));mapCamera.nearClipPlane=.1f;mapCamera.farClipPlane=180;mapCamera.clearFlags=CameraClearFlags.SolidColor;mapCamera.backgroundColor=new Color(.04f,.07f,.1f);mapCamera.targetTexture=mapTexture;
        graphic.transform.SetAsLastSibling();
        foreach(var marker in new[]{("T",storePoint),("E",entryPoint),("W",warehousePoint),("$",checkoutPoint),(labLabel,labPoint)})
        {
            var labelObject=new GameObject("Map marker "+marker.Item1,typeof(RectTransform),typeof(TextMeshProUGUI));labelObject.transform.SetParent(go.transform,false);
            var r=labelObject.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=WorldToNormalized(marker.Item2);r.anchoredPosition=new Vector2(11,0);r.sizeDelta=new Vector2(18,18);
            var text=labelObject.GetComponent<TextMeshProUGUI>();text.text=marker.Item1;text.fontSize=14;text.color=Color.white;text.raycastTarget=false;
        }
        Text("HƯỚNG BẮC / KHU VỰC",new Vector2(14,-10),new Vector2(270,26),18,TextAlignmentOptions.Left);
        footer=Text("M  /  MỞ BẢN ĐỒ",new Vector2(14,12),new Vector2(270,25),16,TextAlignmentOptions.Left,true);
        SetExpanded(false);
    }
    TMP_Text Text(string value,Vector2 position,Vector2 size,float font,TextAlignmentOptions alignment,bool bottom=false)
    {
        var go=new GameObject(value,typeof(RectTransform),typeof(TextMeshProUGUI));go.transform.SetParent(panel.transform,false);
        var r=go.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(0,bottom?0:1);r.pivot=new Vector2(0,bottom?0:1);r.anchoredPosition=position;r.sizeDelta=size;
        var text=go.GetComponent<TextMeshProUGUI>();text.text=value;text.fontSize=font;text.color=new Color(.8f,.94f,.97f);text.alignment=alignment;text.raycastTarget=false;return text;
    }
    public void ToggleMap()=>SetExpanded(!Expanded);
    public void SetExpanded(bool expanded)
    {
        Expanded=expanded;StoreUIInput.RefreshCursor();if(!frame)return;
        panel.SetActive(expanded);if(mapCamera)mapCamera.enabled=expanded;
        frame.anchorMin=frame.anchorMax=expanded?new Vector2(.5f,.5f):Vector2.one;frame.pivot=expanded?new Vector2(.5f,.5f):Vector2.one;
        frame.anchoredPosition=expanded?Vector2.zero:new Vector2(-24,-22);frame.sizeDelta=expanded?new Vector2(960,860):new Vector2(320,315);
        footer.text=GameplayBindings.Label(KeyCode.M)+" / ĐÓNG BẢN ĐỒ    |    T CỬA HÀNG   E LỐI VÀO   W GIAO HÀNG   $ QUẦY";
        footer.rectTransform.sizeDelta=new Vector2(expanded?930:294,25);footer.fontSize=expanded?19:16;
        if(graphic)graphic.SetVerticesDirty();
        if(graphic)foreach(var t in graphic.GetComponentsInChildren<TextMeshProUGUI>(true))t.gameObject.SetActive(expanded);
    }
    void OnDestroy(){if(mapTexture){mapTexture.Release();Destroy(mapTexture);}if(cornerSprite)Destroy(cornerSprite);if(cornerTexture)Destroy(cornerTexture);}
    void LateUpdate()
    {
        if(!panel || !player)return;
        var campaign=GameManager.Instance?GameManager.Instance.GetComponent<BusinessCampaign>():null;
        bool visible=!MainMenuUI.IsOpen && Time.timeScale>0 && !(campaign && campaign.UIOpen);panel.SetActive(visible && Expanded);
        if(!visible){if(Expanded)SetExpanded(false);return;}
        if(GameplayBindings.Down(KeyCode.M))ToggleMap();
        var p=WorldToNormalized(player.position);float yaw=player.eulerAngles.y;
        if((p-PlayerPosition).sqrMagnitude>.0000001f || Mathf.Abs(yaw-PlayerYaw)>.1f){PlayerPosition=p;PlayerYaw=yaw;graphic.SetVerticesDirty();}
    }
}

public sealed class StoreMapGraphic : MaskableGraphic
{
    public TechStoreMiniMap map;
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();if(!map)return;var r=rectTransform.rect;
        foreach(var region in Array.Empty<StoreMapRegion>())
        {
            var p=new Vector2((region.center.x-map.worldCenter.x)/map.worldSize.x+.5f,(region.center.y-map.worldCenter.y)/map.worldSize.y+.5f);
            var size=new Vector2(region.size.x/map.worldSize.x*r.width,region.size.y/map.worldSize.y*r.height);
            Quad(vh,new Vector2(r.xMin+p.x*r.width,r.yMin+p.y*r.height),size,region.color);
        }
        Marker(vh,r,map.storePoint,new Color(.13f,.8f,.82f),map.Expanded?13:7);
        Marker(vh,r,map.entryPoint,Color.white,map.Expanded?11:6);
        Marker(vh,r,map.warehousePoint,new Color(1,.7f,.3f),map.Expanded?11:6);
        Marker(vh,r,map.checkoutPoint,new Color(.3f,1,.45f),map.Expanded?11:6);
        Marker(vh,r,map.labPoint,new Color(.6f,.5f,1),map.Expanded?11:6);
        Vector2 center=new Vector2(r.xMin+map.PlayerPosition.x*r.width,r.yMin+map.PlayerPosition.y*r.height);
        float a=-map.PlayerYaw*Mathf.Deg2Rad;Vector2 up=new Vector2(-Mathf.Sin(a),Mathf.Cos(a));Vector2 right=new Vector2(up.y,-up.x);
        int n=vh.currentVertCount;float radius=map.Expanded?12:8;
        vh.AddVert(center+up*radius,Color.white,Vector2.zero);vh.AddVert(center-up*radius*.7f-right*radius*.65f,Color.white,Vector2.zero);vh.AddVert(center-up*radius*.7f+right*radius*.65f,Color.white,Vector2.zero);vh.AddTriangle(n,n+1,n+2);
    }
    void Marker(VertexHelper vh,Rect r,Vector3 p,Color c,float size){var n=map.WorldToNormalized(p);Quad(vh,new Vector2(r.xMin+n.x*r.width,r.yMin+n.y*r.height),Vector2.one*size,c);}
    static void Quad(VertexHelper vh,Vector2 center,Vector2 size,Color color)
    {
        int n=vh.currentVertCount;Vector2 min=center-size*.5f,max=center+size*.5f;
        vh.AddVert(new Vector2(min.x,min.y),color,Vector2.zero);vh.AddVert(new Vector2(min.x,max.y),color,Vector2.zero);vh.AddVert(new Vector2(max.x,max.y),color,Vector2.zero);vh.AddVert(new Vector2(max.x,min.y),color,Vector2.zero);vh.AddTriangle(n,n+1,n+2);vh.AddTriangle(n,n+2,n+3);
    }
}
