using System;

namespace TechStoreSimulator
{
    public class SalesService
    {
        readonly ProductService products;
        readonly FinanceService finance;

        public SalesService(ProductService products, FinanceService finance)
        {
            this.products = products ?? throw new ArgumentNullException(nameof(products));
            this.finance = finance ?? throw new ArgumentNullException(nameof(finance));
        }

        public bool TrySell(string productId, int quantity, out Order order, out string error)
        {
            return TrySell(productId, quantity, int.MaxValue, out order, out error);
        }

        public bool TrySell(string productId, int quantity, int customerBudget, out Order order, out string error)
        {
            order = null;
            if (quantity <= 0) { error = "Quantity must be greater than zero."; return false; }
            if (!products.TryGet(productId, out Product product)) { error = "Product not found."; return false; }
            if (product.price <= 0) { error = "Invalid product price."; return false; }
            if (product.stock < quantity) { error = "Product is out of stock."; return false; }
            if ((long)product.price * quantity > int.MaxValue) { error = "Total exceeds the limit."; return false; }

            int total = product.price * quantity;
            if (customerBudget < total) { error = "Customer has insufficient funds."; return false; }
            if (!products.TryRemoveStock(productId, quantity)) { error = "Cannot update stock."; return false; }
            if (!finance.TryRecordSale(total))
            {
                // Restore stock if finance rejects the transaction.
                product.stock += quantity;
                error = "Cannot record revenue.";
                return false;
            }

            order = new Order { id = Guid.NewGuid().ToString("N"), total = total, completed = true };
            error = "Transaction completed.";
            return true;
        }
    }
}
