using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;

namespace HotelManagementSystem.Models
{
    public class Stay : IEntity
    {
        private decimal _extraCharges;

        public int Id { get; set; }
        public int ReservationId { get; set; }
        public int CustomerId { get; set; }
        public int RoomId { get; set; }
        public DateTime ActualCheckIn { get; set; }
        public DateTime? ActualCheckOut { get; set; }

        public decimal ExtraCharges
        {
            get => _extraCharges;
            set
            {
                if (value < 0)
                    throw new BusinessRuleException("Ek ücret sıfırdan küçük olamaz.");
                _extraCharges = value;
            }
        }

        public string ExtraChargeNotes { get; set; } = string.Empty;
        public StayStatus Status { get; set; } = StayStatus.Aktif;

        public Stay(int reservationId, int customerId, int roomId, DateTime actualCheckIn)
        {
            ReservationId = reservationId;
            CustomerId = customerId;
            RoomId = roomId;
            ActualCheckIn = actualCheckIn;
            Status = StayStatus.Aktif;
        }
    }
}
