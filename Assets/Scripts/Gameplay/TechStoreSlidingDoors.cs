using UnityEngine;

// Proximity animation shares existing player/NPC positions and introduces no gameplay service.
public sealed class TechStoreSlidingDoors : MonoBehaviour
{
    public Transform left,right;
    public int requiredStoreLevel;
    Vector3 leftClosed,rightClosed;
    Transform player;
    Collider leftCollider,rightCollider;
    float amount;
    void Awake(){leftClosed=left.position;rightClosed=right.position;leftCollider=left.GetComponent<Collider>();rightCollider=right.GetComponent<Collider>();}
    void Update()
    {
        bool near=false;
        if(!player){var controller=FindFirstObjectByType<TechStoreSimulator.PlayerController>();if(controller)player=controller.transform;}
        if(player)near=Vector2.Distance(new Vector2(player.position.x,player.position.z),new Vector2(transform.position.x,transform.position.z))<3;
        var campaign=TechStoreSimulator.GameManager.Instance?TechStoreSimulator.GameManager.Instance.GetComponent<TechStoreSimulator.BusinessCampaign>():null;
        if(!near)foreach(var customer in FindObjectsByType<TechStoreSimulator.CustomerAI>(FindObjectsSortMode.None))if(Vector2.Distance(new Vector2(customer.transform.position.x,customer.transform.position.z),new Vector2(transform.position.x,transform.position.z))<2.5f){near=true;break;}
        if(campaign && campaign.Data.started && campaign.Data.level<requiredStoreLevel)near=false;
        amount=Mathf.MoveTowards(amount,near?1:0,Time.deltaTime*1.7f);
        left.position=leftClosed+Vector3.left*amount*1.8f;right.position=rightClosed+Vector3.right*amount*1.8f;
        leftCollider.enabled=amount<.7f;rightCollider.enabled=amount<.7f;
    }
}
