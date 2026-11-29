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
            { result.errors.Add("Thieu cau hinh, kho hoac metadata linh kien."); return result; }
            if (budget < 0) result.errors.Add("Ngan sach khong hop le.");
            var ids = new[] { configuration.cpuId, configuration.mainboardId, configuration.ramId, configuration.gpuId, configuration.ssdId };
            var categories = new[] { new[] { "CPU", "Processor" }, new[] { "Mainboard", "Motherboard" }, new[] { "RAM", "Memory" }, new[] { "GPU", "Graphics Card", "Graphics" }, new[] { "SSD", "Storage" } };
            long total = 0;
            var selected = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < ids.Length; i++)
            {
                string id = ids[i]?.Trim();
                if (string.IsNullOrWhiteSpace(id) || !products.TryGet(id, out var product))
                { result.errors.Add("Thieu linh kien: " + categories[i][0]); continue; }
                if (!selected.Add(id)) result.errors.Add("Trung ID linh kien: " + id);
                if (product.stock <= 0) result.errors.Add("Het hang: " + id);
                if (product.price < 0) result.errors.Add("Gia khong hop le: " + id);
                else total += product.price;
                var part = metadata.FirstOrDefault(p => p != null && string.Equals(p.id, id, System.StringComparison.OrdinalIgnoreCase));
                string category = string.IsNullOrWhiteSpace(product.category) ? part?.category : product.category;
                if (!categories[i].Any(c => string.Equals(c, category, System.StringComparison.OrdinalIgnoreCase)))
                    result.errors.Add("Sai loai hoac thieu metadata: " + id);
            }
            result.totalPrice = (int)System.Math.Min(total, int.MaxValue);
            if (total > int.MaxValue) result.errors.Add("Tong gia vuot gioi han.");
            else if (total > budget) result.errors.Add("Vuot ngan sach.");
            var cpu = metadata.FirstOrDefault(p => p != null && string.Equals(p.id, configuration.cpuId?.Trim(), System.StringComparison.OrdinalIgnoreCase));
            var board = metadata.FirstOrDefault(p => p != null && string.Equals(p.id, configuration.mainboardId?.Trim(), System.StringComparison.OrdinalIgnoreCase));
            if (string.IsNullOrWhiteSpace(cpu?.socket) || string.IsNullOrWhiteSpace(board?.socket)) result.errors.Add("Thieu du lieu socket.");
            else if (!string.Equals(cpu.socket.Trim(), board.socket.Trim(), System.StringComparison.OrdinalIgnoreCase)) result.errors.Add("Lech socket CPU/Mainboard.");
            result.isValid = result.errors.Count == 0;
            return result;
        }

        public AssemblyValidationResult ValidateConfiguration(PCConfiguration configuration, IEnumerable<PCComponentData> catalog, CustomerOrder order, PCComponentData pcCase, PCComponentData psu)
        {
            if (configuration == null || catalog == null) { var invalid = new AssemblyValidationResult(); invalid.errors.Add("Thieu cau hinh hoac danh muc."); return invalid; }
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
                result.errors.Add("Chua lap bat ky linh kien nao vao thung may.");
                return result;
            }

            if (installedParts.Any(p => p == null || p.price < 0 || p.performanceScore < 0 || p.wattage < 0 || p.ramCapacityGB < 0))
            { result.errors.Add("Linh kien khong hop le."); return result; }
            foreach (var group in installedParts.GroupBy(p => p.type))
                if (group.Key != ComponentType.RAM && group.Key != ComponentType.Storage && group.Count() > 1)
                    result.errors.Add("Qua so luong linh kien: " + group.Key);
            if (order == null) result.errors.Add("Thieu don hang.");
            var cpu = installedParts.FirstOrDefault(p => p.type == ComponentType.CPU);
            var mobo = installedParts.FirstOrDefault(p => p.type == ComponentType.Motherboard);
            var gpu = installedParts.FirstOrDefault(p => p.type == ComponentType.GPU);
            var storage = installedParts.FirstOrDefault(p => p.type == ComponentType.Storage);
            var psu = installedParts.FirstOrDefault(p => p.type == ComponentType.PSU);
            var pcCase = installedParts.FirstOrDefault(p => p.type == ComponentType.Case);
            var rams = installedParts.Where(p => p.type == ComponentType.RAM).ToList();

            if (pcCase == null) result.errors.Add("Thieu Vo may (Case).");
            if (mobo == null) result.errors.Add("Thieu Bo mach chu (Motherboard).");
            if (cpu == null) result.errors.Add("Thieu Vi xu ly (CPU).");
            if (rams.Count == 0) result.errors.Add("Thieu Bo nho trong (RAM).");
            if (gpu == null) result.errors.Add("Thieu Card do hoa (GPU).");
            if (storage == null) result.errors.Add("Thieu O cung (Storage).");
            if (psu == null) result.errors.Add("Thieu Bo nguon (PSU).");

            if (cpu != null && mobo != null && cpu.cpuSocket != mobo.cpuSocket)
            {
                result.errors.Add($"Lech Socket: CPU ({cpu.cpuSocket}) khong lap vua Mainboard ({mobo.cpuSocket}).");
            }

            if (mobo != null && rams.Count > 0)
            {
                foreach (var ram in rams)
                {
                    if (ram.ramType != mobo.ramType)
                    {
                        result.errors.Add($"Sai chuan RAM: Thanh {ram.componentName} ({ram.ramType}) khong tuong thich Mainboard ({mobo.ramType}).");
                    }
                }
            }

            if (installedParts.Sum(p => (long)p.price) > int.MaxValue || installedParts.Sum(p => (long)p.performanceScore) > int.MaxValue || installedParts.Sum(p => (long)p.wattage) > int.MaxValue || rams.Sum(p => (long)p.ramCapacityGB) > int.MaxValue)
            { result.errors.Add("Thong so vuot gioi han."); return result; }
            result.totalPrice = installedParts.Sum(p => p.price);
            result.totalPerformance = installedParts.Sum(p => p.performanceScore);
            int totalRamGB = rams.Sum(r => r.ramCapacityGB);

            result.psuCapacity = psu != null ? psu.wattage : 0;
            result.totalPowerDraw = installedParts
                .Where(p => p.type != ComponentType.PSU)
                .Sum(p => p.wattage);

            if (psu != null && result.totalPowerDraw > result.psuCapacity)
            {
                result.errors.Add($"Qua tai nguon: He thong tieu thu {result.totalPowerDraw}W nhung PSU chi dap ung {result.psuCapacity}W.");
            }

            if (order != null)
            {
                if (result.totalPrice > order.budget)
                {
                    result.errors.Add($"Vuot ngan sach: Tong chi phi ${result.totalPrice} vuot muc toi da ${order.budget} cua khach.");
                }
                if (result.totalPerformance < order.requiredPerformanceScore)
                {
                    result.errors.Add($"Chua dat hieu nang: Diem cau hinh ({result.totalPerformance}) thap hon yeu cau ({order.requiredPerformanceScore}).");
                }
                if (totalRamGB < order.requiredRamGB)
                {
                    result.errors.Add($"Thieu dung luong RAM: Hien co {totalRamGB}GB, khach yeu cau toi thieu {order.requiredRamGB}GB.");
                }
            }

            result.isValid = result.errors.Count == 0;
            return result;
        }
    }
}
