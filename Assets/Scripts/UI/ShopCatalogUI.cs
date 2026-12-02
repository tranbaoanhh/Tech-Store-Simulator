using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TechStoreSimulator
{
    public sealed partial class BusinessCampaignUI
    {
        readonly Dictionary<string,int> furnitureCart=new Dictionary<string,int>();
        string shopCategory="All";
        float shopPosition=1;
        bool submitting;
        sealed class ShopItem{public string id,title,category;public int cost,retail,sellPrice;public Sprite icon;}

        void ShopCatalog(bool furniture)
        {
            var items=furniture?campaign.balance.furniture.Where(d=>d.unlockLevel<=campaign.Data.level).Select(d=>new ShopItem{id=d.id,title=GameLanguage.FurnitureName(d.id,d.title),category=FurnitureCategory(d.kind),cost=d.price,icon=d.icon}).ToArray():
                campaign.balance.catalog.Where(p=>campaign.CanAccessProduct(p.id)).Select(p=>new ShopItem{id=p.id,title=GameLanguage.ProductName(p.id,p.title),category=GameLanguage.CategoryName(p.category),cost=campaign.MarketCost(p.id),retail=campaign.MarketReferencePrice(p.id),sellPrice=GameManager.Instance.Products.GetProduct(p.id)?.price??p.retail,icon=p.icon}).ToArray();
            var basket=furniture?furnitureCart:cart;
            Text(furniture?"FURNITURE / Design your store":"SUPPLIER / Stock your next sale",30,94,850,40,25);
            Button(furniture?"Owned Furniture":"Giấy phép",925,94,300,44,()=>Show(furniture?"owned":"licenses"));
            var categories=new[]{"Tất cả"}.Concat(items.Select(i=>i.category).Distinct()).ToArray();
            if(!categories.Contains(shopCategory))shopCategory="All";
            for(int n=0;n<categories.Length;n++){string category=categories[n];ShopButton(panel,(shopCategory==category?"> ":"")+category,30+n*169,145,160,40,()=>{shopCategory=category;shopPosition=1;Render();});}
            var visible=items.Where(i=>shopCategory=="All"||i.category==shopCategory).ToArray();
            var content=ShopScroll("Catalog grid",panel,30,200,850,620,Mathf.Max(620,((visible.Length+2)/3)*350),out var scroll);
            scroll.verticalNormalizedPosition=shopPosition;scroll.onValueChanged.AddListener(v=>shopPosition=v.y);
            for(int n=0;n<visible.Length;n++)
            {
                var item=visible[n];float x=(n%3)*280,y=(n/3)*350;
                var card=ShopRect(item.title,content,x,y,268,340,new Color(.065f,.105f,.16f));
                if(item.icon){var icon=ShopRect("Product image",card,14,10,240,95,Color.white).GetComponent<Image>();icon.sprite=item.icon;icon.preserveAspect=true;}
                ShopText(card,item.title,14,108,240,38,21);
                string amount=furniture?"Giá: "+item.cost.ToString("N0")+" VND":$"Giá nhập: {item.cost:N0} VND\nGiá tham khảo: {item.retail:N0} VND";
                ShopText(card,amount,14,147,240,32,16);
                if(!furniture)
                {
                    ShopText(card,"Giá bán của bạn (VND)",14,194,240,22,14);
                    TMP_InputField priceInput=ShopPriceInput(card,item.sellPrice.ToString(),14,217,184,38);
                    ShopButton(card,"Lưu giá",204,217,50,38,()=>
                    {
                        if(int.TryParse(priceInput.text,out int price))campaign.SetSellPrice(item.id,price);
                        else campaign.Tell("Enter a whole-number sale price.");
                        Render();
                    });
                    long margin=(long)item.sellPrice-item.cost;
                    ShopText(card,"Lãi gộp mỗi món: "+margin.ToString("+#,##0;-#,##0;0")+" VND",14,258,240,22,14);
                }
                int quantity=basket.TryGetValue(item.id,out int q)?q:0;
                float cartY=furniture?252:282;
                ShopText(card,"Trong giỏ: "+quantity+(furniture?"":" | Trên kệ: "+GameManager.Instance.Products.GetStock(item.id)),64,cartY,145,40,16);
                ShopButton(card,"-",14,cartY,42,40,()=>{if(basket.TryGetValue(item.id,out int value)){if(value<=1)basket.Remove(item.id);else basket[item.id]=value-1;}Render();});
                ShopButton(card,"+",212,cartY,42,40,()=>{basket[item.id]=Math.Min(furniture?10:50,(basket.TryGetValue(item.id,out int value)?value:0)+1);Render();});
            }
            Text("GIỎ HÀNG",910,205,310,45,26);
            var lines=items.Where(i=>basket.ContainsKey(i.id)).ToArray();
            var cartContent=ShopScroll("Cart lines",panel,910,255,310,320,Mathf.Max(320,lines.Length*90),out _);
            int line=0;foreach(var item in lines){int q=basket[item.id];ShopText(cartContent,$"{item.title} x{q}\n{(long)item.cost*q:N0} VND",6,line++*90,292,82,18);}
            long subtotal=lines.Sum(i=>(long)i.cost*basket[i.id]);int shipping=basket.Count==0?0:furniture?campaign.balance.furnitureShipping:campaign.balance.shipping;
            Text($"Items  {subtotal:N0} VND\nShipping  {shipping:N0} VND\nTOTAL  {subtotal+shipping:N0} VND\nWallet  {GameManager.Instance.Money:N0} VND",910,595,310,135,21);
            Button("Confirm Order",910,740,310,55,()=>
            {
                if(submitting||basket.Count==0){campaign.Tell("Add products to your cart first.");return;}
                submitting=true;
                try{bool ok=furniture?Furniture.BuyCart(new Dictionary<string,int>(basket)):campaign.Order(new Dictionary<string,int>(basket));if(ok)basket.Clear();}
                finally{submitting=false;}
                Render();
            });
            Button("Clear Cart",910,805,310,40,()=>{basket.Clear();Render();});
        }
        void LicensePage()
        {
            var licenses=(campaign.balance.licenses??Array.Empty<SupplierLicense>()).Where(license=>license!=null).ToArray();
            Text("Mua giấy phép để mở khóa các nhóm hàng mới. Mỗi giấy phép chỉ cần mua một lần.",30,94,850,40,21);
            Button("Quay lại nhà cung cấp",925,94,300,44,()=>Show("supplier"));
            for(int n=0;n<licenses.Length;n++)
            {
                var license=licenses[n];float x=30+(n%2)*595,y=155+(n/2)*250;
                var card=ShopRect(license.title,panel,x,y,570,225,new Color(.065f,.105f,.16f));
                ShopText(card,license.title,18,14,534,35,23);
                ShopText(card,license.description,18,57,534,58,18);
                ShopText(card,"Giá: "+license.price.ToString("N0")+" VND  •  Cấp yêu cầu: "+license.requiredLevel,18,127,534,28,18);
                if(campaign.HasLicense(license.id))ShopText(card,"ĐÃ SỞ HỮU",18,174,534,35,20);
                else if(campaign.Data.level<license.requiredLevel)ShopText(card,"Chưa đủ cấp cửa hàng",18,174,534,35,19);
                else
                {
                    ShopButton(card,"Mua giấy phép",18,171,534,42,()=>
                    {
                        campaign.PurchaseLicense(license.id);
                        Render();
                    });
                }
            }
        }
        static string FurnitureCategory(FurnitureKind kind)=>kind==FurnitureKind.Shelf||kind==FurnitureKind.Cabinet||kind==FurnitureKind.DemoTable?"Display":kind==FurnitureKind.Table||kind==FurnitureKind.Chair||kind==FurnitureKind.AssemblyTable?"Workspace":kind==FurnitureKind.Checkout||kind==FurnitureKind.Computer||kind==FurnitureKind.RepairBench||kind==FurnitureKind.Tools?"Operations":"Decor";
        static RectTransform ShopRect(string name,Transform parent,float x,float y,float w,float h,Color color)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Image));go.transform.SetParent(parent,false);var r=go.GetComponent<RectTransform>();Place(r,x,y,w,h);go.GetComponent<Image>().color=color;return r;
        }
        static void ShopText(Transform parent,string value,float x,float y,float w,float h,float size)
        {
            var go=new GameObject("Text",typeof(RectTransform),typeof(TextMeshProUGUI));go.transform.SetParent(parent,false);Place(go.GetComponent<RectTransform>(),x,y,w,h);var text=go.GetComponent<TextMeshProUGUI>();text.text=GameLanguage.Translate(value);text.fontSize=size;text.color=new Color(.9f,.96f,1);text.raycastTarget=false;text.enableAutoSizing=true;text.fontSizeMin=size-2;text.fontSizeMax=size;
        }
        static void ShopButton(Transform parent,string value,float x,float y,float w,float h,UnityEngine.Events.UnityAction action)
        {
            var rect=ShopRect(value,parent,x,y,w,h,new Color(.04f,.32f,.4f));rect.gameObject.AddComponent<Button>().onClick.AddListener(action);ShopText(rect,value,7,5,w-12,h-7,20);
        }
        static TMP_InputField ShopPriceInput(Transform parent,string value,float x,float y,float w,float h)
        {
            var go=ShopRect("Sale price input",parent,x,y,w,h,new Color(.13f,.2f,.26f));
            var input=go.gameObject.AddComponent<TMP_InputField>();
            var textObject=new GameObject("Input text",typeof(RectTransform),typeof(TextMeshProUGUI));
            textObject.transform.SetParent(go,false);
            var textRect=textObject.GetComponent<RectTransform>();textRect.anchorMin=Vector2.zero;textRect.anchorMax=Vector2.one;textRect.offsetMin=new Vector2(8,4);textRect.offsetMax=new Vector2(-8,-4);
            var text=textObject.GetComponent<TextMeshProUGUI>();text.fontSize=17;text.color=Color.white;
            input.textComponent=text;input.textViewport=textRect;input.contentType=TMP_InputField.ContentType.IntegerNumber;input.text=value;
            return input;
        }
        static RectTransform ShopScroll(string name,Transform parent,float x,float y,float w,float h,float contentHeight,out ScrollRect scroll)
        {
            var viewport=ShopRect(name,parent,x,y,w,h,new Color(.025f,.045f,.075f));viewport.gameObject.AddComponent<RectMask2D>();scroll=viewport.gameObject.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=35;scroll.viewport=viewport;
            var go=new GameObject("Scrollable content",typeof(RectTransform));go.transform.SetParent(viewport,false);var content=go.GetComponent<RectTransform>();Place(content,0,0,w,contentHeight);scroll.content=content;
            if(contentHeight>h+1){var track=ShopRect("Scroll bar",viewport,w-12,0,10,h,new Color(.05f,.12f,.18f));var thumb=ShopRect("Scroll thumb",track,0,0,10,40,new Color(.1f,.7f,.8f));
            var bar=track.gameObject.AddComponent<Scrollbar>();bar.handleRect=thumb;bar.targetGraphic=thumb.GetComponent<Image>();bar.direction=Scrollbar.Direction.BottomToTop;scroll.verticalScrollbar=bar;scroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.AutoHide;}
            return content;
        }
    }
}
