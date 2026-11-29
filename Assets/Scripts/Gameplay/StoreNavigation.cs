using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

namespace TechStoreSimulator
{
    /// <summary>Uses the saved store bake; rebuilds from colliders only if no bake is assigned.</summary>
    [DefaultExecutionOrder(-90)]
    [RequireComponent(typeof(NavMeshSurface))]
    public class StoreNavigation : MonoBehaviour
    {
        void Awake()
        {
            var surface = GetComponent<NavMeshSurface>();
            if (surface.navMeshData == null)
            {
                Physics.SyncTransforms();
                surface.BuildNavMesh();
            }
        }
    }
}
