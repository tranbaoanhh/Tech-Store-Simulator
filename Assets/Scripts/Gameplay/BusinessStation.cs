using UnityEngine;
using TechStoreSimulator;

public sealed class BusinessStation : MonoBehaviour,IInteractable
{
    public enum Kind{Computer,Checkout,Shelf,Box,OpenClose,Recycle,Repair,Bank}
    public Kind kind;public string productId,recordId;
    BusinessCampaign Campaign=>GameManager.Instance?GameManager.Instance.GetComponent<BusinessCampaign>():null;
    public string GetInteractionPrompt()
    {
        if (kind == Kind.Shelf && Campaign)
        {
            string prompt=Campaign.StockPrompt(productId);
            if(Campaign.ShelfQuantity(Campaign.DefaultShelfKey(productId))>0)
                prompt+=" | "+(Campaign.CanReturnFromShelf(productId,Campaign.DefaultShelfKey(productId))?"Chuột phải: trả 1 món vào thùng":"Mở thùng cùng loại, chuột phải để lấy xuống");
            return prompt;
        }
        if (kind == Kind.Box) return "["+GameplayBindings.Label(KeyCode.E)+"] Nhặt thùng hàng";
        if (kind == Kind.Checkout) return "["+GameplayBindings.Label(KeyCode.E)+"] Thanh toán | ["+GameplayBindings.Label(KeyCode.G)+"] Di chuyển quầy";
        return GameplayBindings.Label(KeyCode.E)+" : "+(kind==Kind.Bank?"Ngân hàng / Vay khởi nghiệp":kind==Kind.Computer?"Máy tính quản lý":kind==Kind.Checkout?"Quầy thanh toán":kind==Kind.Shelf?"Xếp hàng lên kệ":kind==Kind.Box?"Nhận hàng giao":kind==Kind.OpenClose?"Mở / Đóng cửa hàng":kind==Kind.Recycle?"Tái chế thùng rỗng":"Bàn bảo trì");
    }
    public void Interact()
    {
        var c=Campaign;if(!c || !c.Data.started)return;
        switch(kind){case Kind.Bank:c.UI.Show("bank");break;case Kind.Computer:c.UI.Show("overview");break;case Kind.Checkout:c.GetComponent<FurnitureShop>().UseOriginalCheckout();c.UI.Show("checkout");break;case Kind.Shelf:c.StockHeld(productId);break;case Kind.Box:c.PickBox(recordId);break;case Kind.OpenClose:c.ToggleStore();break;case Kind.Recycle:c.RecycleHeld();break;default:c.Tell("Hãy mua bàn bảo trì và dụng cụ trong Cửa hàng nội thất.");break;}
    }
}
