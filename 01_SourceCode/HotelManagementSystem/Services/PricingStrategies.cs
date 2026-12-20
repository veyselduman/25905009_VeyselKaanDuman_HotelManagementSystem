using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services
{
    /// <summary>
    /// Standart fiyatlandırma stratejisi: gecelik ücret × gece sayısı.
    /// </summary>
    public class StandardPricingStrategy : IPricingStrategy
    {
        public string StrategyName => "Standart Tarife";

        public decimal CalculateTotal(Room room, RoomType roomType, Customer customer, DateTime checkIn, DateTime checkOut, out decimal baseAmount, out decimal discountAmount)
        {
            int nights = Math.Max(1, (checkOut.Date - checkIn.Date).Days);
            baseAmount = room.NightlyRate * nights;
            discountAmount = 0m;
            return baseAmount;
        }
    }

    /// <summary>
    /// VIP Konuk fiyatlandırma stratejisi: Müşterinin polimorfik GetDiscountRate() değerini uygular (%10).
    /// </summary>
    public class VipCustomerPricingStrategy : IPricingStrategy
    {
        public string StrategyName => "VIP Konuk İndirimi (%10)";

        public decimal CalculateTotal(Room room, RoomType roomType, Customer customer, DateTime checkIn, DateTime checkOut, out decimal baseAmount, out decimal discountAmount)
        {
            int nights = Math.Max(1, (checkOut.Date - checkIn.Date).Days);
            baseAmount = room.NightlyRate * nights;
            decimal rate = customer?.GetDiscountRate() ?? 0m;
            discountAmount = Math.Round(baseAmount * rate, 2);
            return baseAmount - discountAmount;
        }
    }

    /// <summary>
    /// 1 Haftalık Konaklama İndirimi: 7 ile 29 gece arası konaklamalarda %10 indirim uygular.
    /// </summary>
    public class WeeklyStayPricingStrategy : IPricingStrategy
    {
        public string StrategyName => "1 Haftalık Konaklama İndirimi (7+ Gece %10)";

        public decimal CalculateTotal(Room room, RoomType roomType, Customer customer, DateTime checkIn, DateTime checkOut, out decimal baseAmount, out decimal discountAmount)
        {
            int nights = Math.Max(1, (checkOut.Date - checkIn.Date).Days);
            baseAmount = room.NightlyRate * nights;
            discountAmount = nights >= 7 ? Math.Round(baseAmount * 0.10m, 2) : 0m;
            return baseAmount - discountAmount;
        }
    }

    /// <summary>
    /// 1 Aylık Konaklama İndirimi: 30 gece ve üzeri konaklamalarda %25 indirim uygular.
    /// OCP: Yeni indirim kuralları mevcut servisleri değiştirmeden sisteme eklenir.
    /// </summary>
    public class MonthlyStayPricingStrategy : IPricingStrategy
    {
        public string StrategyName => "1 Aylık Konaklama İndirimi (30+ Gece %25)";

        public decimal CalculateTotal(Room room, RoomType roomType, Customer customer, DateTime checkIn, DateTime checkOut, out decimal baseAmount, out decimal discountAmount)
        {
            int nights = Math.Max(1, (checkOut.Date - checkIn.Date).Days);
            baseAmount = room.NightlyRate * nights;
            discountAmount = nights >= 30 ? Math.Round(baseAmount * 0.25m, 2) : 0m;
            return baseAmount - discountAmount;
        }
    }

    /// <summary>
    /// Konaklama süresi (30+ gün %25, 7+ gün %10) ve müşteri segmentine göre uygun stratejiyi seçer.
    /// </summary>
    public class PricingStrategySelector
    {
        private readonly IPricingStrategy _standard;
        private readonly IPricingStrategy _vip;
        private readonly IPricingStrategy _weekly;
        private readonly IPricingStrategy _monthly;

        public PricingStrategySelector(
            IPricingStrategy standard = null,
            IPricingStrategy vip = null,
            IPricingStrategy weekly = null,
            IPricingStrategy monthly = null)
        {
            _standard = standard ?? new StandardPricingStrategy();
            _vip = vip ?? new VipCustomerPricingStrategy();
            _weekly = weekly ?? new WeeklyStayPricingStrategy();
            _monthly = monthly ?? new MonthlyStayPricingStrategy();
        }

        public IPricingStrategy Select(Customer customer, DateTime checkIn, DateTime checkOut)
        {
            int nights = Math.Max(1, (checkOut.Date - checkIn.Date).Days);
            if (nights >= 30)
                return _monthly;
            if (nights >= 7)
                return _weekly;
            if (customer != null && customer.GetDiscountRate() > 0m)
                return _vip;
            return _standard;
        }
    }
}
