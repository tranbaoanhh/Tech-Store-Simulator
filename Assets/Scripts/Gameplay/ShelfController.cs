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

        void Start() { AlignDisplays(); }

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
            return GameManager.Instance != null && GameManager.Instance.Restock(productId);
        }
    }
}
