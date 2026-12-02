using UnityEngine;

namespace TechStoreSimulator
{
    // Fits the existing half-metre delivery prefab. No colliders on visual parts.
    public sealed class DeliveryBoxVisual : MonoBehaviour
    {
        Transform lid;
        Transform contents;
        GameObject contentsPrefab;
        GameObject displayedProduct;
        TextMesh quantityLabel;
        public void SetOpen(bool opened)
        {
            if (!lid)
            {
                var renderer = GetComponent<Renderer>();
                var material = renderer ? renderer.sharedMaterial : null;
                if (renderer) renderer.enabled = false;
                Part("Box Bottom", new Vector3(0,-.47f,0), new Vector3(1,.06f,1), material);
                Part("Box Left", new Vector3(-.47f,0,0), new Vector3(.06f,1,1), material);
                Part("Box Right", new Vector3(.47f,0,0), new Vector3(.06f,1,1), material);
                Part("Box Front", new Vector3(0,0,-.47f), new Vector3(.88f,1,.06f), material);
                Part("Box Back", new Vector3(0,0,.47f), new Vector3(.88f,1,.06f), material);
                lid = new GameObject("Lid Hinge").transform;
                lid.SetParent(transform,false); lid.localPosition = new Vector3(0,.5f,.5f);
                var flap = Part("Box Lid",Vector3.zero,new Vector3(1,.03f,1),material);
                flap.SetParent(lid,false); flap.localPosition = new Vector3(0,0,-.5f);
                var tape = transform.Find("Packing tape");
                if (tape) { tape.SetParent(lid,false); tape.localPosition = new Vector3(0,.025f,-.5f); }
            }
            lid.localRotation = Quaternion.Euler(opened ? 110 : 0,0,0);
        }

        public void SetContents(GameObject prefab, int quantity, bool opened)
        {
            SetOpen(opened);
            EnsureContentsRoot();
            if (contentsPrefab != prefab) SetContentsPrefab(prefab);

            bool visible = opened && quantity > 0;
            if (displayedProduct) displayedProduct.SetActive(visible);
            quantityLabel.text = visible ? "x" + quantity : "";
            quantityLabel.gameObject.SetActive(visible);
            contents.gameObject.SetActive(visible);
        }

        void EnsureContentsRoot()
        {
            if (contents) return;
            contents = new GameObject("Box Contents").transform;
            contents.SetParent(transform, false);
            var labelObject = new GameObject("Box Quantity", typeof(TextMesh));
            labelObject.transform.SetParent(contents, false);
            labelObject.transform.localPosition = new Vector3(0, .75f, 0);
            labelObject.transform.localRotation = Quaternion.Euler(0, 180, 0);
            quantityLabel = labelObject.GetComponent<TextMesh>();
            quantityLabel.anchor = TextAnchor.MiddleCenter;
            quantityLabel.alignment = TextAlignment.Center;
            quantityLabel.characterSize = .16f;
            quantityLabel.fontSize = 48;
            quantityLabel.color = Color.white;
        }

        void SetContentsPrefab(GameObject prefab)
        {
            if (displayedProduct)
            {
                displayedProduct.SetActive(false);
                Destroy(displayedProduct);
            }
            contentsPrefab = prefab;
            displayedProduct = null;
            if (!prefab) return;

            displayedProduct = Instantiate(prefab, contents, false);
            displayedProduct.name = "Box Product Preview";
            foreach (var collider in displayedProduct.GetComponentsInChildren<Collider>(true))
            {
                collider.enabled = false;
                Destroy(collider);
            }
            var renderers = displayedProduct.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0) return;

            Bounds bounds = renderers[0].bounds;
            foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
            float fit = Mathf.Min(.36f / Mathf.Max(.001f, bounds.size.x),
                .36f / Mathf.Max(.001f, bounds.size.z),
                .52f / Mathf.Max(.001f, bounds.size.y), 1f);
            displayedProduct.transform.localScale *= fit;
            Physics.SyncTransforms();
            bounds = renderers[0].bounds;
            foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
            Vector3 target = transform.TransformPoint(new Vector3(0, .18f, 0));
            displayedProduct.transform.position += target - new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        }

        Transform Part(string name, Vector3 position, Vector3 scale, Material material)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name; go.transform.SetParent(transform,false);
            go.transform.localPosition = position; go.transform.localScale = scale;
            var collider = go.GetComponent<Collider>(); collider.enabled = false; Destroy(collider);
            go.GetComponent<Renderer>().sharedMaterial = material;
            return go.transform;
        }
    }
}
