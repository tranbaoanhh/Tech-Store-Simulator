using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace TechStoreSimulator.Tests
{
    public sealed partial class FurnitureShopTests
    {
        [UnityTest] public IEnumerator AssemblyTableUsesSupplierMetadataAndEscapeCleansUpItsCanvas()
        {
            yield return Acquire("assembly_table");string id=(string)Get(Records[0],"id");Warp(new Vector3(-19,1,-1));Assert.IsTrue(Position(id,out var p));Assert.IsTrue((bool)Call(shop,"Place",id,p,0f));Warp(p+new Vector3(1.1f,1,0));
            int before=Money;Assert.IsTrue((bool)Call(shop,"Use",id));yield return null;yield return null;
            var assembly=GameObject.Find("Store Assembly Workbench");Assert.IsNotNull(assembly);var canvas=GameObject.Find("PCAssemblyCanvas");Assert.IsNotNull(canvas);Assert.IsTrue(canvas.transform.IsChildOf(assembly.transform));
            var assemblyUI=assembly.GetComponent(Type.GetType("PCAssemblyUI, Assembly-CSharp",true));
            Assert.IsTrue((bool)Get(assemblyUI,"useSupplierCatalog"));
            Assert.IsFalse(canvas.GetComponentsInChildren<Component>(true).Any(component=>component.GetType().Name=="Text"&&(string)Prop(component,"text")=="ĐỔI"),"Single-option supplier parts should not show a nonfunctional change button.");
            var preview=GameObject.Find("PC Assembly 3D Preview");Assert.IsNotNull(preview);
            var rawImage=preview.GetComponents<Component>().FirstOrDefault(component=>component.GetType().Name=="RawImage");Assert.IsNotNull(rawImage);
            Assert.IsNotNull(Prop(rawImage,"texture"),"The assembly preview should render the 3D case model.");
            var controller=Get(assemblyUI,"controller");var installed=(IList)Get(controller,"installedComponents");
            var cpuSlot=GameObject.Find("Snap Slot CPU");Assert.IsNotNull(cpuSlot);
            var cpuButton=cpuSlot.GetComponents<Component>().First(component=>component.GetType().Name=="Button");
            Call(Prop(cpuButton,"onClick"),"Invoke");
            Assert.IsFalse(installed.Cast<object>().Any(part=>(string)Get(part,"id")=="cpu"),"A component without inventory stock must not snap into the build.");
            var products=Prop(manager,"Products");
            foreach(var slot in new[]{new{product="cpu",name="CPU"},new{product="mainboard",name="Motherboard"},new{product="ram",name="RAM"},new{product="gpu",name="GPU"},new{product="ssd",name="Storage"}})
            {
                Call(products,"AddStock",slot.product,1);
                var button=GameObject.Find("Snap Slot "+slot.name).GetComponents<Component>().First(component=>component.GetType().Name=="Button");
                Call(Prop(button,"onClick"),"Invoke");
                Assert.IsTrue(installed.Cast<object>().Any(part=>(string)Get(part,"id")==slot.product),"Clicking the "+slot.name+" socket should install its stocked component.");
            }
            Call(manager.GetComponent(Type.GetType("TechStoreSimulator.MainMenuUI, Assembly-CSharp")),"HandleEscape");yield return null;
            Assert.IsNull(GameObject.Find("PCAssemblyCanvas"));Assert.IsNull(GameObject.Find("PC Assembly Preview Camera"));Assert.AreEqual(1f,Time.timeScale);Assert.AreEqual(before,Money);
        }
        [UnityTest] public IEnumerator PcBuildCustomerWaitsAtAssemblyTableAndItsLiveOrderIsSold()
        {
            yield return Acquire("assembly_table");
            Set(State,"level",2);
            Assert.IsTrue((bool)Call(campaign,"PurchaseLicense","pc_components"));
            string id=(string)Get(Records[0],"id");
            Warp(new Vector3(-19,1,-1));
            Assert.IsTrue(Position(id,out var tablePosition));
            Assert.IsTrue((bool)Call(shop,"Place",id,tablePosition,0f));

            Set(config,"pcBuildOrderChance",1f);
            Set(State,"open",true);
            ((Behaviour)campaign).enabled=false;
            var customer=GameObject.CreatePrimitive(PrimitiveType.Capsule);
            customer.name="PC build order customer";
            customer.transform.position=(Vector3)Get(campaign,"exitPoint")+Vector3.up;
            var customerAI=customer.AddComponent(Type.GetType("TechStoreSimulator.CustomerAI, Assembly-CSharp",true));
            float elapsed=0f;
            while(elapsed<45f&&(string)Prop(customerAI,"JourneyState")!="WaitingForPCBuild")
            {
                elapsed+=Time.deltaTime;
                yield return null;
            }

            Assert.AreEqual("WaitingForPCBuild",Prop(customerAI,"JourneyState"),"The customer must navigate to the placed assembly table.");
            object ticket=Prop(campaign,"ActivePcBuildTicket");
            Assert.IsNotNull(ticket);
            object order=Get(ticket,"order");

            var requiredTypes=new HashSet<string>{"CPU","Motherboard","RAM","GPU","Storage","PSU","Case"};
            var products=Prop(manager,"Products");
            foreach(object offer in (IEnumerable)Get(config,"catalog"))
            {
                object part=Get(offer,"assemblyPart");
                string productId=(string)Get(offer,"id");
                if(part==null||(string)Get(part,"id")!=productId||!requiredTypes.Contains(Get(part,"type").ToString()))continue;
                Call(products,"AddStock",productId,1);
            }

            Warp(tablePosition+new Vector3(1.1f,1,0));
            Assert.IsTrue((bool)Call(shop,"Use",id));
            yield return null;
            yield return null;
            var assembly=GameObject.Find("Store Assembly Workbench");
            Assert.IsNotNull(assembly);
            var assemblyUI=assembly.GetComponent(Type.GetType("PCAssemblyUI, Assembly-CSharp",true));
            var controller=Get(assemblyUI,"controller");
            object currentOrder=Get(controller,"currentOrder");
            Assert.AreEqual(Get(order,"customerName"),Get(currentOrder,"customerName"));
            Assert.AreEqual(Get(order,"budget"),Get(currentOrder,"budget"));
            Assert.AreEqual(Get(order,"note"),Get(currentOrder,"note"));

            var installed=(IList)Get(controller,"installedComponents");
            foreach(var slot in new[]{new{name="CPU",product="cpu"},new{name="Motherboard",product="mainboard"},new{name="RAM",product="ram"},new{name="GPU",product="gpu"},new{name="Storage",product="ssd"}})
            {
                var button=GameObject.Find("Snap Slot "+slot.name).GetComponents<Component>().First(component=>component.GetType().Name=="Button");
                Call(Prop(button,"onClick"),"Invoke");
                Assert.IsTrue(installed.Cast<object>().Any(part=>(string)Get(part,"id")==slot.product));
            }

            int moneyBeforeSale=Money;
            int servedBefore=(int)Get(State,"served");
            assemblyUI.GetType().GetMethod("ValidateAndCompleteOrder",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(assemblyUI,null);
            Assert.IsTrue((bool)Get(ticket,"completed"));
            Assert.IsNull(Prop(campaign,"ActivePcBuildTicket"));
            Assert.AreEqual(servedBefore+1,Get(State,"served"));
            Assert.Greater(Money,moneyBeforeSale);

            Call(manager.GetComponent(Type.GetType("TechStoreSimulator.MainMenuUI, Assembly-CSharp")),"HandleEscape");
            Set(State,"open",false);
            UnityEngine.Object.Destroy(customer);
            yield return null;
        }
        [UnityTest] public IEnumerator FurnitureBoxUnpacksOutsideAndAutomaticallyPreviewsWithoutChargingAgain()
        {
            Assert.IsTrue((bool)Call(shop,"Buy","table"));yield return new WaitForSeconds(.12f);
            var record=Records[0];string id=(string)Get(record,"id");
            Warp(new Vector3(-14.7f,1,-6.3f));var player=UnityEngine.Object.FindFirstObjectByType(Type.GetType("TechStoreSimulator.PlayerController, Assembly-CSharp")) as Behaviour;player.enabled=false;
            Camera.main.transform.rotation=Quaternion.identity;
            Assert.IsTrue((bool)Call(shop,"Pick",id));int paid=Money;
            Assert.IsTrue((bool)Call(shop,"DropHeld"),"G action must work with a horizontal camera, without aiming at the floor");
            Assert.AreEqual("Delivered",Get(record,"status").ToString());Assert.IsTrue((bool)Call(shop,"Pick",id));
            Assert.IsTrue((bool)Call(shop,"UnpackHeld"));Assert.AreEqual("Stored",Get(record,"status").ToString());Assert.IsTrue((bool)Prop(shop,"Building"));
            Assert.IsFalse((bool)Call(shop,"UnpackHeld"));Assert.AreEqual(paid,Money);Assert.AreEqual(1,Records.Count);
            Call(manager.GetComponent(Type.GetType("TechStoreSimulator.MainMenuUI, Assembly-CSharp")),"HandleEscape");Assert.IsFalse((bool)Prop(shop,"Building"));Assert.AreEqual("Stored",Get(record,"status").ToString());
            var stored=Call(manager,"Capture");Call(manager,"Restore",stored);yield return null;Assert.AreEqual("Stored",Get(Records[0],"status").ToString());Assert.AreEqual(1,Records.Count);Assert.AreEqual(paid,Money);
            Warp(new Vector3(-19,1,-1));Assert.IsTrue((bool)Call(shop,"BeginBuild",id));
            Assert.IsFalse((bool)Call(shop,"Place",id,new Vector3(-24,0,0),0f));Assert.IsFalse((bool)Call(shop,"Place",id,new Vector3(-19,0,-2.3f),0f));Assert.IsFalse((bool)Call(shop,"Place",id,new Vector3(-22,0,0),0f));
            Assert.IsTrue(Position(id,out var p));Assert.IsTrue((bool)Call(shop,"Place",id,p,0f));Assert.AreEqual(paid,Money);
            Assert.IsTrue((bool)Call(shop,"BeginBuild",id));bool rotated=false;
            for(float z=1.6f;z>=-1.6f&&!rotated;z-=.3f)for(float x=-21;x<=-17&&!rotated;x+=.3f){var candidate=new Vector3(x,0,z);object[] placement={id,candidate,90f,null};if((bool)Call(shop,"CanPlace",placement)){Assert.IsTrue((bool)Call(shop,"Place",id,candidate,90f));rotated=true;}}
            Assert.IsTrue(rotated,"Desk must have a valid rotated placement");Assert.AreEqual(90f,Get(Records[0],"yaw"));
            var placed=GameObject.Find("Owned furniture "+id);Assert.IsNotNull(placed.GetComponent<Collider>());Assert.IsTrue(placed.GetComponent<UnityEngine.AI.NavMeshObstacle>().carving);
        }
        [UnityTest] public IEnumerator PurchasedShelfHasPersistentAllocationAndVisibleSupplierModel()
        {
            yield return Acquire("shelf");Set(State,"level",2);object componentLicense=null;foreach(object license in (IEnumerable)Get(config,"licenses"))if((string)Get(license,"id")=="pc_components")componentLicense=license;Assert.IsNotNull(componentLicense);int licensePrice=(int)Get(componentLicense,"price");Set(componentLicense,"price",0);Assert.IsTrue((bool)Call(campaign,"PurchaseLicense","pc_components"));Set(componentLicense,"price",licensePrice);string id=(string)Get(Records[0],"id");Warp(new Vector3(-19,1,-1));Assert.IsTrue(Position(id,out var p));Assert.IsTrue((bool)Call(shop,"Place",id,p,0f));
            float old=(float)Get(config,"deliverySeconds");Set(config,"deliverySeconds",0f);Assert.IsTrue((bool)Call(campaign,"Order",new Dictionary<string,int>{{"cpu",2}}));Set(config,"deliverySeconds",old);yield return null;
            var shipments=(IList)Get(State,"shipments");Assert.IsTrue((bool)Call(campaign,"PickBox",Get(shipments[0],"id")));Assert.IsTrue((bool)Call(campaign,"OpenHeld"));
            string key="furniture:"+id;Assert.IsTrue((bool)Call(campaign,"StockAt","cpu",key,8));yield return null;
            Assert.AreEqual(1,Call(campaign,"ShelfQuantity",key));Assert.IsNotNull(GameObject.Find("Shelf Display - CPU"));Assert.IsFalse((bool)Call(shop,"Store",id));Assert.IsFalse((bool)Call(shop,"Sell",id));
            var save=Call(manager,"Capture");int money=Money;
            string path=System.IO.Path.Combine(Application.temporaryCachePath,"upgrade-continue-"+Guid.NewGuid()+".json");
            var serviceType=Type.GetType("TechStoreSimulator.SaveGameService, Assembly-CSharp",true);var saveService=Activator.CreateInstance(serviceType,new object[]{path});object[] args={save,null};
            Assert.IsTrue((bool)serviceType.GetMethod("Save").Invoke(saveService,args),args[1]?.ToString());
            var menu=manager.GetComponent(Type.GetType("TechStoreSimulator.MainMenuUI, Assembly-CSharp"));
            menu.GetType().GetField("saves",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(menu,Activator.CreateInstance(serviceType,new object[]{path}));
            Call(campaign,"StockAt","cpu",key,8);Call(menu,"ReturnToMainMenu");Call(menu,"ContinueGame");yield return null;yield return null;
            Assert.IsFalse((bool)Prop(menu,"AtMainMenu"));System.IO.File.Delete(path);
            Assert.AreEqual(1,Call(campaign,"ShelfQuantity",key));Assert.AreEqual(1,Get(((IList)Get(State,"shipments"))[0],"quantity"));Assert.AreEqual(money,Money);Assert.IsNotNull(GameObject.Find("Shelf Display - CPU"));
            Set(State,"open",true);((Behaviour)campaign).enabled=false;
            var npc=GameObject.CreatePrimitive(PrimitiveType.Capsule);npc.name="Purchased shelf customer";npc.transform.position=(Vector3)Get(campaign,"exitPoint")+Vector3.up;
            var ai=npc.AddComponent(Type.GetType("TechStoreSimulator.CustomerAI, Assembly-CSharp",true));foreach(string field in new[]{"minBudget","maxBudget"})ai.GetType().GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(ai,10000000);
            float elapsed=0;object ticket=null;while(elapsed<45){ticket=Prop(campaign,"Front");if(ticket!=null&&(bool)Call(campaign,"AtCounter",ticket))break;elapsed+=Time.deltaTime;yield return null;}
            Assert.IsNotNull(ticket,"NPC must find the product on the purchased shelf");Assert.IsTrue((bool)Call(campaign,"AtCounter",ticket));Assert.IsFalse((bool)Prop(ai,"HasNavigationFailure"));
            Assert.IsTrue((bool)Call(campaign,"Scan"));Assert.IsTrue((bool)Call(campaign,"Receive"));bool card=(bool)Get(ticket,"card");Assert.IsTrue((bool)Call(campaign,card?"PayCard":"Pay",card?3500000:0));Assert.AreEqual(money+3500000,Money);Call(campaign,"ReconcileShelves");yield return null;
            Assert.AreEqual(0,Call(campaign,"ShelfQuantity",key));Assert.IsNull(GameObject.Find("Shelf Display - CPU"));
            Set(State,"open",false);UnityEngine.Object.Destroy(npc);yield return null;
            Assert.IsTrue((bool)Call(shop,"Store",id));var emptyShelfSave=Call(manager,"Capture");
            var validate=Type.GetType("TechStoreSimulator.SaveGameService, Assembly-CSharp").GetMethod("Validate");Assert.DoesNotThrow(()=>validate.Invoke(null,new[]{emptyShelfSave}));
        }
        [UnityTest] public IEnumerator DemoTableProductsCanBeReturnedToTheBoxAndRestocked()
        {
            yield return Acquire("demo_table");
            string id=(string)Get(Records[0],"id");
            Warp(new Vector3(-19,1,-1));
            Assert.IsTrue(Position(id,out var position));
            Assert.IsTrue((bool)Call(shop,"Place",id,position,0f));

            float oldDelivery=(float)Get(config,"deliverySeconds");
            Set(config,"deliverySeconds",0f);
            Assert.IsTrue((bool)Call(campaign,"Order",new Dictionary<string,int>{{"mouse",2}}));
            Set(config,"deliverySeconds",oldDelivery);
            yield return null;
            var shipments=(IList)Get(State,"shipments");
            Assert.IsTrue((bool)Call(campaign,"PickBox",Get(shipments[0],"id")));
            string shelfKey="furniture:"+id;
            Assert.IsFalse((bool)Call(campaign,"CanReturnFromShelf","mouse",shelfKey),"An unopened box should not enable taking stock off the shelf.");
            Assert.IsTrue((bool)Call(campaign,"OpenHeld"));
            Assert.IsTrue((bool)Call(campaign,"StockAt","mouse",shelfKey,4));
            yield return null;

            Assert.AreEqual(1,Call(campaign,"ShelfQuantity",shelfKey));
            Assert.IsNull(GameObject.Find("Shelf Price Tag - mouse"));
            Assert.IsTrue((bool)Call(campaign,"CanReturnFromShelf","mouse",shelfKey));
            Assert.IsTrue((bool)Call(campaign,"ReturnFromShelf","mouse",shelfKey));
            yield return null;
            Assert.AreEqual(0,Call(campaign,"ShelfQuantity",shelfKey));
            Assert.AreEqual(0,Call(Prop(manager,"Products"),"GetStock","mouse"));
            Assert.AreEqual(2,Get(shipments[0],"quantity"));
            Assert.IsNull(GameObject.Find("Shelf Display - Chuột chơi game"));

            Assert.IsTrue((bool)Call(campaign,"StockAt","mouse",shelfKey,4));
            yield return null;
            Assert.AreEqual(1,Call(campaign,"ShelfQuantity",shelfKey));
            Assert.AreEqual(1,Call(Prop(manager,"Products"),"GetStock","mouse"));
            Assert.AreEqual(1,Get(shipments[0],"quantity"));
            Assert.IsNotNull(GameObject.Find("Shelf Display - Chuột chơi game"));
        }
        [UnityTest] public IEnumerator CanvasCartsChargeOnceForMultipleProductsAndFurniture()
        {
            var ui=Prop(campaign,"UI");Type type=ui.GetType();var buttonType=Type.GetType("UnityEngine.UI.Button, UnityEngine.UI",true);
            RectTransform Panel()=>(RectTransform)type.GetField("panel",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(ui);
            void Click(Transform transform){Assert.IsNotNull(transform);var component=transform.GetComponent(buttonType);var action=buttonType.GetProperty("onClick").GetValue(component);action.GetType().GetMethod("Invoke").Invoke(action,null);}
            Call(ui,"Show","supplier");yield return null;
            Click(Panel().Find("Catalog grid/Scrollable content/Gaming Mouse/+"));Click(Panel().Find("Catalog grid/Scrollable content/Gaming Keyboard/+"));
            var confirm=Panel().Find("Confirm Order");int before=Money;Click(confirm);Click(confirm);
            Assert.AreEqual(before-140000-245000-(int)Get(config,"shipping"),Money);Assert.AreEqual(2,((IList)Get(State,"shipments")).Count);
            Call(ui,"Show","furniture");yield return null;
            Click(Panel().Find("Catalog grid/Scrollable content/Gaming Desk/+"));Click(Panel().Find("Catalog grid/Scrollable content/Gaming Desk/+"));
            confirm=Panel().Find("Confirm Order");before=Money;Click(confirm);Click(confirm);
            Assert.AreEqual(before-900000-(int)Get(config,"furnitureShipping"),Money);Assert.AreEqual(2,Records.Count);Assert.AreEqual(0,Prop(Prop(manager,"Finance"),"Revenue"));
            foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080)})
            {
                Screen.SetResolution(size.x,size.y,false);yield return null;yield return null;Canvas.ForceUpdateCanvases();
                foreach(string page in new[]{"supplier","furniture"})
                {
                    Call(ui,"Show",page);Canvas.ForceUpdateCanvases();var panel=Panel();var corners=new Vector3[4];panel.GetWorldCorners(corners);
                    Assert.GreaterOrEqual(corners[0].x,-1);Assert.GreaterOrEqual(corners[0].y,-1);Assert.LessOrEqual(corners[2].x,Screen.width+1);Assert.LessOrEqual(corners[2].y,Screen.height+1);
                    if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)
                        yield return RenderShopEvidence(panel.GetComponentInParent<Canvas>(),page,size);
                }
            }
            Call(ui,"Close");
        }
        IEnumerator RenderShopEvidence(Canvas canvas,string page,Vector2Int size)
        {
            var cameraObject=new GameObject("Shop evidence camera");var camera=cameraObject.AddComponent<Camera>();camera.transform.position=new Vector3(1000,1000,1000);camera.cullingMask=1<<31;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.02f,.035f,.055f);
            var rt=new RenderTexture(size.x,size.y,24);camera.targetTexture=rt;
            var transforms=canvas.GetComponentsInChildren<Transform>(true);int[] layers=transforms.Select(t=>t.gameObject.layer).ToArray();foreach(var t in transforms)t.gameObject.layer=31;
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
            yield return null;Canvas.ForceUpdateCanvases();
            Assert.AreEqual(size.x,canvas.pixelRect.width);Assert.AreEqual(size.y,canvas.pixelRect.height);
            camera.Render();var previous=RenderTexture.active;RenderTexture.active=rt;
            var texture=new Texture2D(size.x,size.y,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,size.x,size.y),0,0);texture.Apply();System.IO.Directory.CreateDirectory("Docs/ShopUpgrade");System.IO.File.WriteAllBytes("Docs/ShopUpgrade/"+page+"-"+size.x+".png",texture.EncodeToPNG());
            RenderTexture.active=previous;canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.worldCamera=null;for(int n=0;n<transforms.Length;n++)if(transforms[n])transforms[n].gameObject.layer=layers[n];camera.targetTexture=null;rt.Release();UnityEngine.Object.Destroy(rt);UnityEngine.Object.Destroy(texture);UnityEngine.Object.Destroy(cameraObject);yield return null;
        }
    }
    public sealed partial class BusinessCampaignTests
    {
        [UnityTest] public IEnumerator MixedSupplierDeliveryAndEveryNewShelfConserveOwnership()
        {
            Set(State,"level",3);
            Assert.IsTrue((bool)Call(campaign,"PurchaseLicense","pc_components"));
            Assert.IsTrue((bool)Call(campaign,"PurchaseLicense","premium_devices"));
            var cart=new Dictionary<string,int>{{"mouse",1},{"keyboard",1},{"cpu",1},{"gpu",1},{"ram",1},{"monitor",1}};
            Assert.IsTrue((bool)Call(campaign,"Order",cart));int charged=Money;yield return new WaitForSeconds(.2f);
            var shipments=(IList)Get(State,"shipments");Assert.AreEqual(6,shipments.Count);
            var positions=new HashSet<Vector3>();
            foreach(var shipment in shipments.Cast<object>().ToArray())
            {
                Assert.IsTrue(positions.Add((Vector3)Get(shipment,"position")));string product=(string)Get(shipment,"productId");Assert.AreEqual(0,Stock(product));
                Assert.IsTrue((bool)Call(campaign,"PickBox",Get(shipment,"id")));Assert.IsTrue((bool)Call(campaign,"OpenHeld"));Assert.IsTrue((bool)Call(campaign,"StockHeld",product));Assert.AreEqual(1,Stock(product));Assert.AreEqual(0,Get(shipment,"quantity"));
                if(product!="mouse"&&product!="keyboard")Assert.IsNotNull(GameObject.Find("Component Display "+product));
                Assert.IsTrue((bool)Call(campaign,"RecycleHeld"));
            }
            Assert.AreEqual(charged,Money);Assert.AreEqual(0,shipments.Count);
            Call(manager,"TryRestoreState",0,0);Assert.IsFalse((bool)Call(campaign,"Order",cart));Assert.AreEqual(0,shipments.Count);Assert.AreEqual(0,Money);
        }
    }
}
