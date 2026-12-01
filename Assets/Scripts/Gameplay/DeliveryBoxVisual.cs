using UnityEngine;

namespace TechStoreSimulator
{
    // Fits the existing half-metre delivery prefab. No colliders on visual parts.
    public sealed class DeliveryBoxVisual : MonoBehaviour
    {
        Transform lid;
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
