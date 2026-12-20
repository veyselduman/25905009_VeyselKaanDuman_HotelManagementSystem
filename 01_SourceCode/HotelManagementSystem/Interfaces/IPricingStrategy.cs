using HotelManagementSystem.Models;

namespace HotelManagementSystem.Interfaces
{
    /// <summary>
    /// Ücretlendirme stratejisi arayüzü (OCP ve Çok Biçimlilik).
    /// Yeni bir indirim veya sezon fiyatlandırması eklemek için mevcut servis kodu değiştirilmez.
    /// </summary>
    public interface IPricingStrategy
    {
        string StrategyName { get; }
        decimal CalculateTotal(
            Room room,
            RoomType roomType,
            Customer customer,
            DateTime checkIn,
            DateTime checkOut,
            out decimal baseAmount,
            out decimal discountAmount);
    }
}
