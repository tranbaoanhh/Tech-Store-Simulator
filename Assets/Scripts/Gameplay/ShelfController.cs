using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TechStoreSimulator
{
    /// <summary>Positions existing displays without cloning products or changing stock.</summary>
    public class ShelfController : MonoBehaviour
    {
        [Serializable]
        public class DisplaySlot
        {
            public Transform anchor;
            public ProductInteraction product;
        }

        [SerializeField] Collider shelfTop;
        [SerializeField] DisplaySlot[] displaySlots = Array.Empty<DisplaySlot>();
        [SerializeField, Min(0f)] float edgePadding = 0.05f;
        [SerializeField, Min(0f)] float surfaceGap = 0.005f;
        public string shelfKey;
        public int capacity=8;
        public Vector3 ownedSize;
        public bool demoTable;
        readonly List<GameObject> ownedDisplays=new List<GameObject>();
        string shownProduct;
        Vector3 initialPosition;Quaternion initialRotation;bool initialPlacementCaptured;
        public string KeyFor(string productId)=>string.IsNullOrEmpty(shelfKey)?"startup:"+productId:shelfKey;
        void Update()
        {
            if(!GameManager.Instance)return;
            var campaign=GameManager.Instance.GetComponent<BusinessCampaign>();
            if(!campaign||!campaign.Data.started)return;
            if(ownedSize==Vector3.zero)return;
            var allocations=campaign.ShelfAllocations(shelfKey).ToArray();
            string signature=string.Join("|",allocations.Select(a=>a.productId+":"+a.quantity));
            if(signature!=shownProduct)
            {
                foreach(var display in ownedDisplays)if(display)Destroy(display);ownedDisplays.Clear();
                shownProduct=signature;
                int index=0;foreach(var allocation in allocations)for(int i=0;i<allocation.quantity;i++)CreateOwnedDisplay(campaign,allocation.productId,index++);
            }
        }

        void CreateOwnedDisplay(BusinessCampaign campaign,string productId,int index)
        {
            var offer=campaign.Offer(productId);if(!offer?.displayPrefab)return;
            int across=demoTable?2:capacity<=12?2:3,depth=2,perTier=across*depth;
            int tier=index/perTier;int tiers=demoTable?1:Mathf.CeilToInt((float)capacity/perTier);if(tier>=tiers)return;int slot=index%perTier;
            float x=-ownedSize.x*.5f+(slot%across+.5f)*ownedSize.x/across;
            float z=-ownedSize.z*.5f+(slot/across+.5f)*ownedSize.z/depth;
            float boardY=demoTable?ownedSize.y:.05f+tier*(ownedSize.y-.1f)/Mathf.Max(1,tiers-1);
            var display=Instantiate(offer.displayPrefab,transform);display.name="Shelf Display - "+offer.title;
            var action=display.GetComponent<ProductInteraction>()??display.AddComponent<ProductInteraction>();action.SetShelfDisplay(productId,offer.title,shelfKey);
            foreach(var collider in display.GetComponentsInChildren<Collider>(true))collider.enabled=false;
            var renderers=display.GetComponentsInChildren<Renderer>(true);if(renderers.Length>0)
            {
                Bounds bounds=renderers[0].bounds;foreach(var renderer in renderers)bounds.Encapsulate(renderer.bounds);
                float fit=Mathf.Min((ownedSize.x/across*.72f)/Mathf.Max(.001f,bounds.size.x),(ownedSize.z/depth*.72f)/Mathf.Max(.001f,bounds.size.z),.28f/Mathf.Max(.001f,bounds.size.y));
                display.transform.localScale*=Mathf.Min(1,fit);Physics.SyncTransforms();bounds=renderers[0].bounds;foreach(var renderer in renderers)bounds.Encapsulate(renderer.bounds);
                Vector3 target=transform.TransformPoint(new Vector3(x,boardY+(demoTable?0.025f:0.04f),z));display.transform.position+=target-new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
            }
            ownedDisplays.Add(display);
        }

        void Start() { GroupStarterShelfParts();CaptureInitialPlacement();AlignDisplays(); }

        // A shelf frame may contain several product sections. Resolve the nearest
        // existing display, including displays disabled because their stock is zero.
        public string ProductAt(Vector3 point)
        {
            if(ownedSize!=Vector3.zero&&GameManager.Instance){var campaign=GameManager.Instance.GetComponent<BusinessCampaign>();return campaign.HeldProduct??campaign.ShelfProduct(shelfKey);}
            ProductInteraction nearest = null;
            float distance = float.PositiveInfinity;
            foreach (var slot in displaySlots)
            {
                if (slot?.product == null) continue;
                float d = (slot.product.transform.position - point).sqrMagnitude;
                if (d < distance) { distance = d; nearest = slot.product; }
            }
            if (nearest == null)
                foreach (var product in GetComponentsInChildren<ProductInteraction>(true))
                {
                    float d = (product.transform.position - point).sqrMagnitude;
                    if (d < distance) { distance = d; nearest = product; }
                }
            return nearest ? nearest.ProductId : null;
        }

        public void BindDisplays(ProductInteraction[] products)
        {
            displaySlots = new DisplaySlot[products.Length];
            for (int i = 0; i < products.Length; i++)
                displaySlots[i] = new DisplaySlot { product = products[i], anchor = products[i].transform };
            GroupStarterShelfParts();CaptureInitialPlacement();
        }

        public bool IsMovableStarterShelf=>gameObject.name=="Starter left shelf"||gameObject.name=="Starter right shelf";
        public Vector3 InitialPosition=>initialPosition;
        public Quaternion InitialRotation=>initialRotation;
        public void CaptureInitialPlacement(){if(initialPlacementCaptured)return;initialPosition=transform.position;initialRotation=transform.rotation;initialPlacementCaptured=true;}
        public void ApplyPlacement(Vector3 position,float yaw){transform.SetPositionAndRotation(position,Quaternion.Euler(0,yaw,0));}
        void GroupStarterShelfParts()
        {
            if(!IsMovableStarterShelf)return;
            string prefix=gameObject.name;
            foreach(var item in FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            {
                if(item==transform||item.IsChildOf(transform))continue;
                string n=item.name;bool belongs=n==prefix+" board"||n==prefix+" post";
                foreach(var slot in displaySlots)
                {
                    if(slot?.product==null)continue;string id=slot.product.ProductId;
                    string source=id=="keyboard"?"Keyboard":id=="mouse"?"Mouse":id=="ssd"?"SSD":null;
                    if(source!=null&&(n=="Starter "+source||n=="Shelf stocking "+id||n=="Shelf label "+id))belongs=true;
                }
                if(belongs)item.SetParent(transform,true);
            }
        }

        public void ResetPlacement(){CaptureInitialPlacement();ApplyPlacement(initialPosition,initialRotation.eulerAngles.y);}

        [ContextMenu("Align Existing Displays")]
        public void AlignDisplays()
        {
            if (shelfTop == null) return;
            Bounds shelf = shelfTop.bounds;
            foreach (var slot in displaySlots)
            {
                if (slot == null || slot.anchor == null || slot.product == null) continue;
                var product = slot.product.transform;
                var renderers = product.GetComponentsInChildren<Renderer>(true);
                if (renderers.Length == 0) continue;
                Bounds visual = renderers[0].bounds;
                foreach (var renderer in renderers) visual.Encapsulate(renderer.bounds);
                // Fit the footprint to this shelf while preserving the model's proportions.
                float fit = Mathf.Min(1f,
                    Mathf.Max(0.001f, shelf.size.x - edgePadding * 2f) / Mathf.Max(visual.size.x, 0.001f),
                    Mathf.Max(0.001f, shelf.size.z - edgePadding * 2f) / Mathf.Max(visual.size.z, 0.001f));
                product.localScale *= fit;
                Physics.SyncTransforms();
                visual = renderers[0].bounds;
                foreach (var renderer in renderers) visual.Encapsulate(renderer.bounds);
                float x = Mathf.Clamp(slot.anchor.position.x, shelf.min.x + edgePadding + visual.extents.x, shelf.max.x - edgePadding - visual.extents.x);
                float z = Mathf.Clamp(slot.anchor.position.z, shelf.min.z + edgePadding + visual.extents.z, shelf.max.z - edgePadding - visual.extents.z);
                // Use rendered bounds, so an off-centre model pivot still rests on the surface.
                product.position += new Vector3(x - visual.center.x, shelf.max.y + surfaceGap - visual.min.y, z - visual.center.z);
            }
            Physics.SyncTransforms();
        }

        public void RefreshDisplays()
        {
            foreach (var slot in displaySlots)
                if (slot?.product != null) slot.product.RefreshVisibility();
            foreach (var display in GetComponentsInChildren<ProductInteraction>(true)) display.RefreshVisibility();
        }

        public bool Restock(string productId)
        {
            var manager = GameManager.Instance;
            if (!manager) return false;
            var campaign = manager.GetComponent<BusinessCampaign>();
            return campaign && campaign.Data.started ? campaign.StockAt(productId,KeyFor(productId),ownedSize!=Vector3.zero?capacity:campaign.balance.shelfCapacity+campaign.GetComponent<FurnitureShop>().StorageBonus) : manager.Restock(productId);
        }
    }
}
