using System.Collections.Generic;
using UnityEngine;
namespace TechStoreSimulator
{
    /// <summary>Connects an assembly request to the validation service and result UI.</summary>
    public class AssemblyController : MonoBehaviour
    {
        [SerializeField] private ProductService productService;
        [SerializeField] private AssemblyUI assemblyUI;
        [SerializeField] private List<Component> componentMetadata = new List<Component>();
        [SerializeField, Min(0)] private int defaultBudget = 10000000;

        private readonly AssemblyService assemblyService = new AssemblyService();

        public AssemblyValidationResult ValidateBuild(PCConfiguration configuration)
        {
            AssemblyValidationResult result = assemblyService.ValidateBuild(
                configuration, productService, componentMetadata, defaultBudget);

            if (assemblyUI != null)
                assemblyUI.ShowResult(result);

            return result;
        }

        public AssemblyValidationResult ValidateBuild(PCConfiguration configuration, int budget)
        {
            AssemblyValidationResult result = assemblyService.ValidateBuild(
                configuration, productService, componentMetadata, budget);

            if (assemblyUI != null)
                assemblyUI.ShowResult(result);

            return result;
        }
    }
}
