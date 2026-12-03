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
        appearance.AddComponent<TechStoreNpcStride>();
        var shirt = (npc.name.GetHashCode() & 1) == 0 ? shirtMaterial : altShirtMaterial;
        Shape(appearance.transform, PrimitiveType.Capsule, "Jacket", new Vector3(0f,-.12f,0f), new Vector3(.69f,.48f,.48f), shirt);
        Shape(appearance.transform, PrimitiveType.Sphere, "Head", new Vector3(0f,.67f,0f), new Vector3(.52f,.52f,.52f), skinMaterial);
        Shape(appearance.transform, PrimitiveType.Cube, "Hair", new Vector3(0f,.93f,0f), new Vector3(.57f,.13f,.56f), pantsMaterial);
        Shape(appearance.transform, PrimitiveType.Cube, "Left eye", new Vector3(-.10f,.70f,.24f), new Vector3(.055f,.045f,.025f), pantsMaterial);
        Shape(appearance.transform, PrimitiveType.Cube, "Right eye", new Vector3(.10f,.70f,.24f), new Vector3(.055f,.045f,.025f), pantsMaterial);
        Shape(appearance.transform, PrimitiveType.Cube, "Left sneaker", new Vector3(-.22f,-.94f,.06f), new Vector3(.27f,.12f,.4f), pantsMaterial);
        Shape(appearance.transform, PrimitiveType.Cube, "Right sneaker", new Vector3(.22f,-.94f,.06f), new Vector3(.27f,.12f,.4f), pantsMaterial);
        Shape(appearance.transform, PrimitiveType.Capsule, "Left arm", new Vector3(-.45f,-.11f,0), new Vector3(.22f,.43f,.24f), shirt);
        Shape(appearance.transform, PrimitiveType.Capsule, "Right arm", new Vector3(.45f,-.11f,0), new Vector3(.22f,.43f,.24f), shirt);
        Shape(appearance.transform, PrimitiveType.Capsule, "Left leg", new Vector3(-.22f,-.72f,0), new Vector3(.26f,.27f,.28f), pantsMaterial);
        Shape(appearance.transform, PrimitiveType.Capsule, "Right leg", new Vector3(.22f,-.72f,0), new Vector3(.26f,.27f,.28f), pantsMaterial);
        Shape(appearance.transform, PrimitiveType.Cube, "Jacket badge", new Vector3(.22f,.07f,-.26f), new Vector3(.13f,.08f,.02f), highlightMaterial);
        var primitive = npc.GetComponent<MeshRenderer>();
        if (primitive != null) primitive.enabled = false;
    }

    void Shape(Transform parent, PrimitiveType kind, string name, Vector3 localPosition, Vector3 localScale, Material material)
    {
        var go = GameObject.CreatePrimitive(kind);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;
        go.transform.localScale = localScale;
        var collider = go.GetComponent<Collider>();
        if (collider != null) { collider.enabled = false; Destroy(collider); }
        var renderer = go.GetComponent<Renderer>();
        if (renderer == null) return;

        // Reuse a shader already rendered by the scene. These NPC meshes are
        // created at runtime, so Unity's player shader stripping may otherwise
        // drop variants used only by their dynamically assigned materials.
        var safeMaterial = shirtMaterial != null && shirtMaterial.shader != null && shirtMaterial.shader.isSupported
            ? shirtMaterial
            : material;
        if (safeMaterial == null || safeMaterial.shader == null || !safeMaterial.shader.isSupported) return;

        renderer.sharedMaterial = safeMaterial;
        if (material == null) return;

        var properties = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(properties);
        if (material.HasProperty("_BaseColor")) properties.SetColor("_BaseColor", material.GetColor("_BaseColor"));
        else if (material.HasProperty("_Color")) properties.SetColor("_Color", material.GetColor("_Color"));
        if (material.HasProperty("_EmissionColor")) properties.SetColor("_EmissionColor", material.GetColor("_EmissionColor"));
        if (material.HasProperty("_Metallic")) properties.SetFloat("_Metallic", material.GetFloat("_Metallic"));
        if (material.HasProperty("_Smoothness")) properties.SetFloat("_Smoothness", material.GetFloat("_Smoothness"));
        renderer.SetPropertyBlock(properties);
    }
}

// Lightweight visual gait follows the real agent velocity; navigation remains untouched.
public sealed class TechStoreNpcStride : MonoBehaviour
{
    UnityEngine.AI.NavMeshAgent agent;
    Transform leftArm, rightArm, leftLeg, rightLeg;
    float phase;
    void Start()
    {
        agent=GetComponentInParent<UnityEngine.AI.NavMeshAgent>();
        leftArm=transform.Find("Left arm"); rightArm=transform.Find("Right arm");
        leftLeg=transform.Find("Left leg"); rightLeg=transform.Find("Right leg");
    }
    void LateUpdate()
    {
        float speed=agent && agent.enabled && agent.isOnNavMesh ? agent.velocity.magnitude : 0;
        phase+=Time.deltaTime*speed*5;
        float angle=Mathf.Sin(phase)*Mathf.Min(speed,1.5f)*18;
        if(leftArm)leftArm.localRotation=Quaternion.Euler(angle,0,0);
        if(rightArm)rightArm.localRotation=Quaternion.Euler(-angle,0,0);
        if(leftLeg)leftLeg.localRotation=Quaternion.Euler(-angle,0,0);
        if(rightLeg)rightLeg.localRotation=Quaternion.Euler(angle,0,0);
    }
}
