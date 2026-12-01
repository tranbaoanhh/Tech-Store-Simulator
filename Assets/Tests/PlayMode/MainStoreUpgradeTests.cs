using System;
using System.Collections;
using System.Reflection;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace TechStoreSimulator.Tests
{
    public sealed class MainStoreUpgradeTests
    {
        [UnityTest] public IEnumerator MainMapHasExpandedFloorCanvasMenuAndNavigableNewZones()
        {
            yield return SceneManager.LoadSceneAsync("TechStore",LoadSceneMode.Single);
            for(int i=0;i<6;i++)yield return null;
            var floor=GameObject.Find("Floor").GetComponent<Collider>().bounds;
            Assert.GreaterOrEqual(floor.size.x*floor.size.z,144*4);
            Assert.IsNotNull(UnityEngine.Object.FindFirstObjectByType(Type.GetType("TechStoreMainMenuCanvas, Assembly-CSharp",true)),"The installed main/pause menu controller must exist");
            var hud=UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None).FirstOrDefault(t=>t.name=="Live store HUD");
            Assert.IsNotNull(hud,"HUD must exist, including when intentionally hidden behind the campaign menu");
            Assert.IsNotNull(GameObject.Find("Automatic glass entrance"));Assert.IsNotNull(GameObject.Find("Stockroom partition left"));
            foreach(var point in new[]{new Vector3(0,0,15),new Vector3(6,0,-6),new Vector3(-6,0,6),new Vector3(0,0,-8)})
            {
                Assert.IsTrue(NavMesh.SamplePosition(point,out var hit,.5f,NavMesh.AllAreas),"No NavMesh at "+point);
                var path=new NavMeshPath();Assert.IsTrue(NavMesh.CalculatePath(new Vector3(2.5f,0,-4),hit.position,NavMesh.AllAreas,path));Assert.AreEqual(NavMeshPathStatus.PathComplete,path.status,"Zone unreachable "+point);
            }
            var managerType=Type.GetType("TechStoreSimulator.GameManager, Assembly-CSharp",true);
            var manager=(Component)managerType.GetProperty("Instance").GetValue(null);
            Assert.IsFalse((bool)managerType.GetField("showPrototypeHUD",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(manager));
            Assert.AreEqual(1,UnityEngine.Object.FindObjectsByType(managerType,FindObjectsSortMode.None).Length);
            UnityEngine.Object.Destroy(manager.gameObject);yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            Time.timeScale=1;var clean=SceneManager.CreateScene("MainUpgradeCleanup");SceneManager.SetActiveScene(clean);
            var store=SceneManager.GetSceneByName("TechStore");if(store.isLoaded)yield return SceneManager.UnloadSceneAsync(store);
        }
    }
}
