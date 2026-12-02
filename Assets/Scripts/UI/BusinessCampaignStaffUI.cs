namespace TechStoreSimulator
{
    public sealed partial class BusinessCampaignUI
    {
        void StaffPage()
        {
            Text("Thuê thu ngân để tự động quét hàng và thanh toán tại quầy. Lương được trừ khi kết thúc mỗi ngày.", 36, 105, 1160, 80, 25);
            Text($"THU NGÂN\nTrạng thái: {(campaign.Data.cashierHired ? "Đang làm việc" : "Chưa thuê")}\nTự quét hàng và hoàn tất thanh toán ở quầy.\nPhí thuê: {campaign.balance.cashierHireCost:N0} VND • Lương mỗi ngày: {campaign.balance.cashierDailyWage:N0} VND", 40, 220, 1100, 150, 25);
            Button(campaign.Data.cashierHired ? "Thu ngân đã được thuê" : "Thuê thu ngân", 40, 375, 540, 58, () => { campaign.HireCashier(); Render(); });
            Button("Quay lại quản lý cửa hàng", 40, 485, 540, 58, () => Show("overview"));
        }
    }
}
