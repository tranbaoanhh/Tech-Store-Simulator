using System.Collections.Generic;
using UnityEngine;
using TechStoreSimulator;

public class AssemblyController : MonoBehaviour
{
    [Header("Current customer order")]
    public CustomerOrder currentOrder;

    [Header("Installed components")]
    public List<PCComponentData> installedComponents = new List<PCComponentData>();

    private readonly AssemblyService _assemblyService = new AssemblyService();
    [SerializeField] private TechStoreSimulator.AssemblyUI assemblyUI;
    [SerializeField] private List<TechStoreSimulator.Component> componentMetadata = new List<TechStoreSimulator.Component>();
    [SerializeField, Min(0)] private int defaultBudget = 10000000;

    public AssemblyValidationResult ValidateBuild(PCConfiguration configuration) => ValidateBuild(configuration, defaultBudget);
    public AssemblyValidationResult ValidateBuild(PCConfiguration configuration, int budget)
    {
        var result = ValidateBuild(configuration, componentMetadata, budget);
        if (assemblyUI != null) assemblyUI.ShowResult(result);
        return result;
    }

    public AssemblyValidationResult ValidateBuild(PCConfiguration configuration, IReadOnlyList<TechStoreSimulator.Component> metadata, int budget)
    {
        return _assemblyService.ValidateBuild(configuration, GameManager.Instance != null ? GameManager.Instance.Products : null, metadata, budget);
    }

    private void Start()
    {
        if (currentOrder == null || string.IsNullOrEmpty(currentOrder.customerName))
        {
            SetupValidDemoOrder();
        }
    }

    [ContextMenu("Test: Validate current build")]
    public void CheckCurrentBuild()
    {
        AssemblyValidationResult result = _assemblyService.ValidateBuild(installedComponents, currentOrder);

        Debug.Log($"=== VALIDATING ORDER FOR: {currentOrder.customerName} ===");
        Debug.Log($"Total: ${result.totalPrice} / Budget: ${currentOrder.budget} | Performance: {result.totalPerformance}/{currentOrder.requiredPerformanceScore} | Power draw: {result.totalPowerDraw}W/{result.psuCapacity}W");

        if (result.isValid)
        {
            Debug.Log("<color=green><b>[SUCCESS]</b> Build works and meets all customer requirements.</color>");
        }
        else
        {
            Debug.LogWarning($"<color=red><b>[BUILD ERROR]</b> Found {result.errors.Count} issues:</color>");
            foreach (string err in result.errors)
            {
                Debug.LogError(" - " + err);
            }
        }
    }

    [ContextMenu("Demo 1: Load and test valid build")]
    public void RunValidBuildDemo()
    {
        SetupValidDemoOrder();
        CheckCurrentBuild();
    }

    [ContextMenu("Demo 2: Load invalid build (socket mismatch and over budget)")]
    public void RunInvalidBuildDemo()
    {
        currentOrder = new CustomerOrder
        {
            customerName = "Tran Minh (Student)",
            budget = 900,
            requiredPerformanceScore = 1500,
            requiredRamGB = 16,
            note = "Study and casual gaming PC under $900"
        };

        installedComponents = new List<PCComponentData>
        {
            new PCComponentData { id = "case_01", componentName = "Case NZXT H5", type = ComponentType.Case, price = 80, wattage = 0 },
            new PCComponentData { id = "cpu_01", componentName = "Intel Core i5-13400F", type = ComponentType.CPU, price = 200, performanceScore = 600, wattage = 65, cpuSocket = CpuSocket.LGA1700 },
            new PCComponentData { id = "mb_01", componentName = "ASUS B650M (AM5)", type = ComponentType.Motherboard, price = 150, performanceScore = 100, wattage = 30, cpuSocket = CpuSocket.AM5, ramType = RamType.DDR5 },
            new PCComponentData { id = "ram_01", componentName = "Corsair 16GB DDR5", type = ComponentType.RAM, price = 70, performanceScore = 150, wattage = 10, ramType = RamType.DDR5, ramCapacityGB = 16 },
            new PCComponentData { id = "gpu_01", componentName = "RTX 4070", type = ComponentType.GPU, price = 550, performanceScore = 900, wattage = 200 },
            new PCComponentData { id = "ssd_01", componentName = "Samsung 1TB NVMe", type = ComponentType.Storage, price = 80, performanceScore = 100, wattage = 5 },
            new PCComponentData { id = "psu_01", componentName = "Cooler Master 650W", type = ComponentType.PSU, price = 70, wattage = 650 }
        };

        CheckCurrentBuild();
    }

    private void SetupValidDemoOrder()
    {
        currentOrder = new CustomerOrder
        {
            customerName = "Le Hoang (Streamer)",
            budget = 1200,
            requiredPerformanceScore = 1600,
            requiredRamGB = 16,
            note = "Smooth 1440p gaming PC"
        };

        installedComponents = new List<PCComponentData>
        {
            new PCComponentData { id = "case_01", componentName = "Case Lian Li", type = ComponentType.Case, price = 90, wattage = 0 },
            new PCComponentData { id = "cpu_01", componentName = "Intel Core i5-13400F", type = ComponentType.CPU, price = 200, performanceScore = 600, wattage = 65, cpuSocket = CpuSocket.LGA1700 },
            new PCComponentData { id = "mb_01", componentName = "MSI B760M Pro (LGA1700)", type = ComponentType.Motherboard, price = 140, performanceScore = 100, wattage = 30, cpuSocket = CpuSocket.LGA1700, ramType = RamType.DDR4 },
            new PCComponentData { id = "ram_01", componentName = "Kingston Fury 16GB DDR4", type = ComponentType.RAM, price = 50, performanceScore = 150, wattage = 10, ramType = RamType.DDR4, ramCapacityGB = 16 },
            new PCComponentData { id = "gpu_01", componentName = "NVIDIA RTX 4060 Ti", type = ComponentType.GPU, price = 400, performanceScore = 800, wattage = 160 },
            new PCComponentData { id = "ssd_01", componentName = "WD Black 1TB NVMe", type = ComponentType.Storage, price = 80, performanceScore = 100, wattage = 5 },
            new PCComponentData { id = "psu_01", componentName = "Corsair RM750e (750W)", type = ComponentType.PSU, price = 100, wattage = 750 }
        };
    }
}
