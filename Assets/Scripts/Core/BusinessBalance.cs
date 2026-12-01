using System;
using UnityEngine;

namespace TechStoreSimulator
{
    [Serializable] public sealed class SupplierProduct
    {
        public string id,title,category;public int cost,retail,unlockLevel=1;public Sprite icon;
        public GameObject displayPrefab;
        public PCComponentData assemblyPart;
    }
    [CreateAssetMenu(menuName="Tech Store/Business Balance")]
    public sealed class BusinessBalance : GameBalanceConfig
    {
        public int savings=10000000,loan=50000000,monthlyRent=5000000,shipping=50000,operatingCost=100000;
        public float deliverySeconds=20,customerInterval=45,customerIntervalVariation=15,patienceSeconds=90,secondsPerGameMinute=1;
        [Min(1)] public int maxConcurrentCustomers=2,salesPerLevel=5,maximumStoreLevel=5;
        [Min(0)] public int customerMinimumBudget=100000,customerBaseMaximumBudget=1000000;
        public int shelfCapacity=8;
        public SupplierProduct[] catalog={
            new SupplierProduct{id="mouse",title="Gaming Mouse",cost=140000,retail=200000},
            new SupplierProduct{id="keyboard",title="Gaming Keyboard",cost=245000,retail=350000},
            new SupplierProduct{id="ssd",title="SSD 1 TB",cost=560000,retail=800000},
            new SupplierProduct{id="ram",title="RAM 16 GB",cost=600000,retail=850000,unlockLevel=2},
            new SupplierProduct{id="monitor",title="144 Hz Monitor",cost=2100000,retail=2900000,unlockLevel=2},
            new SupplierProduct{id="laptop",title="Laptop",cost=8000000,retail=10000000,unlockLevel=2},
            new SupplierProduct{id="cpu",title="CPU",cost=2800000,retail=3500000,unlockLevel=3},
            new SupplierProduct{id="gpu",title="GPU",cost=6500000,retail=8000000,unlockLevel=3},
            new SupplierProduct{id="mainboard",title="Mainboard",cost=1600000,retail=2100000,unlockLevel=3},
            new SupplierProduct{id="psu",title="Power Supply",cost=750000,retail=1000000,unlockLevel=3},
            new SupplierProduct{id="pc",title="Complete PC",cost=12000000,retail=15000000,unlockLevel=4},
            new SupplierProduct{id="accessory",title="Accessories",cost=70000,retail=100000,unlockLevel=1}
        };
    }
}
