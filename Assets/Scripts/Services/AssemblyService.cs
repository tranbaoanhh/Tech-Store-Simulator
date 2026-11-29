using System;
using System.Collections.Generic;
using System.Linq;

namespace TechStoreSimulator
{
    /// <summary>Validates a selected PC build without changing money or stock.</summary>
    public class AssemblyService
    {
        public AssemblyValidationResult ValidateBuild(
            PCConfiguration configuration,
            ProductService productService,
            IReadOnlyList<Component> componentMetadata,
            int budget)
        {
            var result = new AssemblyValidationResult();

            if (configuration == null)
            {
                result.errors.Add("Chua co cau hinh PC.");
                return Finish(result);
            }

            if (productService == null)
            {
                result.errors.Add("Chua ket noi ProductService de tra cuu linh kien.");
                return Finish(result);
            }

            if (budget < 0)
                result.errors.Add("Ngan sach khong hop le.");

            var selected = new[]
            {
                new Selection("CPU", configuration.cpuId, new[] { "Processor", "CPU" }),
                new Selection("Mainboard", configuration.mainboardId, new[] { "Motherboard", "Mainboard" }),
                new Selection("RAM", configuration.ramId, new[] { "Memory", "RAM" }),
                new Selection("GPU", configuration.gpuId, new[] { "Graphics Card", "GPU", "Graphics" }),
                new Selection("SSD", configuration.ssdId, new[] { "Storage", "SSD" })
            };

            long totalPrice = 0;
            foreach (Selection selection in selected)
            {
                if (string.IsNullOrWhiteSpace(selection.productId))
                {
                    result.errors.Add("Chua chon " + selection.partName + ".");
                    continue;
                }

                if (!productService.TryGet(selection.productId.Trim(), out Product product) || product == null)
                {
                    result.errors.Add(selection.partName + " khong ton tai trong danh muc san pham.");
                    continue;
                }

                if (product.price < 0)
                    result.errors.Add(selection.partName + " co gia khong hop le.");
                else
                    totalPrice += product.price;

                if (product.stock <= 0)
                    result.errors.Add(selection.partName + " da het hang.");

                if (!selection.categories.Any(category => string.Equals(
                        category, product.category, StringComparison.OrdinalIgnoreCase)))
                {
                    result.errors.Add(selection.partName + " dang chon sai loai linh kien (" + product.category + ").");
                }

            }

            result.totalPrice = totalPrice > int.MaxValue ? int.MaxValue : (int)totalPrice;
            if (totalPrice > int.MaxValue)
                result.errors.Add("Tong gia cau hinh vuot gioi han ho tro.");
            else if (budget >= 0 && totalPrice > budget)
                result.errors.Add("Vuot ngan sach: tong gia " + totalPrice + " VND, ngan sach " + budget + " VND.");

            ValidateSocket(configuration.cpuId, configuration.mainboardId, componentMetadata, result);

            return Finish(result);
        }

        private static void ValidateSocket(
            string cpuId,
            string mainboardId,
            IReadOnlyList<Component> metadata,
            AssemblyValidationResult result)
        {
            if (string.IsNullOrWhiteSpace(cpuId) || string.IsNullOrWhiteSpace(mainboardId))
                return; // Missing selections are already reported above.

            Component cpu = FindMetadata(metadata, cpuId.Trim());
            Component mainboard = FindMetadata(metadata, mainboardId.Trim());
            if (cpu == null || mainboard == null || string.IsNullOrWhiteSpace(cpu.socket) || string.IsNullOrWhiteSpace(mainboard.socket))
            {
                result.errors.Add("Thieu du lieu socket de kiem tra tuong thich CPU va Mainboard.");
                return;
            }

            if (!string.Equals(cpu.socket.Trim(), mainboard.socket.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                result.errors.Add("Lech socket: CPU (" + cpu.socket + ") khong tuong thich Mainboard (" + mainboard.socket + ").");
            }
        }

        private static Component FindMetadata(IReadOnlyList<Component> metadata, string productId)
        {
            if (metadata == null)
                return null;

            return metadata.FirstOrDefault(component => component != null &&
                string.Equals(component.id, productId, StringComparison.OrdinalIgnoreCase));
        }

        private static AssemblyValidationResult Finish(AssemblyValidationResult result)
        {
            result.isValid = result.errors.Count == 0;
            return result;
        }

        private sealed class Selection
        {
            public readonly string partName;
            public readonly string productId;
            public readonly string[] categories;

            public Selection(string partName, string productId, string[] categories)
            {
                this.partName = partName;
                this.productId = productId;
                this.categories = categories;
            }
        }
    }

    public class AssemblyValidationResult
    {
        public bool isValid;
        public int totalPrice;
        public readonly List<string> errors = new List<string>();
    }
}
