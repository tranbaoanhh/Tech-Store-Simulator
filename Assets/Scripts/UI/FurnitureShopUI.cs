using System.Linq;
using UnityEngine;
using UnityEngine.UI;
namespace TechStoreSimulator
{
    public sealed partial class BusinessCampaignUI
    {
        int furniturePage;
        FurnitureShop Furniture=>GetComponent<FurnitureShop>();
        void FurniturePage()
        {
            if(page=="furniture"){ShopCatalog(true);return;}
            Text($"FURNITURE SHOP • Wallet {GameManager.Instance.Money:N0} VND\nAssets {Furniture.AssetValue:N0} • Spent {campaign.Data.furnitureSpent:N0} • Resale {campaign.Data.furnitureResale:N0}\nComfort +{Furniture.Comfort} (maximum {campaign.balance.maximumComfort}) • Reputation {Furniture.Reputation}/100",35,92,1180,125,24);
            Button("Catalog",35,225,350,52,()=>{furniturePage=0;Show("furniture");});Button("Owned Furniture",440,225,350,52,()=>{furniturePage=0;Show("owned");});Button("Store Management",845,225,350,52,()=>Show("overview"));
            int count=0;
            if(page=="furniture"){
                count=campaign.balance.furniture.Length;furniturePage=Mathf.Clamp(furniturePage,0,Mathf.Max(0,(count-1)/3));int row=0;
                foreach(var d in campaign.balance.furniture.Skip(furniturePage*3).Take(3)){
                    float y=295+row++*156;
                    if(d.icon){var image=new GameObject("Furniture image "+d.id,typeof(RectTransform),typeof(Image));image.transform.SetParent(panel,false);Place(image.GetComponent<RectTransform>(),35,y,130,110);image.GetComponent<Image>().sprite=d.icon;image.GetComponent<Image>().preserveAspect=true;}
                    Text($"{d.title} • {d.price:N0} VND • Level {d.unlockLevel}\n{d.size.x:0.##} × {d.size.z:0.##} × {d.size.y:0.##} m • {d.purpose}\nResale {campaign.balance.furnitureResalePercent}% original price • Shipping {campaign.balance.furnitureShipping:N0}",190,y,760,132,22);
                    bool unlocked=d.unlockLevel<=campaign.Data.level;Button(unlocked?"Buy":"Locked",975,y+20,240,60,()=>{if(!Furniture.Buy(d.id))campaign.Tell("Cannot buy: check cash, required store level and delivery space.");Render();});
                }
            }else{
                var owned=Furniture.Records.Where(r=>r.status!=FurnitureStatus.Sold&&(page!="maintenance"||r.status==FurnitureStatus.Placed)).ToList();count=owned.Count;furniturePage=Mathf.Clamp(furniturePage,0,Mathf.Max(0,(count-1)/3));int row=0;
                foreach(var r in owned.Skip(furniturePage*3).Take(3)){
                    var d=Furniture.Definition(r.definitionId);float y=295+row++*156;
                    Text($"{d.title} • #{r.id.Substring(0,6)} • {StateName(r.status)}\nCondition {r.condition}% • Resale {r.resale:N0} VND"+(r.repairDue>0?" • Under maintenance":""),35,y,1170,68,23);
                    string id=r.id;
                    if(page=="maintenance")Button("Maintain (stand near maintenance desk)",35,y+75,710,50,()=>{if(!Furniture.Maintain(id))campaign.Tell("Requires a placed maintenance desk, cash and a worn item.");Render();});
                    else if(r.status==FurnitureStatus.Stored||r.status==FurnitureStatus.Placed){Button(r.status==FurnitureStatus.Stored?"Install":"Move / Rotate",35,y+75,350,50,()=>{if(!Furniture.BeginBuild(id))campaign.Tell("Close the store, wait for customers to leave and put down held boxes first.");});if(r.status==FurnitureStatus.Placed)Button("Return to Storage",435,y+75,350,50,()=>{if(!Furniture.Store(id))campaign.Tell("Cannot store the active checkout or an item under maintenance.");Render();});Button("Resale "+r.resale.ToString("N0"),835,y+75,350,50,()=>ConfirmFurnitureSale(id));}
                    else Text("Collect the package at the delivery area, carry it inside and unpack it. See Controls for current keys.",35,y+75,1170,55,22);
                }
                if(count==0)Text("No furniture owned. Buy items through the computer and collect the delivery.",35,320,1170,95,26);
            }
            Button("← Previous",35,780,350,52,()=>{furniturePage=Mathf.Max(0,furniturePage-1);Render();});Text($"Page {furniturePage+1}/{Mathf.Max(1,(count+2)/3)}",450,790,300,45,23);Button("Next →",845,780,350,52,()=>{furniturePage=Mathf.Min(Mathf.Max(0,(count-1)/3),furniturePage+1);Render();});
        }
        void ConfirmFurnitureSale(string id){var r=Furniture.Record(id);if(r==null)return;campaign.Tell("Confirm sale: "+Furniture.Definition(r.definitionId).title+" price "+r.resale.ToString("N0")+" VND. Use the confirmation button below.");Render();Button("CONFIRM SALE",440,780,350,52,()=>{if(!Furniture.Sell(id))campaign.Tell("Close the store, wait for customers and switch the active checkout first.");Render();});}
        static string StateName(FurnitureStatus s)=>s==FurnitureStatus.Shipping?"Shipping":s==FurnitureStatus.Delivered?"Delivered package":s==FurnitureStatus.Stored?"Stored":"Placed";
    }
}
