using System.Collections.Generic;
using System.Linq;

namespace TechStoreSimulator
{
    public class AssemblyService
    {
        // PR #13 contract, adapted to the shared store service without replacing the TV4 demo.
        public AssemblyValidationResult ValidateBuild(PCConfiguration configuration, ProductService products, IReadOnlyList<Component> metadata, int budget)
        {
            var result = new AssemblyValidationResult();
            if (configuration == null || products == null || metadata == null)
            { result.errors.Add("Missing configuration, inventory or component metadata."); return result; }
            if (budget < 0) result.errors.Add("Invalid budget.");
            var ids = new[] { configuration.cpuId, configuration.mainboardId, configuration.ramId, configuration.gpuId, configuration.ssdId };
            var categories = new[] { new[] { "CPU", "Processor" }, new[] { "Mainboard", "Motherboard" }, new[] { "RAM", "Memory" }, new[] { "GPU", "Graphics Card", "Graphics" }, new[] { "SSD", "Storage" } };
            long total = 0;
            var selected = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < ids.Length; i++)
            {
                string id = ids[i]?.Trim();
                if (string.IsNullOrWhiteSpace(id) || !products.TryGet(id, out var product))
                { result.errors.Add("Missing component: " + categories[i][0]); continue; }
                if (!selected.Add(id)) result.errors.Add("Duplicate component ID: " + id);
                if (product.stock <= 0) result.errors.Add("Out of stock: " + id);
                if (product.price < 0) result.errors.Add("Invalid price: " + id);
                else total += product.price;
                var part = metadata.FirstOrDefault(p => p != null && string.Equals(p.id, id, System.StringComparison.OrdinalIgnoreCase));
                string category = string.IsNullOrWhiteSpace(product.category) ? part?.category : product.category;
                if (!categories[i].Any(c => string.Equals(c, category, System.StringComparison.OrdinalIgnoreCase)))
                    result.errors.Add("Wrong type or missing metadata: " + id);
            }
            result.totalPrice = (int)System.Math.Min(total, int.MaxValue);
            if (total > int.MaxValue) result.errors.Add("Total price exceeds the limit.");
            else if (total > budget) result.errors.Add("Over budget.");
            var cpu = metadata.FirstOrDefault(p => p != null && string.Equals(p.id, configuration.cpuId?.Trim(), System.StringComparison.OrdinalIgnoreCase));
            var board = metadata.FirstOrDefault(p => p != null && string.Equals(p.id, configuration.mainboardId?.Trim(), System.StringComparison.OrdinalIgnoreCase));
            if (string.IsNullOrWhiteSpace(cpu?.socket) || string.IsNullOrWhiteSpace(board?.socket)) result.errors.Add("Missing socket data.");
            else if (!string.Equals(cpu.socket.Trim(), board.socket.Trim(), System.StringComparison.OrdinalIgnoreCase)) result.errors.Add("CPU and motherboard sockets do not match.");
            result.isValid = result.errors.Count == 0;
            return result;
        }

        public AssemblyValidationResult ValidateConfiguration(PCConfiguration configuration, IEnumerable<PCComponentData> catalog, CustomerOrder order, PCComponentData pcCase, PCComponentData psu)
        {
            if (configuration == null || catalog == null) { var invalid = new AssemblyValidationResult(); invalid.errors.Add("Missing configuration or catalog."); return invalid; }
            var parts = new List<PCComponentData> { pcCase, psu };
            var all = catalog.Where(p => p != null).ToList();
            foreach (var id in new [] { configuration.cpuId, configuration.mainboardId, configuration.ramId, configuration.gpuId, configuration.ssdId })
                parts.Add(all.FirstOrDefault(p => p.id == id));
            return ValidateBuild(parts, order);
        }

