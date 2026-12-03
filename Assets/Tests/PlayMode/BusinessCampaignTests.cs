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
        void Set(object obj,string field,object value)=>obj.GetType().GetField(field).SetValue(obj,value);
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
            Assert.IsTrue((bool)Get(shipment,"arrived"));            Assert.IsTrue((bool)Call(campaign,"PickBox",id));Assert.IsFalse((bool)Call(campaign,"PickBox",id));Assert.IsTrue((bool)Call(campaign,"OpenHeld"));
            var box=GameObject.Find("Delivery Box "+id);Assert.IsNotNull(box);
            var productPreview=box.transform.Find("Box Contents/Box Product Preview");
            Assert.IsNotNull(productPreview);Assert.IsTrue(productPreview.gameObject.activeSelf,"Opening a delivery box should show its products.");
            Assert.IsFalse((bool)Call(campaign,"StockHeld","ssd"));
            Assert.IsTrue((bool)Call(campaign,"StockHeld","mouse"));Assert.IsTrue(productPreview.gameObject.activeSelf);
            Assert.IsTrue((bool)Call(campaign,"StockHeld","mouse"));Assert.IsFalse(productPreview.gameObject.activeSelf,"The open box should look empty after its final item is stocked.");
            Assert.IsFalse((bool)Call(campaign,"StockHeld","mouse"));Assert.AreEqual(2,Stock("mouse"));Assert.AreEqual(0,Get(shipment,"quantity"));
            var owner=new GameObject("Manual checkout test customer");owner.transform.position=(Vector3)Get(campaign,"checkoutPoint")+Vector3.up;
            var ai=owner.AddComponent(Type.GetType("TechStoreSimulator.CustomerAI, Assembly-CSharp",true));var ticket=Call(campaign,"Enqueue",ai,"mouse",1000000);
            Assert.IsNotNull(ticket);Assert.IsFalse((bool)Call(campaign,"Pay",0));Assert.AreEqual(54670000,Money);Assert.IsTrue((bool)Call(campaign,"Scan"));Assert.IsTrue((bool)Call(campaign,"Receive"));Set(ticket,"card",true);
            Assert.IsFalse((bool)Call(campaign,"PayCard",199999));Assert.IsFalse((bool)Call(campaign,"PayCard",200001));Assert.IsFalse((bool)Call(campaign,"Pay",0));Assert.AreEqual(54670000,Money);
            Assert.IsTrue((bool)Call(campaign,"PayCard",200000));Assert.IsFalse((bool)Call(campaign,"PayCard",200000));
            Assert.AreEqual(54870000,Money);Assert.AreEqual(1,Stock("mouse"));Assert.AreEqual(1,Get(State,"served"));Assert.AreEqual(140000L,Get(State,"costOfGoods"));Assert.AreEqual(140000L,Get(State,"dayCostOfGoods"));
            UnityEngine.Object.Destroy(owner);Assert.IsTrue((bool)Call(campaign,"RecycleHeld"));Assert.AreEqual(0,shipments.Count);yield return null;
        }
        [UnityTest] public IEnumerator EndDayItemizesCostsAndChargesRentAfterThirtyDays()
        {
            var menu=manager.GetComponent(Type.GetType("TechStoreSimulator.MainMenuUI, Assembly-CSharp",true));
            var savesField=menu.GetType().GetField("saves",BindingFlags.Instance|BindingFlags.NonPublic);
            var oldSaves=savesField.GetValue(menu);
            var serviceType=Type.GetType("TechStoreSimulator.SaveGameService, Assembly-CSharp",true);
            string path=System.IO.Path.Combine(Application.temporaryCachePath,"rent-cycle-"+Guid.NewGuid()+".json");
            savesField.SetValue(menu,Activator.CreateInstance(serviceType,new object[]{path}));
            long electricity=Math.Max(0,(int)Get(balance,"operatingCost"));
            long rent=Math.Max(0,(int)Get(balance,"monthlyRent"));
            long wages=Math.Max(0,(int)Get(balance,"cashierDailyWage"));
            try
            {
                Set(State,"dayCost",Convert.ToInt64(Get(State,"costOfGoods"))+Convert.ToInt64(Get(State,"expenses")));
                Set(State,"dayRentCost",0L);
                Set(State,"rentDaysRemaining",30);
                Set(State,"cashierHired",true);
                int before=Money;
                Assert.IsTrue((bool)Call(campaign,"EndDay"));
                Assert.AreEqual(before-electricity-wages,Money,"The prepaid first month should not be charged again on day one.");
                Assert.AreEqual(29,Get(State,"rentDaysRemaining"));
                string firstSummary=(string)Get(State,"lastSummary");
                StringAssert.Contains("Thuê mặt bằng: 0 VND",firstSummary);
                StringAssert.Contains("Điện / vận hành: "+electricity.ToString("N0")+" VND",firstSummary);
                StringAssert.Contains("Lương thu ngân: "+wages.ToString("N0")+" VND",firstSummary);

                Set(State,"dayCost",Convert.ToInt64(Get(State,"costOfGoods"))+Convert.ToInt64(Get(State,"expenses")));
                Set(State,"dayRentCost",0L);
                Set(State,"rentDaysRemaining",1);
                before=Money;
                Assert.IsTrue((bool)Call(campaign,"EndDay"));
                Assert.AreEqual(before-rent-electricity-wages,Money);
                Assert.AreEqual(30,Get(State,"rentDaysRemaining"));
                string recurringSummary=(string)Get(State,"lastSummary");
                StringAssert.Contains("Thuê mặt bằng: "+rent.ToString("N0")+" VND",recurringSummary);
                StringAssert.Contains("Điện / vận hành: "+electricity.ToString("N0")+" VND",recurringSummary);
                StringAssert.Contains("Lương thu ngân: "+wages.ToString("N0")+" VND",recurringSummary);
                StringAssert.Contains("Tổng chi phí: "+(rent+electricity+wages).ToString("N0")+" VND",recurringSummary);
            }
            finally
            {
                savesField.SetValue(menu,oldSaves);
                if(System.IO.File.Exists(path))System.IO.File.Delete(path);
            }
            yield return null;
        }
        [UnityTest] public IEnumerator FurnitureCanBeMovedWhileStoreIsOpenAndCashierAppearsAtCounter()
        {
            object definition=null;
            foreach(var candidate in (IEnumerable)Get(balance,"furniture"))
                if(candidate!=null&&(GameObject)Get(candidate,"prefab")){definition=candidate;break;}
            Assert.IsNotNull(definition);
            var recordType=Type.GetType("TechStoreSimulator.FurnitureRecord, Assembly-CSharp",true);
            var record=Activator.CreateInstance(recordType);
            int price=(int)Get(definition,"price");
            Set(record,"id","open-store-move-test");Set(record,"definitionId",Get(definition,"id"));
            Set(record,"paid",Mathf.Max(1,price));Set(record,"resale",Mathf.Max(0,price/2));
            Set(record,"status",Enum.Parse(Type.GetType("TechStoreSimulator.FurnitureStatus, Assembly-CSharp",true),"Stored"));
            ((IList)Get(State,"furniture")).Add(record);
            Set(State,"open",true);
            var shop=manager.GetComponent(Type.GetType("TechStoreSimulator.FurnitureShop, Assembly-CSharp",true));
            Assert.IsTrue((bool)Call(shop,"BeginBuild",Get(record,"id")),"Furniture placement should remain available while the store is open.");
            Call(shop,"CancelBuild");

            Assert.IsTrue((bool)Call(campaign,"HireCashier"));
            yield return null;
            var cashier=GameObject.Find("NPC Thu ngân");
            Assert.IsNotNull(cashier,"Hiring the cashier should create a visible NPC.");
            var anchor=(Transform)shop.GetType().GetProperty("CashierAnchor").GetValue(shop);Assert.IsNotNull(anchor);
            Vector3 expected=anchor.position;expected.y=0;expected+=anchor.forward*(anchor.localScale.z*.5f+.35f);
            Assert.Less(Vector3.Distance(cashier.transform.position,expected),.01f,"Cashier should stand behind the active checkout.");
            Assert.IsNull(cashier.GetComponentInChildren<Collider>(),"The cashier visual should not block navigation.");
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
            Set(ticket,"card",false);Assert.IsTrue((bool)Call(campaign,"Scan"));Assert.IsTrue((bool)Call(campaign,"Receive"));Assert.IsTrue((bool)Call(campaign,"Pay",0));Assert.AreEqual(before+200000,Money);Assert.AreEqual(0,Stock("mouse"));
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
        [UnityTest] public IEnumerator ProductLicensesRequireLevelAndPurchaseBeforeSupplierAccess()
        {
            Assert.IsFalse((bool)Call(campaign,"HasLicense","pc_components"));
            Assert.IsFalse((bool)Call(campaign,"PurchaseLicense","pc_components"));
            Assert.IsFalse((bool)Call(campaign,"Order",new Dictionary<string,int>{{"cpu",1}}));
            Set(State,"level",2);
            int before=Money;
            object componentLicense=null;
            foreach(object license in (IEnumerable)Get(balance,"licenses"))
                if((string)Get(license,"id")=="pc_components")componentLicense=license;
            Assert.IsNotNull(componentLicense);
            int componentPrice=(int)Get(componentLicense,"price");
            Assert.IsTrue((bool)Call(campaign,"PurchaseLicense","pc_components"));
            Assert.AreEqual(before-componentPrice,Money);
            Assert.IsTrue((bool)Call(campaign,"HasLicense","pc_components"));
            Assert.IsTrue((bool)Call(campaign,"CanAccessProduct","cpu"));
            Assert.IsFalse((bool)Call(campaign,"CanAccessProduct","monitor"));
            Assert.IsFalse((bool)Call(campaign,"Order",new Dictionary<string,int>{{"monitor",1}}));
            Assert.IsFalse((bool)Call(campaign,"PurchaseLicense","pc_components"));
            Assert.IsTrue((bool)Call(campaign,"Order",new Dictionary<string,int>{{"cpu",1}}));

            Set(State,"level",4);
            Assert.IsFalse((bool)Call(campaign,"CanAccessProduct","pc"));
            Assert.IsTrue((bool)Call(campaign,"PurchaseLicense","complete_computers"));
            Assert.IsTrue((bool)Call(campaign,"CanAccessProduct","pc"));
            yield return null;
        }
        [UnityTest] public IEnumerator LegacySavesReceiveLicensesToPreservePreviousProductAccess()
        {
            var snapshot=Call(manager,"Capture");
            var legacyState=Get(snapshot,"campaign");
            Set(legacyState,"licenseSchemaVersion",0);
            Set(legacyState,"licenses",null);
            Call(campaign,"Restore",legacyState);

            Assert.AreEqual(1,Get(State,"licenseSchemaVersion"));
            Assert.IsTrue((bool)Call(campaign,"HasLicense","pc_components"));
            Assert.IsTrue((bool)Call(campaign,"HasLicense","premium_devices"));
            Assert.IsTrue((bool)Call(campaign,"HasLicense","complete_computers"));
            var validate=Type.GetType("TechStoreSimulator.SaveGameService, Assembly-CSharp",true).GetMethod("Validate");
            Assert.DoesNotThrow(()=>validate.Invoke(null,new[]{Call(manager,"Capture")}));
            yield return null;
        }
        [UnityTest] public IEnumerator ManualCheckoutButtonsReportRequiredStepsAndCompleteSale()
        {
            var products=managerType.GetProperty("Products").GetValue(manager);
            Call(products,"AddStock","mouse",1);
            var customerObject=new GameObject("Manual UI checkout customer");
            customerObject.transform.position=(Vector3)Get(campaign,"checkoutPoint")+Vector3.up;
            var customer=customerObject.AddComponent(Type.GetType("TechStoreSimulator.CustomerAI, Assembly-CSharp",true));
            var ticket=Call(campaign,"Enqueue",customer,"mouse",1000000);
            Assert.IsNotNull(ticket);
            Set(ticket,"card",false);

            var ui=campaignType.GetProperty("UI").GetValue(campaign);
            Call(ui,"Show","checkout");
            yield return null;
            var panel=(Transform)ui.GetType().GetField("panel",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(ui);
            var prompt=ui.GetType().GetField("paymentPrompt",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(ui);
            int tender=(int)Get(ticket,"tender");
            int price=(int)Get(Call(products,"GetProduct","mouse"),"price");
            string promptText=(string)prompt.GetType().GetProperty("text").GetValue(prompt);
            StringAssert.Contains("Khách đưa: "+tender.ToString("N0")+" VND",promptText);
            StringAssert.Contains("Tiền thừa cần trả: "+(tender-price).ToString("N0")+" VND",promptText);
            var buttonType=Type.GetType("UnityEngine.UI.Button, UnityEngine.UI",true);
            Component FindButton(string marker)
            {
                foreach(var child in panel.GetComponentsInChildren<Transform>(true))
                    if(child.gameObject.name.Contains(marker))return child.GetComponent(buttonType);
                return null;
            }
            void Click(Component button)
            {
                Assert.IsNotNull(button);
                var action=buttonType.GetProperty("onClick").GetValue(button);
                Call(action,"Invoke");
            }

            var pay=FindButton("Hoàn tất tiền mặt");
            var change=ui.GetType().GetField("change",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(ui);
            change.GetType().GetProperty("text").SetValue(change,"0");
            Click(pay);
            Assert.IsFalse((bool)Get(ticket,"completed"));
            StringAssert.Contains("quét sản phẩm",campaignType.GetProperty("Notice").GetValue(campaign).ToString());

            Click(FindButton("Quét sản phẩm"));
            Assert.IsTrue((bool)Get(ticket,"scanned"));
            string scannedName="Chuột chơi game";
            string scanNotice=campaignType.GetProperty("Notice").GetValue(campaign).ToString();
            StringAssert.Contains(scannedName,scanNotice);
            StringAssert.Contains(price.ToString("N0")+" VND",scanNotice);
            Call(ui,"RefreshCheckout");
            var detail=ui.GetType().GetField("detail",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(ui);
            string checkoutDetail=(string)detail.GetType().GetProperty("text").GetValue(detail);
            StringAssert.Contains("Đã quét: "+scannedName+" - "+price.ToString("N0")+" VND",checkoutDetail);
            Click(FindButton("Xác nhận khách thanh toán"));
            Assert.IsTrue((bool)Get(ticket,"received"));
            int before=Money;
            Click(pay);
            Assert.IsTrue((bool)Get(ticket,"completed"));
            Assert.AreEqual(before+200000,Money);
            Call(ui,"Close");
            UnityEngine.Object.Destroy(customerObject);
            yield return null;
        }
        [UnityTest] public IEnumerator NewCheckoutTicketsAlternateCashAndCard()
        {
            var products=managerType.GetProperty("Products").GetValue(manager);
            foreach(string id in new[]{"mouse","keyboard"})
                Call(products,"AddStock",id,1);
            object CreateTicketOwner(string name)
            {
                var owner=new GameObject(name);
                owner.transform.position=(Vector3)Get(campaign,"checkoutPoint")+Vector3.up;
                var ai=(Behaviour)owner.AddComponent(Type.GetType("TechStoreSimulator.CustomerAI, Assembly-CSharp",true));
                ai.enabled=false;
                return ai;
            }

            var first=Call(campaign,"Enqueue",CreateTicketOwner("Cash customer"),"mouse",1000000);
            var second=Call(campaign,"Enqueue",CreateTicketOwner("Card customer"),"keyboard",1000000);
            Assert.IsNotNull(first);
            Assert.IsNotNull(second);
            Assert.IsFalse((bool)Get(first,"card"),"A new campaign starts with a cash customer.");
            Assert.IsTrue((bool)Get(second,"card"),"The next customer should pay by card.");
            yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            if(balance!=null){balance.GetType().GetField("deliverySeconds").SetValue(balance,oldDelivery);balance.GetType().GetField("customerInterval").SetValue(balance,oldInterval);}
            if(manager)UnityEngine.Object.Destroy(manager.gameObject);yield return null;Time.timeScale=1;var empty=SceneManager.CreateScene("BusinessCleanup");SceneManager.SetActiveScene(empty);var scene=SceneManager.GetSceneByName("TechStore");if(scene.isLoaded)yield return SceneManager.UnloadSceneAsync(scene);
        }
    }
}
