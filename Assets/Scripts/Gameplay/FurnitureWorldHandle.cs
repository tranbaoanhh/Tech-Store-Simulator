using UnityEngine;
using TechStoreSimulator;
public sealed class FurnitureWorldHandle:MonoBehaviour,IInteractable
{
    public string id;
    FurnitureShop Shop=>GameManager.Instance.GetComponent<FurnitureShop>();
    public string GetInteractionPrompt(){var r=Shop.Record(id);return r==null?"":"["+GameplayBindings.Label(KeyCode.E)+"] "+(r.status==FurnitureStatus.Delivered?"Pick Up Furniture Box":"Use Furniture | "+GameplayBindings.Label(KeyCode.G)+" : Move | "+GameplayBindings.Label(KeyCode.B)+" : Owned Furniture");}
    public void Interact(){var r=Shop.Record(id);if(r?.status==FurnitureStatus.Delivered)Shop.Pick(id);else Shop.Use(id);}
}
