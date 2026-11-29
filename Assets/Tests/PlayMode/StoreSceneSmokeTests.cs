using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
namespace TechStoreSimulator.Tests
{
    public class StoreSceneSmokeTests
    {
        [UnityTest] public IEnumerator MainSceneInitializesSharedServicesAndMouseMenu()
        {
            yield return SceneManager.LoadSceneAsync("TechStore", LoadSceneMode.Single);
            yield return null; yield return null; yield return null;
            var type = Type.GetType("TechStoreSimulator.GameManager, Assembly-CSharp", true);
            var manager = (Component)type.GetProperty("Instance").GetValue(null);
            Assert.IsNotNull(manager);
            foreach (string property in new [] { "Products", "Finance", "Sales" }) Assert.IsNotNull(type.GetProperty(property).GetValue(manager));
            var menu = Type.GetType("TechStoreSimulator.MainMenuUI, Assembly-CSharp", true);
            Assert.IsTrue((bool)menu.GetProperty("IsOpen").GetValue(null));
            Assert.AreEqual(0, Time.timeScale); Assert.IsTrue(Cursor.visible);
            var uiType = Type.GetType("PCAssemblyUI, Assembly-CSharp", true);
            var controllerType = Type.GetType("AssemblyController, Assembly-CSharp", true);
            var host = new GameObject("Assembly smoke fixture");
            var controller = host.AddComponent(controllerType);
            var ui = host.AddComponent(uiType);
            uiType.GetField("controller").SetValue(ui, controller);
            yield return null;
            Assert.IsNotNull(GameObject.Find("PCAssemblyCanvas"));
            UnityEngine.Object.Destroy(GameObject.Find("PCAssemblyCanvas"));
            UnityEngine.Object.Destroy(host);
            UnityEngine.Object.Destroy(manager.gameObject);
            yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup() {
            Time.timeScale = 1f;
            var empty = SceneManager.CreateScene("SmokeCleanup");
            SceneManager.SetActiveScene(empty);
            var store = SceneManager.GetSceneByName("TechStore");
            if (store.IsValid() && store.isLoaded) yield return SceneManager.UnloadSceneAsync(store);
        }
    }
}
