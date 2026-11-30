using UnityEngine;
using TechStoreSimulator;

public sealed class BusinessStation : MonoBehaviour,IInteractable
{
    public enum Kind{Computer,Checkout,Shelf,Box,OpenClose,Recycle,Repair}
    public Kind kind;public string productId,recordId;
    BusinessCampaign Campaign=>GameManager.Instance?GameManager.Instance.GetComponent<BusinessCampaign>():null;
    public string GetInteractionPrompt()
    {
        if(kind==Kind.Box && Campaign){var box=Campaign.Data.shipments.Find(s=>s.id==recordId);if(box!=null)return "E — "+Campaign.Offer(box.productId)?.title+" × "+box.quantity+" • Thùng "+recordId.Substring(0,6);}
        return kind==Kind.Computer?"E — Máy tính quản lý":kind==Kind.Checkout?"E — Phục vụ thanh toán":kind==Kind.Shelf?"E — Xếp hàng lên kệ":kind==Kind.Box?"E — Nhấc thùng hàng":kind==Kind.OpenClose?"E — Mở / đóng cửa hàng":kind==Kind.Recycle?"E — Thu gom thùng rỗng":"E — Bàn sửa chữa";
    }
    public void Interact()
    {
        var c=Campaign;if(!c || !c.Data.started)return;
        switch(kind){case Kind.Computer:c.UI.Show("supplier");break;case Kind.Checkout:c.UI.Show("checkout");break;case Kind.Shelf:c.StockHeld(productId);break;case Kind.Box:c.PickBox(recordId);break;case Kind.OpenClose:c.ToggleStore();break;case Kind.Recycle:c.RecycleHeld();break;default:c.Tell("Bàn sửa chữa dành cho giai đoạn gameplay tiếp theo; chưa có thao tác sửa chữa.");break;}
    }
}
