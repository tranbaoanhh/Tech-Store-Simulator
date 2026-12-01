using System;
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
        GameObject ownedDisplay;
        string shownProduct;
        public string KeyFor(string productId)=>string.IsNullOrEmpty(shelfKey)?"startup:"+productId:shelfKey;
        void Update()
        {
            if(ownedSize==Vector3.zero || !GameManager.Instance)return;
            var campaign=GameManager.Instance.GetComponent<BusinessCampaign>();
            string product=campaign.ShelfProduct(shelfKey);
            if(product!=shownProduct)
            {
                if(ownedDisplay)Destroy(ownedDisplay);shownProduct=product;
                var offer=campaign.Offer(product);
                if(offer?.displayPrefab)
                {
                    ownedDisplay=Instantiate(offer.displayPrefab,transform);ownedDisplay.name="Shelf Display - "+offer.title;
                    ownedDisplay.AddComponent<ProductInteraction>().SetShelfDisplay(product,offer.title,shelfKey);
                    foreach(var c in ownedDisplay.GetComponentsInChildren<Collider>())c.enabled=false;
                    var renderers=ownedDisplay.GetComponentsInChildren<Renderer>();
                    if(renderers.Length>0){var bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);float fit=Mathf.Min((ownedSize.x-.1f)/bounds.size.x,(ownedSize.z-.08f)/bounds.size.z,.3f/bounds.size.y);ownedDisplay.transform.localScale*=Mathf.Min(1,fit);Physics.SyncTransforms();bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);ownedDisplay.transform.position+=transform.position+Vector3.up*(ownedSize.y+.005f)-new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);}
                }
            }
            if(ownedDisplay)ownedDisplay.SetActive(campaign.ShelfQuantity(shelfKey)>0);
        }

        void Start() { AlignDisplays(); }

        // A shelf frame may contain several product sections. Resolve the nearest
        // existing display, including displays disabled because their stock is zero.
        public string ProductAt(Vector3 point)
        {
            if(ownedSize!=Vector3.zero&&GameManager.Instance){var campaign=GameManager.Instance.GetComponent<BusinessCampaign>();return campaign.ShelfProduct(shelfKey)??campaign.HeldProduct;}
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
        }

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
