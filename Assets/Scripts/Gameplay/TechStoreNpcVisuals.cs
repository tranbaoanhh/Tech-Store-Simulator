using UnityEngine;
using TechStoreSimulator;

/// <summary>
/// Visual-only makeover for runtime customer capsule proxies.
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
        var shirt = (npc.name.GetHashCode() & 1) == 0 ? shirtMaterial : (altShirtMaterial != null ? altShirtMaterial : shirtMaterial);
        // Keep the outfit inside the original two-metre capsule so the NavMesh
        // agent remains the sole source of movement and collision dimensions.
        Shape(appearance.transform, PrimitiveType.Capsule, "Jacket", new Vector3(0f,-.08f,0f), new Vector3(.62f,.56f,.39f), shirt);
        Shape(appearance.transform, PrimitiveType.Capsule, "Neck", new Vector3(0f,.43f,0f), new Vector3(.17f,.15f,.17f), skinMaterial);
        Shape(appearance.transform, PrimitiveType.Sphere, "Head", new Vector3(0f,.68f,0f), new Vector3(.43f,.47f,.41f), skinMaterial);
        Shape(appearance.transform, PrimitiveType.Sphere, "Hair", new Vector3(0f,.87f,-.015f), new Vector3(.45f,.22f,.43f), pantsMaterial);
        Shape(appearance.transform, PrimitiveType.Cube, "Left eye", new Vector3(-.09f,.70f,.19f), new Vector3(.045f,.055f,.025f), pantsMaterial);
        Shape(appearance.transform, PrimitiveType.Cube, "Right eye", new Vector3(.09f,.70f,.19f), new Vector3(.045f,.055f,.025f), pantsMaterial);
        Shape(appearance.transform, PrimitiveType.Capsule, "Smile", new Vector3(0f,.57f,.195f), new Vector3(.09f,.025f,.02f), pantsMaterial);
        Shape(appearance.transform, PrimitiveType.Cube, "Collar", new Vector3(0f,.31f,.185f), new Vector3(.27f,.12f,.035f), highlightMaterial);
        Shape(appearance.transform, PrimitiveType.Cube, "Jacket badge", new Vector3(.20f,.08f,.20f), new Vector3(.09f,.09f,.025f), highlightMaterial);
        Shape(appearance.transform, PrimitiveType.Capsule, "Left arm", new Vector3(-.39f,-.10f,0), new Vector3(.19f,.43f,.20f), shirt);
        Shape(appearance.transform, PrimitiveType.Capsule, "Right arm", new Vector3(.39f,-.10f,0), new Vector3(.19f,.43f,.20f), shirt);
        Shape(appearance.transform, PrimitiveType.Sphere, "Left hand", new Vector3(-.39f,-.39f,.015f), new Vector3(.15f,.15f,.15f), skinMaterial);
        Shape(appearance.transform, PrimitiveType.Sphere, "Right hand", new Vector3(.39f,-.39f,.015f), new Vector3(.15f,.15f,.15f), skinMaterial);
        Shape(appearance.transform, PrimitiveType.Capsule, "Left leg", new Vector3(-.16f,-.66f,0), new Vector3(.23f,.34f,.24f), pantsMaterial);
        Shape(appearance.transform, PrimitiveType.Capsule, "Right leg", new Vector3(.16f,-.66f,0), new Vector3(.23f,.34f,.24f), pantsMaterial);
        Shape(appearance.transform, PrimitiveType.Cube, "Left sneaker", new Vector3(-.16f,-.94f,.065f), new Vector3(.25f,.11f,.34f), pantsMaterial);
        Shape(appearance.transform, PrimitiveType.Cube, "Right sneaker", new Vector3(.16f,-.94f,.065f), new Vector3(.25f,.11f,.34f), pantsMaterial);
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
        var safeMaterial = material != null && material.shader != null && material.shader.isSupported
            ? material
            : shirtMaterial != null && shirtMaterial.shader != null && shirtMaterial.shader.isSupported
                ? shirtMaterial
                : renderer.sharedMaterial;
        if (safeMaterial != null) renderer.sharedMaterial = safeMaterial;

        var properties = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(properties);
        if (material != null && material.HasProperty("_BaseColor")) properties.SetColor("_BaseColor", material.GetColor("_BaseColor"));
        if (material != null && material.HasProperty("_Color")) properties.SetColor("_Color", material.GetColor("_Color"));
        if (material != null && material.HasProperty("_EmissionColor")) properties.SetColor("_EmissionColor", material.GetColor("_EmissionColor"));
        if (material != null && material.HasProperty("_Metallic")) properties.SetFloat("_Metallic", material.GetFloat("_Metallic"));
        if (material != null && material.HasProperty("_Smoothness")) properties.SetFloat("_Smoothness", material.GetFloat("_Smoothness"));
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
