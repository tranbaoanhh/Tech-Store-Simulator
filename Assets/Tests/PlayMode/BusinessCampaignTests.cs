using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace TechStoreSimulator.Tests
{
    public sealed partial class BusinessCampaignTests
    {
        Component campaign,manager;Type campaignType,managerType;object balance;float oldDelivery,oldInterval;
        object Get(object obj,string field)=>obj.GetType().GetField(field).GetValue(obj);
        object State=>campaignType.GetProperty("Data").GetValue(campaign);
        object Call(object obj,string method,params object[] args)=>obj.GetType().GetMethod(method).Invoke(obj,args);
        int Money=>(int)managerType.GetProperty("Money").GetValue(manager);
        int Stock(string id)=>(int)Call(managerType.GetProperty("Products").GetValue(manager),"GetStock",id);
        [UnitySetUp] public IEnumerator Setup()
        {
            yield return SceneManager.LoadSceneAsync("TechStore",LoadSceneMode.Single);for(int i=0;i<6;i++)yield return null;
            campaignType=Type.GetType("TechStoreSimulator.BusinessCampaign, Assembly-CSharp",true);managerType=Type.GetType("TechStoreSimulator.GameManager, Assembly-CSharp",true);manager=(Component)managerType.GetProperty("Instance").GetValue(null);campaign=manager.GetComponent(campaignType);
            balance=Get(campaign,"balance");oldDelivery=(float)Get(balance,"deliverySeconds");oldInterval=(float)Get(balance,"customerInterval");balance.GetType().GetField("deliverySeconds").SetValue(balance,.1f);balance.GetType().GetField("customerInterval").SetValue(balance,100f);
            var menu=manager.GetComponent(Type.GetType("TechStoreSimulator.MainMenuUI, Assembly-CSharp",true));Call(menu,"BeginAcceptedCampaign");yield return null;
            Assert.AreEqual((int)Get(balance,"savings"),Money,"Starting must not automatically borrow or pay rent");
            Assert.AreEqual(0,Get(State,"debt"));
            var stationType=Type.GetType("BusinessStation, Assembly-CSharp",true);
            Component bank=null;foreach(Component station in UnityEngine.Object.FindObjectsByType(stationType,FindObjectsSortMode.None))if(Get(station,"kind").ToString()=="Bank")bank=station;
            Assert.IsNotNull(bank);
            var player=(Component)UnityEngine.Object.FindFirstObjectByType(Type.GetType("TechStoreSimulator.PlayerController, Assembly-CSharp",true));
            var body=player.GetComponent<CharacterController>();body.enabled=false;player.transform.position=bank.transform.position+Vector3.back*2;body.enabled=true;
            Assert.IsTrue((bool)Call(campaign,"AcceptBankFunding"));
        }
        [UnityTest] public IEnumerator LoanDeliveryStockingAndManualCheckoutConserveGoodsAndMoney()
        {
            Assert.AreEqual(55000000,Money);Assert.AreEqual(50000000,Get(State,"debt"));Assert.AreEqual(1,Get(State,"level"));Assert.AreEqual(0,Stock("mouse"));
            Assert.IsFalse(GameObject.Find("Left sliding glass").GetComponent<Collider>().enabled==false,"Large showroom remains locked");
            Assert.IsTrue((bool)Call(campaign,"Order",new Dictionary<string,int>{{"mouse",2}}));Assert.AreEqual(54670000,Money);Assert.AreEqual(0,Stock("mouse"));
            yield return new WaitForSeconds(.2f);var shipments=(IList)Get(State,"shipments");var shipment=shipments[0];string id=(string)Get(shipment,"id");
            Assert.IsTrue((bool)Get(shipment,"arrived"));Assert.IsTrue((bool)Call(campaign,"PickBox",id));Assert.IsFalse((bool)Call(campaign,"PickBox",id));Assert.IsTrue((bool)Call(campaign,"OpenHeld"));Assert.IsFalse((bool)Call(campaign,"StockHeld","ssd"));
            Assert.IsTrue((bool)Call(campaign,"StockHeld","mouse"));Assert.IsTrue((bool)Call(campaign,"StockHeld","mouse"));Assert.IsFalse((bool)Call(campaign,"StockHeld","mouse"));Assert.AreEqual(2,Stock("mouse"));Assert.AreEqual(0,Get(shipment,"quantity"));
            var owner=new GameObject("Manual checkout test customer");owner.transform.position=(Vector3)Get(campaign,"checkoutPoint")+Vector3.up;
            var ai=owner.AddComponent(Type.GetType("TechStoreSimulator.CustomerAI, Assembly-CSharp",true));var ticket=Call(campaign,"Enqueue",ai,"mouse",1000000);
            Assert.IsNotNull(ticket);Assert.IsFalse((bool)Call(campaign,"Pay",0));Assert.AreEqual(54670000,Money);Assert.IsTrue((bool)Call(campaign,"Scan"));Assert.IsTrue((bool)Call(campaign,"Receive"));Assert.IsFalse((bool)Call(campaign,"Pay",1));Assert.IsTrue((bool)Call(campaign,"Pay",0));Assert.IsFalse((bool)Call(campaign,"Pay",0));
            Assert.AreEqual(54870000,Money);Assert.AreEqual(1,Stock("mouse"));Assert.AreEqual(1,Get(State,"served"));Assert.AreEqual(140000L,Get(State,"costOfGoods"));
            UnityEngine.Object.Destroy(owner);Assert.IsTrue((bool)Call(campaign,"RecycleHeld"));Assert.AreEqual(0,shipments.Count);yield return null;
        }
        [UnityTest] public IEnumerator StreetCustomerWaitsForRealCashierBeforeAnyIncome()
        {
            Assert.IsTrue((bool)Call(campaign,"Order",new Dictionary<string,int>{{"mouse",1}}));yield return new WaitForSeconds(.2f);
            var shipments=(IList)Get(State,"shipments");Call(campaign,"PickBox",Get(shipments[0],"id"));Call(campaign,"OpenHeld");Call(campaign,"StockHeld","mouse");
            int before=Money;Call(campaign,"ToggleStore");((Behaviour)campaign).enabled=false;
            var npc=GameObject.CreatePrimitive(PrimitiveType.Capsule);npc.name="Street checkout integration customer";npc.transform.position=(Vector3)Get(campaign,"exitPoint")+Vector3.up;var customer=npc.AddComponent(Type.GetType("TechStoreSimulator.CustomerAI, Assembly-CSharp",true));foreach(string field in new[]{"minBudget","maxBudget"})customer.GetType().GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(customer,1000000);
            object ticket=null;float elapsed=0;
            while(elapsed<45){ticket=campaignType.GetProperty("Front").GetValue(campaign);if(ticket!=null && (bool)Call(campaign,"AtCounter",ticket))break;elapsed+=Time.deltaTime;yield return null;}
            Assert.IsNotNull(ticket,"No street customer arrived at checkout");Assert.IsTrue((bool)Call(campaign,"AtCounter",ticket));Call(campaign,"ToggleStore");yield return new WaitForSeconds(.5f);Assert.AreEqual(before,Money,"Money must not rise while player is idle");
            Assert.IsTrue((bool)Call(campaign,"Scan"));Assert.IsTrue((bool)Call(campaign,"Receive"));Assert.IsTrue((bool)Call(campaign,"Pay",0));Assert.AreEqual(before+200000,Money);Assert.AreEqual(0,Stock("mouse"));
            elapsed=0;while(UnityEngine.Object.FindObjectsByType(Type.GetType("TechStoreSimulator.CustomerAI, Assembly-CSharp",true),FindObjectsSortMode.None).Length>0 && elapsed<30){elapsed+=Time.deltaTime;yield return null;}
            Assert.AreEqual(0,UnityEngine.Object.FindObjectsByType(Type.GetType("TechStoreSimulator.CustomerAI, Assembly-CSharp",true),FindObjectsSortMode.None).Length,"Customer must leave through the street exit");
        }
        [UnityTest] public IEnumerator CampaignSnapshotRestoresBoxesWithoutDuplicatingStock()
        {
            Call(campaign,"Order",new Dictionary<string,int>{{"keyboard",3}});yield return new WaitForSeconds(.2f);
            var shipments=(IList)Get(State,"shipments");string id=(string)Get(shipments[0],"id");Call(campaign,"PickBox",id);Call(campaign,"OpenHeld");Call(campaign,"StockHeld","keyboard");var snapshot=Call(manager,"Capture");
            Call(campaign,"StockHeld","keyboard");Assert.AreEqual(2,Stock("keyboard"));Call(manager,"Restore",snapshot);yield return null;Assert.AreEqual(1,Stock("keyboard"));
            var restored=(IList)Get(State,"shipments");Assert.AreEqual(1,restored.Count);Assert.AreEqual(id,Get(restored[0],"id"));Assert.AreEqual(2,Get(restored[0],"quantity"));Assert.AreEqual(3,Get(snapshot,"version"));
            var validate=Type.GetType("TechStoreSimulator.SaveGameService, Assembly-CSharp",true).GetMethod("Validate");Assert.DoesNotThrow(()=>validate.Invoke(null,new[]{snapshot}));
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            if(balance!=null){balance.GetType().GetField("deliverySeconds").SetValue(balance,oldDelivery);balance.GetType().GetField("customerInterval").SetValue(balance,oldInterval);}
            if(manager)UnityEngine.Object.Destroy(manager.gameObject);yield return null;Time.timeScale=1;var empty=SceneManager.CreateScene("BusinessCleanup");SceneManager.SetActiveScene(empty);var scene=SceneManager.GetSceneByName("TechStore");if(scene.isLoaded)yield return SceneManager.UnloadSceneAsync(scene);
        }
    }
}
