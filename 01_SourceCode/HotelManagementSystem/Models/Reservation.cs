using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;

namespace HotelManagementSystem.Models
{
    public class Reservation : IEntity
    {
        private DateTime _checkInDate;
        private DateTime _checkOutDate;
        private int _guestCount;
        private decimal _totalAmount;

        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int RoomId { get; set; }

        public DateTime CheckInDate
        {
            get => _checkInDate;
            set => _checkInDate = value.Date;
        }

        public DateTime CheckOutDate
        {
            get => _checkOutDate;
            set
            {
                if (value.Date <= _checkInDate)
                    throw new BusinessRuleException("Çıkış tarihi giriş tarihinden sonra olmalıdır.");
                _checkOutDate = value.Date;
            }
        }

        public int GuestCount
        {
            get => _guestCount;
            set
            {
                if (value < 1)
                    throw new BusinessRuleException("Konuk sayısı en az 1 olmalıdır.");
                _guestCount = value;
            }
        }

        public decimal BaseAmount { get; set; }
        public decimal DiscountAmount { get; set; }

        public decimal TotalAmount
        {
            get => _totalAmount;
            set
            {
                if (value < 0)
                    throw new BusinessRuleException("Toplam tutar sıfırdan küçük olamaz.");
                _totalAmount = value;
            }
        }

        public string PricingStrategyName { get; set; }
        public ReservationStatus Status { get; set; } = ReservationStatus.Onaylandi;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int Nights => Math.Max(1, (CheckOutDate.Date - CheckInDate.Date).Days);

        public Reservation(
            int customerId,
            int roomId,
            DateTime checkInDate,
            DateTime checkOutDate,
            int guestCount,
            decimal baseAmount,
            decimal discountAmount,
            decimal totalAmount,
            string pricingStrategyName)
        {
            CustomerId = customerId;
            RoomId = roomId;
            CheckInDate = checkInDate;
            CheckOutDate = checkOutDate;
            GuestCount = guestCount;
            BaseAmount = baseAmount;
            DiscountAmount = discountAmount;
            TotalAmount = totalAmount;
            PricingStrategyName = pricingStrategyName ?? "Standart";
            Status = ReservationStatus.Onaylandi;
        }
    }
}
