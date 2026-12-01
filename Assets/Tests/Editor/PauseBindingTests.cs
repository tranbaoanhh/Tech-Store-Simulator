using NUnit.Framework;
using UnityEngine;
using TechStoreSimulator;
public sealed class PauseBindingTests
{
    int old;bool existed;
    [SetUp] public void Setup(){existed=PlayerPrefs.HasKey("Binding.W");old=PlayerPrefs.GetInt("Binding.W");PlayerPrefs.DeleteKey("Binding.W");}
    [TearDown] public void Cleanup(){if(existed)PlayerPrefs.SetInt("Binding.W",old);else PlayerPrefs.DeleteKey("Binding.W");PlayerPrefs.Save();}
    [Test] public void RejectsConflictingAndReservedBindings(){Assert.IsFalse(GameplayBindings.Rebind(KeyCode.W,GameplayBindings.Get(KeyCode.S)));Assert.IsFalse(GameplayBindings.Rebind(KeyCode.W,KeyCode.Escape));Assert.IsFalse(GameplayBindings.Rebind(KeyCode.W,KeyCode.Mouse0));Assert.AreEqual(KeyCode.W,GameplayBindings.Get(KeyCode.W));}
    [Test] public void PersistsRebindAndControlLabel(){KeyCode unused=KeyCode.F11;Assert.IsTrue(GameplayBindings.Rebind(KeyCode.W,unused));Assert.AreEqual(unused,GameplayBindings.Get(KeyCode.W));Assert.AreEqual("F11",GameplayBindings.Label(KeyCode.W));Assert.AreEqual((int)unused,PlayerPrefs.GetInt("Binding.W"));}
    [Test] public void LegacyDropUsesDisplayedPlaceBinding(){Assert.AreEqual(GameplayBindings.Get(KeyCode.G),GameplayBindings.Get(KeyCode.Q));}
}
