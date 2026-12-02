using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TechStoreSimulator
{
    public sealed class PcBuildTicket
    {
        public string id;
        public CustomerOrder order;
        public CustomerAI owner;
        public bool completed;
        public bool cancelled;
    }

    public sealed partial class BusinessCampaign
    {
        static readonly string[] PcBuildProductIds={"cpu","mainboard","ram","gpu","ssd","psu","case"};
        float MarketMultiplier => Data.marketCostMultiplier > 0f ? Data.marketCostMultiplier : 1f;
        public string MarketHeadline => string.IsNullOrWhiteSpace(Data.marketHeadline) ? "Thị trường ổn định — giá nhập giữ nguyên" : Data.marketHeadline;
        PcBuildTicket activePcBuildTicket;
        public PcBuildTicket ActivePcBuildTicket=>activePcBuildTicket;

        public bool TryBeginPcBuildOrder(CustomerAI owner,out PcBuildTicket ticket)
        {
            ticket=null;
            var furniture=GetComponent<FurnitureShop>();
            float chance=Mathf.Clamp01(balance.pcBuildOrderChance);
            if(!Data.started||!Data.open||owner==null||activePcBuildTicket!=null||!furniture||!furniture.AssemblyTableAnchor||chance<=0f||!PcBuildProductIds.All(CanAccessProduct))return false;
            if(chance<1f&&UnityEngine.Random.value>=chance)return false;

            int profile=UnityEngine.Random.Range(0,3);
            int budget;
            int performance;
            int ram;
            string note;
            switch(profile)
            {
                case 0:
                    budget=UnityEngine.Random.Range(22000000,27000001);
                    performance=1600;
                    ram=16;
                    note="Máy chơi game cân bằng, RAM tối thiểu 16 GB.";
                    break;
                case 1:
                    budget=UnityEngine.Random.Range(20000000,24000001);
                    performance=1400;
                    ram=8;
                    note="Máy văn phòng nhanh, tiết kiệm điện.";
                    break;
                default:
                    budget=UnityEngine.Random.Range(26000000,32000001);
                    performance=1800;
                    ram=16;
                    note="Máy làm nội dung và chỉnh sửa video, RAM tối thiểu 16 GB.";
                    break;
            }

            ticket=new PcBuildTicket
            {
                id=Guid.NewGuid().ToString("N"),
                owner=owner,
                order=new CustomerOrder
                {
                    customerName=owner.DisplayName,
                    budget=budget,
                    requiredPerformanceScore=performance,
                    requiredRamGB=ram,
                    note=note
                }
            };
            activePcBuildTicket=ticket;
            Tell(ticket.order.customerName+" muốn đặt một bộ PC: "+note);
            return true;
        }

        public void CancelPcBuildOrder(PcBuildTicket ticket)
        {
            if(ticket==null||ticket.completed||ticket.cancelled)return;
            ticket.cancelled=true;
            if(activePcBuildTicket==ticket)activePcBuildTicket=null;
        }

        public int MarketCost(string productId)
        {
            var offer = Offer(productId);
            if (offer == null) return 0;
            float multiplier = string.Equals(productId, Data.marketProductId, StringComparison.OrdinalIgnoreCase) ? MarketMultiplier : 1f;
            return (int)Math.Min(int.MaxValue, Math.Max(1d, Math.Round((double)offer.cost * multiplier)));
        }

        public int MarketReferencePrice(string productId)
        {
            var offer = Offer(productId);
            if (offer == null) return 0;
            float multiplier = string.Equals(productId, Data.marketProductId, StringComparison.OrdinalIgnoreCase) ? MarketMultiplier : 1f;
            return (int)Math.Min(int.MaxValue, Math.Max(1d, Math.Round((double)offer.retail * multiplier)));
        }

        void RollMarketEvent()
        {
            int roll = UnityEngine.Random.Range(0, 100);
            if (roll < 35)
            {
                Data.marketProductId = "";
                Data.marketCostMultiplier = 1f;
                Data.marketHeadline = "Thị trường ổn định — giá nhập giữ nguyên";
                return;
            }

            if (roll < 55)
            {
                Data.marketProductId = "gpu";
                Data.marketCostMultiplier = 1.2f;
                Data.marketHeadline = "Thiếu nguồn cung card đồ họa — giá nhập GPU tăng 20%";
            }
            else if (roll < 75)
            {
                Data.marketProductId = "ram";
                Data.marketCostMultiplier = .85f;
                Data.marketHeadline = "Khuyến mãi bộ nhớ — giá nhập RAM giảm 15%";
            }
            else if (roll < 90)
            {
                Data.marketProductId = "cpu";
                Data.marketCostMultiplier = 1.12f;
                Data.marketHeadline = "Nhu cầu bộ xử lý tăng — giá nhập CPU tăng 12%";
            }
            else
            {
                Data.marketProductId = "ssd";
                Data.marketCostMultiplier = .9f;
                Data.marketHeadline = "Đợt giảm giá ổ cứng — giá nhập SSD giảm 10%";
            }
        }

        public bool HireCashier()
        {
            if (!Data.started || Data.cashierHired) return false;
            int cost = Mathf.Max(0, balance.cashierHireCost);
            if (!Manager.TryDebit(cost, "Thuê nhân viên thu ngân."))
            {
                Tell("Không đủ tiền để thuê thu ngân.");
                return false;
            }
            Data.cashierHired = true;
            Data.expenses += cost;
            Tell("Đã thuê thu ngân. Nhân viên sẽ tự quét và thanh toán khi khách tới quầy.");
            return true;
        }

        void ProcessCashier(float deltaTime)
        {
            var ticket = Front;
            if (!Data.cashierHired || ticket == null || !AtCounter(ticket))
            {
                cashierServiceTimer = 0f;
                return;
            }

            cashierServiceTimer += deltaTime;
            if (cashierServiceTimer < 1.1f) return;
            cashierServiceTimer = 0f;
            if (!ticket.scanned && !Scan()) return;
            if (!ticket.received && !Receive()) return;
            var product = Manager.Products.GetProduct(ticket.productId);
            if (product != null)
            {
                if(ticket.card)PayCard(product.price);
                else Pay(ticket.tender-product.price);
            }
        }

        public bool CompletePcBuild(IReadOnlyList<PCComponentData> parts, CustomerOrder order, out string message)
        {
            return CompletePcBuild(parts,order,null,out message);
        }

        public bool CompletePcBuild(IReadOnlyList<PCComponentData> parts, CustomerOrder order, string ticketId, out string message)
        {
            message = "Đơn lắp PC không hợp lệ.";
            if (!Data.started || parts == null || order == null || parts.Count == 0) return false;
            if(ticketId!=null&&(activePcBuildTicket==null||activePcBuildTicket.id!=ticketId||activePcBuildTicket.completed||activePcBuildTicket.cancelled||!activePcBuildTicket.owner))
            {
                message="Khách hàng đã hủy hoặc đơn lắp PC không còn hiệu lực.";
                return false;
            }
            var validation = new AssemblyService().ValidateBuild(parts.ToList(), order);
            if (!validation.isValid)
            {
                message = validation.errors.FirstOrDefault() ?? message;
                return false;
            }

            long cogs = 0;
            foreach (var part in parts)
            {
                var offer = Offer(part.id);
                if(offer==null||!CanAccessProduct(part.id))
                {
                    message="Chưa có giấy phép để sử dụng linh kiện "+part.componentName+".";
                    return false;
                }
                if(!Manager.Products.HasStock(part.id,1))
                {
                    message = "Kho không còn đủ linh kiện " + part.componentName + ".";
                    return false;
                }
                cogs += MarketCost(part.id);
            }

            long saleTotal = (long)validation.totalPrice + Mathf.Max(0, balance.pcAssemblyLaborFee);
            if (saleTotal > order.budget)
            {
                message = "Tổng tiền gồm công lắp ráp vượt ngân sách của khách.";
                return false;
            }
            if (saleTotal <= 0 || saleTotal > int.MaxValue || (long)Manager.Money + saleTotal > int.MaxValue || Data.costOfGoods > long.MaxValue - cogs || Data.dayCostOfGoods > long.MaxValue - cogs)
            {
                message = "Không thể ghi nhận giao dịch này.";
                return false;
            }

            var removed = new List<string>();
            foreach (var part in parts)
            {
                if (!Manager.Products.TryRemoveStock(part.id, 1))
                {
                    foreach (string id in removed) Manager.Products.AddStock(id, 1);
                    message = "Kho đã thay đổi; chưa hoàn tất đơn PC.";
                    return false;
                }
                removed.Add(part.id);
            }
            if (!Manager.Finance.TryRecordSale((int)saleTotal))
            {
                foreach (string id in removed) Manager.Products.AddStock(id, 1);
                message = "Không thể ghi nhận doanh thu đơn PC.";
                return false;
            }

            Manager.RecordStoreSale((int)saleTotal);
            Data.costOfGoods += cogs;
            Data.dayCostOfGoods += cogs;
            Data.served++;
            Unlock("first_sale");
            string progress = RegisterSaleForProgression();
            ReconcileShelves();
            RefreshDisplays();
            if(ticketId!=null)
            {
                activePcBuildTicket.completed=true;
                activePcBuildTicket=null;
            }
            message = "Đã lắp và bán PC cho " + order.customerName + " với giá " + saleTotal.ToString("N0") + " VND. Đã trừ " + parts.Count + " linh kiện khỏi kho." + progress;
            Tell(message);
            return true;
        }
    }
}