        public AssemblyValidationResult ValidateBuild(List<PCComponentData> installedParts, CustomerOrder order)
        {
            var result = new AssemblyValidationResult();

            if (installedParts == null || installedParts.Count == 0)
            {
                result.isValid = false;
                result.errors.Add("No components installed in the case.");
                return result;
            }

            if (installedParts.Any(p => p == null || p.price < 0 || p.performanceScore < 0 || p.wattage < 0 || p.ramCapacityGB < 0))
            { result.errors.Add("Invalid component."); return result; }
            foreach (var group in installedParts.GroupBy(p => p.type))
                if (group.Key != ComponentType.RAM && group.Key != ComponentType.Storage && group.Count() > 1)
                    result.errors.Add("Too many components: " + group.Key);
            if (order == null) result.errors.Add("Missing order.");
            var cpu = installedParts.FirstOrDefault(p => p.type == ComponentType.CPU);
            var mobo = installedParts.FirstOrDefault(p => p.type == ComponentType.Motherboard);
            var gpu = installedParts.FirstOrDefault(p => p.type == ComponentType.GPU);
            var storage = installedParts.FirstOrDefault(p => p.type == ComponentType.Storage);
            var psu = installedParts.FirstOrDefault(p => p.type == ComponentType.PSU);
            var pcCase = installedParts.FirstOrDefault(p => p.type == ComponentType.Case);
            var rams = installedParts.Where(p => p.type == ComponentType.RAM).ToList();

            if (pcCase == null) result.errors.Add("Missing case.");
            if (mobo == null) result.errors.Add("Missing motherboard.");
            if (cpu == null) result.errors.Add("Missing CPU.");
            if (rams.Count == 0) result.errors.Add("Missing RAM.");
            if (gpu == null) result.errors.Add("Missing GPU.");
            if (storage == null) result.errors.Add("Missing storage.");
            if (psu == null) result.errors.Add("Missing power supply.");

            if (cpu != null && mobo != null && cpu.cpuSocket != mobo.cpuSocket)
            {
                result.errors.Add($"Socket mismatch: CPU ({cpu.cpuSocket}) does not fit motherboard ({mobo.cpuSocket}).");
            }

            if (mobo != null && rams.Count > 0)
            {
                foreach (var ram in rams)
                {
                    if (ram.ramType != mobo.ramType)
                    {
                        result.errors.Add($"RAM mismatch: {ram.componentName} ({ram.ramType}) is incompatible with motherboard ({mobo.ramType}).");
                    }
                }
            }

            if (installedParts.Sum(p => (long)p.price) > int.MaxValue || installedParts.Sum(p => (long)p.performanceScore) > int.MaxValue || installedParts.Sum(p => (long)p.wattage) > int.MaxValue || rams.Sum(p => (long)p.ramCapacityGB) > int.MaxValue)
            { result.errors.Add("Specifications exceed the limit."); return result; }
            result.totalPrice = installedParts.Sum(p => p.price);
            result.totalPerformance = installedParts.Sum(p => p.performanceScore);
            int totalRamGB = rams.Sum(r => r.ramCapacityGB);

            result.psuCapacity = psu != null ? psu.wattage : 0;
            result.totalPowerDraw = installedParts
                .Where(p => p.type != ComponentType.PSU)
                .Sum(p => p.wattage);

            if (psu != null && result.totalPowerDraw > result.psuCapacity)
            {
                result.errors.Add($"Power overload: system needs {result.totalPowerDraw}W but PSU supplies {result.psuCapacity}W.");
            }

            if (order != null)
            {
                if (result.totalPrice > order.budget)
                {
                    result.errors.Add($"Over budget: total ${result.totalPrice} exceeds the customer limit of ${order.budget}.");
                }
                if (result.totalPerformance < order.requiredPerformanceScore)
                {
                    result.errors.Add($"Insufficient performance: build score ({result.totalPerformance}) is below the requirement ({order.requiredPerformanceScore}).");
                }
                if (totalRamGB < order.requiredRamGB)
                {
                    result.errors.Add($"Insufficient RAM: installed {totalRamGB}GB, customer requires at least {order.requiredRamGB}GB.");
                }
            }

            result.isValid = result.errors.Count == 0;
            return result;
        }
    }
}
