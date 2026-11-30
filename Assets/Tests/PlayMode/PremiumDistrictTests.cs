using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace TechStoreSimulator.Tests
{
    public sealed class PremiumDistrictTests
    {
        Component manager;
        Type managerType;
        [UnitySetUp] public IEnumerator Setup()
        {
            yield return SceneManager.LoadSceneAsync("TechStore",LoadSceneMode.Single);for(int i=0;i<6;i++)yield return null;
            managerType=Type.GetType("TechStoreSimulator.GameManager, Assembly-CSharp",true);manager=(Component)managerType.GetProperty("Instance").GetValue(null);
            ((MonoBehaviour)manager).StopAllCoroutines();
            var menuType=Type.GetType("TechStoreSimulator.MainMenuUI, Assembly-CSharp",true);
            menuType.GetMethod("SetOpen",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(manager.GetComponent(menuType),new object[]{false});
        }
        [UnityTest] public IEnumerator DistrictRoutesAndMapTrackPlayerAndHeading()
        {
            Assert.IsNotNull(GameObject.Find("District ground"));Assert.IsNotNull(GameObject.Find("MiniMapCanvas"));
            foreach(var point in new[]{new Vector3(0,0,-15),new Vector3(0,0,-25),new Vector3(6,0,-33),new Vector3(26,0,2)})
            {
                Assert.IsTrue(NavMesh.SamplePosition(point,out var end,.6f,NavMesh.AllAreas),"No walkable area at "+point);
                Assert.IsTrue(NavMesh.SamplePosition(new Vector3(0,0,-7),out var start,.5f,NavMesh.AllAreas));
                var path=new NavMeshPath();Assert.IsTrue(NavMesh.CalculatePath(start.position,end.position,NavMesh.AllAreas,path));Assert.AreEqual(NavMeshPathStatus.PathComplete,path.status,"District route incomplete "+point);
            }
            var mapType=Type.GetType("TechStoreMiniMap, Assembly-CSharp",true);var map=UnityEngine.Object.FindFirstObjectByType(mapType);
            var center=(Vector2)mapType.GetMethod("WorldToNormalized").Invoke(map,new object[]{new Vector3(0,0,-10)});Assert.That(center.x,Is.EqualTo(.5f).Within(.001f));Assert.That(center.y,Is.EqualTo(.5f).Within(.001f));
            mapType.GetMethod("ToggleMap").Invoke(map,null);Assert.IsTrue((bool)mapType.GetProperty("Expanded").GetValue(map));Assert.IsNotNull(GameObject.Find("Map marker W"),"Expanded map needs readable marker labels");mapType.GetMethod("ToggleMap").Invoke(map,null);Assert.IsFalse((bool)mapType.GetProperty("Expanded").GetValue(map));Assert.IsNull(GameObject.Find("Map marker W"));
            var player=GameObject.Find("Player");player.transform.rotation=Quaternion.Euler(0,90,0);yield return null;yield return null;
            Assert.That((float)mapType.GetProperty("PlayerYaw").GetValue(map),Is.EqualTo(90).Within(.1f));
            var position=(Vector2)mapType.GetProperty("PlayerPosition").GetValue(map);var expected=(Vector2)mapType.GetMethod("WorldToNormalized").Invoke(map,new object[]{player.transform.position});Assert.That(Vector2.Distance(position,expected),Is.LessThan(.001f));
        }
        [UnityTest] public IEnumerator PlayerCanExitGlassDoorWalkToRoadAndStayInsideBoundary()
        {
            var player=GameObject.Find("Player");var type=Type.GetType("TechStoreSimulator.PlayerController, Assembly-CSharp",true);((Behaviour)player.GetComponent(type)).enabled=false;
            var body=player.GetComponent<CharacterController>();body.enabled=false;player.transform.position=new Vector3(0,1.05f,-8);body.enabled=true;
            yield return new WaitForSeconds(.9f);
            Assert.IsFalse(GameObject.Find("Left sliding glass").GetComponent<Collider>().enabled);Assert.IsFalse(GameObject.Find("Right sliding glass").GetComponent<Collider>().enabled);
            // Use the physics cadence: hidden Editor windows can tick faster than the
            // CharacterController's minimum move distance at a render-frame cadence.
            float elapsed=0;while(player.transform.position.z>-25 && elapsed<9){float dt=Time.fixedDeltaTime;body.Move(new Vector3(0,-4,-3)*dt);elapsed+=dt;yield return new WaitForFixedUpdate();}
            Assert.Less(player.transform.position.z,-24.5f,"Player cannot reach road through doorway");Assert.Greater(body.bounds.min.y,-.15f,"Player fell through district ground");
            body.enabled=false;player.transform.position=new Vector3(58.3f,1,-24);body.enabled=true;elapsed=0;
            while(elapsed<.7f){float dt=Time.fixedDeltaTime;body.Move(new Vector3(5,-4,0)*dt);elapsed+=dt;yield return new WaitForFixedUpdate();}
            Assert.Less(player.transform.position.x,59.4f,"Player crossed the district boundary");Assert.Greater(body.bounds.min.y,-.15f);
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            if(manager)UnityEngine.Object.Destroy(manager.gameObject);yield return null;Time.timeScale=1;
            var empty=SceneManager.CreateScene("PremiumDistrictCleanup");SceneManager.SetActiveScene(empty);var store=SceneManager.GetSceneByName("TechStore");if(store.isLoaded)yield return SceneManager.UnloadSceneAsync(store);
        }
    }
}
