using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TechStoreSimulator;
using UnityEditor.SceneManagement;
using UnityEngine;

public sealed class StockingEnglishTests
{
    [Test] public void ExistingShelfFramesHaveProductSectionsWithoutCloningDisplays()
    {
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/TechStore.unity",OpenSceneMode.Additive);
        try
        {
            int bound=0;
            foreach(var root in scene.GetRootGameObjects())
                foreach(var shelf in root.GetComponentsInChildren<ShelfController>(true))
                {
                    if(shelf.name!="Starter left shelf" && shelf.name!="Starter right shelf")continue;
                    bound++;
                    Assert.IsFalse(string.IsNullOrEmpty(shelf.ProductAt(shelf.transform.position)));
                    Assert.IsNotNull(shelf.GetComponent<Collider>());
                }
            Assert.AreEqual(2,bound);
        }
        finally{EditorSceneManager.CloseScene(scene,true);}
    }

    [Test] public void RuntimeStringsAndSerializedTextHaveNoVietnamese()
    {
        var vietnamese=new Regex("[ĂăÂâĐđÊêÔôƠơƯư\\u1EA0-\\u1EF9]");
        foreach(string path in Directory.GetFiles("Assets/Scripts","*.cs",SearchOption.AllDirectories))
            foreach(Match literal in Regex.Matches(File.ReadAllText(path),"\"(?:[^\"\\\\]|\\\\.)*\""))
                Assert.IsFalse(vietnamese.IsMatch(literal.Value),path+": "+literal.Value);
        foreach(string path in Directory.GetFiles("Assets","*",SearchOption.AllDirectories))
        {
            if(!path.EndsWith(".unity") && !path.EndsWith(".prefab"))continue;
            string data=File.ReadAllText(path);
            data=Regex.Replace(data,@"\\u([0-9a-fA-F]{4})|\\x([0-9a-fA-F]{2})",m=>((char)System.Convert.ToInt32(m.Groups[1].Success?m.Groups[1].Value:m.Groups[2].Value,16)).ToString());
            foreach(Match text in Regex.Matches(data,@"(?m)^\s*(?:m_text|m_Text|displayName|legend):[^\r\n]*"))
                Assert.IsFalse(vietnamese.IsMatch(text.Value),path+": "+text.Value);
        }
    }
}
