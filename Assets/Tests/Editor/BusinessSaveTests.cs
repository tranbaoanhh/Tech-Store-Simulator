using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using TechStoreSimulator;
using UnityEngine;

public sealed class BusinessSaveTests
{
    StoreSave Valid()=>new StoreSave{version=2,money=55000000,products=new List<Product>{new Product{id="mouse",displayName="Chuột",price=200000,stock=1}},campaign=new BusinessState{started=true,debt=50000000,shipments=new List<Shipment>{new Shipment{id="box-1",orderId="order-1",productId="mouse",quantity=2,position=new Vector3(-14,.28f,-4)}}}};
    [Test] public void VersionTwoRejectsDuplicateBoxesAndInvalidLevel()
    {
        var save=Valid();Assert.DoesNotThrow(()=>SaveGameService.Validate(save));save.campaign.shipments.Add(save.campaign.shipments[0]);Assert.Throws<InvalidDataException>(()=>SaveGameService.Validate(save));save=Valid();save.campaign.level=6;Assert.Throws<InvalidDataException>(()=>SaveGameService.Validate(save));
    }
    [Test] public void VersionTwoRoundTripAndMissingFinancialFieldFailsWithoutReplacingData()
    {
        string folder=Path.Combine(Application.temporaryCachePath,"campaign-test-"+Guid.NewGuid().ToString("N"));string path=Path.Combine(folder,"save.json");
        try{var service=new SaveGameService(path);Assert.IsTrue(service.Save(Valid(),out var error),error);Assert.IsTrue(service.Load(out var restored,out error),error);Assert.AreEqual(2,restored.campaign.shipments[0].quantity);Assert.AreEqual(50000000,restored.campaign.debt);var json=File.ReadAllText(path);json=json.Replace("\"expenses\": 0,","");File.WriteAllText(path,json);Assert.IsFalse(service.Load(out var invalid,out error));Assert.IsNull(invalid);}finally{if(Directory.Exists(folder))Directory.Delete(folder,true);}
    }
    [Test] public void CapitalCreditsAndOperatingDebitsDoNotRecordSales()
    {
        var go=new GameObject("Capital wallet test");try{var manager=go.AddComponent<GameManager>();if(GameManager.Instance!=manager)typeof(GameManager).GetMethod("Awake",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(manager,null);int wallet=manager.Money;Assert.IsTrue(manager.TryCredit(50000000,"loan"));Assert.IsTrue(manager.TryDebit(5000000,"rent"));Assert.AreEqual(wallet+45000000,manager.Money);Assert.AreEqual(0,manager.Finance.Revenue);Assert.AreEqual(0,manager.Finance.CompletedSales);Assert.AreEqual(0,manager.ItemsPurchased);}finally{UnityEngine.Object.DestroyImmediate(go);}
    }
}
