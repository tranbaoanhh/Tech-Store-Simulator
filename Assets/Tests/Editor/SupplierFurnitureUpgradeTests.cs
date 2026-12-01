using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TechStoreSimulator;
using UnityEditor;
using UnityEngine;

public sealed class SupplierFurnitureUpgradeTests
{
    BusinessBalance Balance=>AssetDatabase.LoadAssetAtPath<BusinessBalance>("Assets/Settings/BusinessBalance.asset");
    [Test] public void CatalogHasAllRequiredModelsIconsCategoriesAndStableIds()
    {
        var b=Balance;Assert.GreaterOrEqual(b.catalog.Length,12);Assert.GreaterOrEqual(b.furniture.Length,9);
        foreach(string id in new[]{"mouse","keyboard","ssd","monitor","gpu","cpu","mainboard","ram","headset","case","psu","fan"})
        {
            var p=b.catalog.Single(x=>x.id==id);Assert.IsNotNull(p.icon,id);Assert.IsNotNull(p.displayPrefab,id);Assert.IsFalse(string.IsNullOrWhiteSpace(p.category));Assert.Greater(p.retail,p.cost);Assert.AreEqual(1,p.unlockLevel);
            Assert.IsNull(p.displayPrefab.GetComponent<ProductInteraction>(),"Catalog prefab must not register phantom inventory");
            Assert.Greater(p.displayPrefab.GetComponentsInChildren<Renderer>(true).Count(r=>r.enabled),0);
        }
        foreach(string id in new[]{"table","chair","shelf","checkout","assembly_table","cabinet","storage_rack","led_sign","plant"})
        {
            var d=b.furniture.Single(x=>x.id==id);Assert.IsNotNull(d.prefab,id);Assert.IsNotNull(d.icon,id);Assert.IsNotNull(d.prefab.GetComponent<Collider>(),id);Assert.Greater(d.size.sqrMagnitude,0);
        }
    }
    [Test] public void SupplierAssemblyMetadataRejectsIncompatibleRamAndSockets()
    {
        var parts=Balance.catalog.Where(p=>p.assemblyPart!=null&&p.assemblyPart.id==p.id).Select(p=>JsonUtility.FromJson<PCComponentData>(JsonUtility.ToJson(p.assemblyPart))).ToList();
        var service=new AssemblyService();var order=new CustomerOrder{budget=int.MaxValue,requiredRamGB=16};
        Assert.IsTrue(service.ValidateBuild(parts,order).isValid);
        var ram=parts.Single(p=>p.type==ComponentType.RAM);ram.ramType=RamType.DDR5;
        Assert.IsFalse(service.ValidateBuild(parts,order).isValid);ram.ramType=RamType.DDR4;
        parts.Single(p=>p.type==ComponentType.CPU).cpuSocket=CpuSocket.AM5;
        Assert.IsFalse(service.ValidateBuild(parts,order).isValid);
    }
    [Test] public void LegacySaveWithoutShelfAllocationsLoadsAndCorruptNewAllocationsAreRejected()
    {
        var state=new BusinessState{started=true,shelves=null};var save=new StoreSave{version=3,money=100,products=new List<Product>{new Product{id="mouse",displayName="Gaming Mouse",price=200000,stock=2}},campaign=state};
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");var service=new SaveGameService(path);
        try
        {
            Assert.IsTrue(service.Save(save,out var error),error);string text=File.ReadAllText(path);text=System.Text.RegularExpressions.Regex.Replace(text,@"\s*""shelves"":\s*(?:null|\[\]),?","");File.WriteAllText(path,text);
            Assert.IsTrue(service.Load(out var loaded,out error),error);Assert.AreEqual(2,loaded.products[0].stock);
            state.shelves=new List<ShelfStockAllocation>{new ShelfStockAllocation{id="startup:mouse",productId="mouse",quantity=3,capacity=8}};
            Assert.Throws<InvalidDataException>(()=>SaveGameService.Validate(save));
        }
        finally{if(File.Exists(path))File.Delete(path);if(File.Exists(path+".bak"))File.Delete(path+".bak");}
    }
}
