using System;
using UnityEngine;

namespace TechStoreSimulator
{
    [Serializable] public sealed class SupplierProduct
    {
        public string id,title,category,licenseId;public int cost,retail,unlockLevel=1;public Sprite icon;
        public GameObject displayPrefab;
        public PCComponentData assemblyPart;
    }
    [Serializable] public sealed class SupplierLicense
    {
        public string id,title,description;public int price,requiredLevel=1;
    }
    [CreateAssetMenu(menuName="Tech Store/Business Balance")]
    public sealed class BusinessBalance : GameBalanceConfig
    {
        public int savings=10000000,loan=50000000,monthlyRent=5000000,shipping=50000,operatingCost=100000,storeExpansionCost=25000000;
        public int cashierHireCost=2000000,cashierDailyWage=300000,pcAssemblyLaborFee=500000;
        public float deliverySeconds=8,customerInterval=30,customerIntervalVariation=6,patienceSeconds=90,secondsPerGameMinute=1;
        [Range(1,2)] public int maxConcurrentCustomers=2;
        [Range(0f,1f)] public float pcBuildOrderChance=.2f;
        [Min(1)] public int salesPerLevel=5,maximumStoreLevel=5;
        [Min(1)] public int maximumStoreExpansionLevel=4;
        [Min(0)] public int customerMinimumBudget=100000,customerBaseMaximumBudget=1000000;
        [Range(0,22)] public int openingHour=9;
        [Range(1,23)] public int closingHour=23;
        public int shelfCapacity=24;
        public SupplierLicense[] licenses={
            new SupplierLicense{id="premium_devices",title="Giấy phép thiết bị cao cấp",description="Cho phép nhập màn hình gaming, laptop và tai nghe gaming.",price=3500000,requiredLevel=2},
            new SupplierLicense{id="pc_components",title="Giấy phép linh kiện PC",description="Cho phép nhập CPU, RAM, GPU, bo mạch chủ, bộ nguồn và vỏ máy tính.",price=6000000,requiredLevel=2},
            new SupplierLicense{id="complete_computers",title="Giấy phép PC nguyên bộ",description="Cho phép nhập và bán máy tính hoàn chỉnh.",price=8000000,requiredLevel=4}
        };
        public SupplierProduct[] catalog={
            new SupplierProduct{id="mouse",title="Chuột chơi game",cost=140000,retail=200000},
            new SupplierProduct{id="keyboard",title="Bàn phím chơi game",cost=245000,retail=350000},
            new SupplierProduct{id="ssd",title="Ổ SSD 1 TB",cost=560000,retail=800000},
            new SupplierProduct{id="ram",title="RAM DDR4 16 GB",cost=600000,retail=850000,unlockLevel=2},
            new SupplierProduct{id="monitor",title="Màn hình 144 Hz",cost=2100000,retail=2900000,unlockLevel=2},
            new SupplierProduct{id="laptop",title="Máy tính xách tay",cost=8000000,retail=10000000,unlockLevel=2},
            new SupplierProduct{id="cpu",title="Bộ xử lý CPU",cost=2800000,retail=3500000,unlockLevel=3},
            new SupplierProduct{id="gpu",title="Card đồ họa",cost=6500000,retail=8000000,unlockLevel=3},
            new SupplierProduct{id="mainboard",title="Bo mạch chủ",cost=1600000,retail=2100000,unlockLevel=3},
            new SupplierProduct{id="psu",title="Bộ nguồn",cost=750000,retail=1000000,unlockLevel=3},
            new SupplierProduct{id="pc",title="Máy tính hoàn chỉnh",cost=12000000,retail=15000000,unlockLevel=4},
            new SupplierProduct{id="accessory",title="Phụ kiện",cost=70000,retail=100000,unlockLevel=1}
        };
    }
}
