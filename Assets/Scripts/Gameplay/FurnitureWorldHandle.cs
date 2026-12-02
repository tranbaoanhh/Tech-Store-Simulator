using UnityEngine;
using TechStoreSimulator;
public sealed class FurnitureWorldHandle:MonoBehaviour,IInteractable
{
    public string id;
    FurnitureShop Shop=>GameManager.Instance.GetComponent<FurnitureShop>();
    public string GetInteractionPrompt(){var r=Shop.Record(id);if(r==null)return "";if(r.status==FurnitureStatus.Delivered)return "["+GameplayBindings.Label(KeyCode.E)+"] Nhặt kiện nội thất";return "["+GameplayBindings.Label(KeyCode.E)+"] Sử dụng nội thất | "+GameplayBindings.Label(KeyCode.G)+" : Di chuyển | "+GameplayBindings.Label(KeyCode.B)+" : Nội thất đã sở hữu";}
    public void Interact(){var r=Shop.Record(id);if(r?.status==FurnitureStatus.Delivered)Shop.Pick(id);else Shop.Use(id);}
}
