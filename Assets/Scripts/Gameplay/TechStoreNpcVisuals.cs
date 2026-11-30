using UnityEngine;
using TechStoreSimulator;

/// <summary>
/// Visual-only makeover for the existing NPC capsules in the preview scene.
/// No new colliders, no changes to CustomerAI, NavMeshAgent or business logic.
/// </summary>
public sealed class TechStoreNpcVisuals : MonoBehaviour
{
    public Material shirtMaterial;
    public Material altShirtMaterial;
    public Material skinMaterial;
    public Material pantsMaterial;
    public Material highlightMaterial;

    float nextScan;

    void Update()
    {
        if (Time.unscaledTime < nextScan) return;
        nextScan = Time.unscaledTime + 0.8f;
        foreach (var customer in FindObjectsByType<CustomerAI>(FindObjectsSortMode.None))
        {
            if (customer == null || customer.transform.Find("__TS_NpcAppearance") != null) continue;
            Style(customer.transform);
        }
    }

    void Style(Transform npc)
    {
        var appearance = new GameObject("__TS_NpcAppearance");
        appearance.transform.SetParent(npc, false);
        var shirt = (npc.name.GetHashCode() & 1) == 0 ? shirtMaterial : altShirtMaterial;
        Shape(appearance.transform, PrimitiveType.Capsule, "Jacket", new Vector3(0f,-.12f,0f), new Vector3(.69f,.48f,.48f), shirt);
        Shape(appearance.transform, PrimitiveType.Sphere, "Head", new Vector3(0f,.67f,0f), new Vector3(.52f,.52f,.52f), skinMaterial);
        Shape(appearance.transform, PrimitiveType.Cube, "Hair", new Vector3(0f,.93f,0f), new Vector3(.57f,.13f,.56f), pantsMaterial);
        Shape(appearance.transform, PrimitiveType.Capsule, "Left arm", new Vector3(-.45f,-.11f,0), new Vector3(.22f,.43f,.24f), shirt);
        Shape(appearance.transform, PrimitiveType.Capsule, "Right arm", new Vector3(.45f,-.11f,0), new Vector3(.22f,.43f,.24f), shirt);
        Shape(appearance.transform, PrimitiveType.Capsule, "Left leg", new Vector3(-.22f,-.72f,0), new Vector3(.26f,.27f,.28f), pantsMaterial);
        Shape(appearance.transform, PrimitiveType.Capsule, "Right leg", new Vector3(.22f,-.72f,0), new Vector3(.26f,.27f,.28f), pantsMaterial);
        Shape(appearance.transform, PrimitiveType.Cube, "Jacket badge", new Vector3(.22f,.07f,-.26f), new Vector3(.13f,.08f,.02f), highlightMaterial);
        var primitive = npc.GetComponent<MeshRenderer>();
        if (primitive != null) primitive.enabled = false;
    }

    static void Shape(Transform parent, PrimitiveType kind, string name, Vector3 localPosition, Vector3 localScale, Material material)
    {
        var go = GameObject.CreatePrimitive(kind);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;
        go.transform.localScale = localScale;
        var collider = go.GetComponent<Collider>();
        if (collider != null) { collider.enabled = false; Destroy(collider); }
        var renderer = go.GetComponent<Renderer>();
        if (renderer != null && material != null) renderer.sharedMaterial = material;
    }
}
