using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace TechStoreSimulator.Tests
{
    public sealed partial class BusinessCampaignTests
    {
        Component Player => (Component)UnityEngine.Object.FindFirstObjectByType(Type.GetType("TechStoreSimulator.PlayerController, Assembly-CSharp",true));
        IEnumerator Deliver(string product, int quantity)
        {
            Assert.IsTrue((bool)Call(campaign,"Order",new Dictionary<string,int>{{product,quantity}}));
            yield return new WaitForSeconds(.2f);
            var shipments=(IList)Get(State,"shipments");
            Assert.IsTrue((bool)Call(campaign,"PickBox",Get(shipments[0],"id")));
        }
        [UnityTest] public IEnumerator OpenWrongShelfFullAndEmptyConserveUnits()
        {
            yield return Deliver("mouse",2);
            var box=((IList)Get(State,"shipments"))[0];
            Assert.IsFalse((bool)Call(campaign,"StockHeld","mouse"));
            Assert.AreEqual("Press F to Open Box",campaignType.GetProperty("Notice").GetValue(campaign));
            Assert.IsTrue((bool)Call(campaign,"OpenHeld"));
            var runtimeBoxes=(IDictionary)campaignType.GetField("boxes",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(campaign);
            var model=(GameObject)runtimeBoxes[Get(box,"id")];
            Assert.IsNotNull(model.transform.Find("Lid Hinge"));
            Assert.Greater(Quaternion.Angle(Quaternion.identity,model.transform.Find("Lid Hinge").localRotation),90,"Opening must move a real lid.");
            Assert.IsFalse((bool)Call(campaign,"OpenHeld"));
            Assert.IsFalse((bool)Call(campaign,"StockHeld","keyboard"));
            Assert.AreEqual("Wrong Shelf Type",campaignType.GetProperty("Notice").GetValue(campaign));
            int capacity=(int)Get(balance,"shelfCapacity");var products=managerType.GetProperty("Products").GetValue(manager);
            Call(products,"AddStock","mouse",capacity);
            Assert.IsFalse((bool)Call(campaign,"StockHeld","mouse"));
            Assert.AreEqual("Shelf Full",campaignType.GetProperty("Notice").GetValue(campaign));
            Assert.AreEqual(2,Get(box,"quantity"));
            Call(products,"TryRemoveStock","mouse",capacity);
            Assert.IsTrue((bool)Call(campaign,"StockHeld","mouse"));
            Assert.IsTrue((bool)Call(campaign,"StockHeld","mouse"));
            for(int i=0;i<5;i++)Assert.IsFalse((bool)Call(campaign,"StockHeld","mouse"));
            Assert.AreEqual("Box Empty",campaignType.GetProperty("Notice").GetValue(campaign));
            Assert.AreEqual(2,Stock("mouse")); Assert.AreEqual(0,Get(box,"quantity"));
        }
        [UnityTest] public IEnumerator ShelfFrameAndExistingProductResolveSameSection()
        {
            yield return Deliver("keyboard",2);Call(campaign,"OpenHeld");
            var player=Player;var body=player.GetComponent<CharacterController>();body.enabled=false;
            player.transform.position=new Vector3(-20,1,.95f);body.enabled=true;
            var camera=player.GetComponentInChildren<Camera>();
            var frame=GameObject.Find("Starter left shelf").GetComponent<Collider>();
            var point=new Vector3(-21.35f,1.05f,1.2f);
            var resolver=player.GetType().GetMethod("ShelfProduct");
            Assert.AreEqual("keyboard",resolver.Invoke(null,new object[]{frame,point}));
            var ray=new Ray(camera.transform.position,(point-camera.transform.position).normalized);
            Physics.SyncTransforms();
            object[] args={ray,default(RaycastHit)};
            Assert.IsTrue((bool)player.GetType().GetMethod("TryInteractionHit").Invoke(player,args));
            var hit=(RaycastHit)args[1];
            Assert.AreEqual("keyboard",resolver.Invoke(null,new object[]{hit.collider,hit.point}),"Real aim must resolve frame, stocking region or display");
            var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.name="Test interaction blocker";
            wall.transform.position=ray.GetPoint(.7f);wall.transform.localScale=Vector3.one*.3f;Physics.SyncTransforms();
            object[] blocked={ray,default(RaycastHit)};
            Assert.IsTrue((bool)player.GetType().GetMethod("TryInteractionHit").Invoke(player,blocked));
            Assert.IsNull(resolver.Invoke(null,new object[]{((RaycastHit)blocked[1]).collider,((RaycastHit)blocked[1]).point}),"Walls must occlude shelf interaction.");
            UnityEngine.Object.Destroy(wall);yield return null;
            Assert.IsTrue((bool)Call(campaign,"StockHeld","keyboard"));
            var display=GameObject.Find("Starter Keyboard");Assert.IsNotNull(display,"Existing display must become visible");
            Assert.IsTrue(Array.Exists(display.GetComponentsInChildren<Renderer>(),r=>r.enabled && r.gameObject.activeInHierarchy),"The product model must have a visible renderer; its root can be a hidden proxy.");
            Assert.AreEqual("keyboard",resolver.Invoke(null,new object[]{display.GetComponent<Collider>(),display.transform.position}));
            Assert.IsTrue((bool)Call(campaign,"StockHeld","keyboard"));
            Assert.AreEqual(2,Stock("keyboard"));
            Assert.AreEqual(1,Array.FindAll(UnityEngine.Object.FindObjectsByType(display.GetComponent(Type.GetType("TechStoreSimulator.ProductInteraction, Assembly-CSharp")).GetType(),FindObjectsInactive.Include,FindObjectsSortMode.None),x=>x.name=="Starter Keyboard").Length);
        }
        [UnityTest] public IEnumerator DropPickAndDiskSaveRestoreOpenedBoxAndVisibleShelf()
        {
            yield return Deliver("mouse",3);Call(campaign,"OpenHeld");Call(campaign,"StockHeld","mouse");
            var player=Player;var body=player.GetComponent<CharacterController>();body.enabled=false;player.transform.position=new Vector3(-14,1,-8);body.enabled=true;
            player.transform.rotation=Quaternion.identity;player.GetComponentInChildren<Camera>().transform.localRotation=Quaternion.identity;
            Physics.SyncTransforms();
            Assert.IsTrue((bool)Call(campaign,"DropHeld"));
            var box=((IList)Get(State,"shipments"))[0];Assert.IsTrue((bool)Call(campaign,"PickBox",Get(box,"id")));
            Assert.IsTrue((bool)Get(box,"opened"));Assert.AreEqual(2,Get(box,"quantity"));
            string path=System.IO.Path.Combine(Application.temporaryCachePath,"stocking-"+Guid.NewGuid().ToString("N")+".json");
            var saveType=Type.GetType("TechStoreSimulator.SaveGameService, Assembly-CSharp",true);
            var service=Activator.CreateInstance(saveType,new object[]{path});
            try
            {
                object[] saveArgs={Call(manager,"Capture"),null};Assert.IsTrue((bool)saveType.GetMethod("Save").Invoke(service,saveArgs),saveArgs[1]?.ToString());
                Call(campaign,"StockHeld","mouse");object[] loadArgs={null,null};Assert.IsTrue((bool)saveType.GetMethod("Load").Invoke(service,loadArgs));
                Call(manager,"Restore",loadArgs[0]);yield return null;
                box=((IList)Get(State,"shipments"))[0];Assert.IsTrue((bool)Get(box,"opened"));Assert.AreEqual(2,Get(box,"quantity"));Assert.AreEqual(1,Stock("mouse"));
                Assert.IsNotNull(GameObject.Find("Starter Mouse"));
                Assert.IsNull(campaignType.GetProperty("HeldBoxId").GetValue(campaign));
                Assert.IsTrue((bool)Call(campaign,"PickBox",Get(box,"id")));
                Assert.IsFalse((bool)Call(campaign,"OpenHeld"));Assert.AreEqual(1,Stock("mouse"));
            }
            finally {if(System.IO.File.Exists(path))System.IO.File.Delete(path);if(System.IO.File.Exists(path+".bak"))System.IO.File.Delete(path+".bak");}
        }
    }
}
