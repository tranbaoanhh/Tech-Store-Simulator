using UnityEngine;
namespace TechStoreSimulator
{
    // BusinessBalance inherits this config, retaining the existing asset GUID and all references.
    // There is deliberately no second balance asset, wallet, inventory service or save file.
    public abstract class GameBalanceConfig:ScriptableObject
    {
        public FurnitureDefinition[] furniture=new FurnitureDefinition[0];
        [Range(0,100)] public int furnitureResalePercent=60;
        public int furnitureShipping=30000,maintenanceCost=20000;
        public float furnitureDeliverySeconds=20,maintenanceSeconds=8;
        public int maximumComfort=5,maximumDecorCopies=2;
    }
}
