using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;

namespace HotelManagementSystem.Models
{
    public class Payment : IEntity
    {
        private decimal _amount;

        public int Id { get; set; }
        public int ReservationId { get; set; }
        public int? StayId { get; set; }

        public decimal Amount
        {
            get => _amount;
            set
            {
                if (value <= 0)
                    throw new BusinessRuleException("Ödeme tutarı sıfırdan büyük olmalıdır.");
                _amount = value;
            }
        }

        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public PaymentMethod Method { get; set; }
        public string PaymentDetail { get; set; }
        public string AccountNumber { get; set; }
        public string Notes { get; set; }

        public Payment(
            int reservationId,
            int? stayId,
            decimal amount,
            PaymentMethod method,
            string paymentDetail,
            string accountNumber = "",
            string notes = "")
        {
            ReservationId = reservationId;
            StayId = stayId;
            Amount = amount;
            Method = method;
            PaymentDetail = paymentDetail?.Trim() ?? string.Empty;
            AccountNumber = accountNumber?.Trim() ?? string.Empty;
            PaymentDate = DateTime.Now;
            Notes = notes?.Trim() ?? string.Empty;
        }
    }
}
