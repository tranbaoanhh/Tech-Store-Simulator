using UnityEngine;
using TechStoreSimulator;

public sealed class BusinessStation : MonoBehaviour,IInteractable
{
    public enum Kind{Computer,Checkout,Shelf,Box,OpenClose,Recycle,Repair,Bank}
    public Kind kind;public string productId,recordId;
    BusinessCampaign Campaign=>GameManager.Instance?GameManager.Instance.GetComponent<BusinessCampaign>():null;
    public string GetInteractionPrompt()
    {
        if (kind == Kind.Shelf && Campaign) return Campaign.StockPrompt(productId);
        if (kind == Kind.Box) return "["+GameplayBindings.Label(KeyCode.E)+"] Pick Up Box";
        return GameplayBindings.Label(KeyCode.E)+" : "+(kind==Kind.Bank?"Bank / Startup Funding":kind==Kind.Computer?"Store Computer":kind==Kind.Checkout?"Checkout":kind==Kind.Shelf?"Stock Shelf":kind==Kind.Box?"Pick Up Delivery":kind==Kind.OpenClose?"Open / Close Store":kind==Kind.Recycle?"Recycle Empty Box":"Maintenance Station");
    }
    public void Interact()
    {
        var c=Campaign;if(!c || !c.Data.started)return;
        switch(kind){case Kind.Bank:c.UI.Show("bank");break;case Kind.Computer:c.UI.Show("overview");break;case Kind.Checkout:c.GetComponent<FurnitureShop>().UseOriginalCheckout();c.UI.Show("checkout");break;case Kind.Shelf:c.StockHeld(productId);break;case Kind.Box:c.PickBox(recordId);break;case Kind.OpenClose:c.ToggleStore();break;case Kind.Recycle:c.RecycleHeld();break;default:c.Tell("Buy a maintenance desk and tools in the Furniture Shop.");break;}
    }
}
