using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services
{
    public class StayService : IStayService
    {
        private readonly IRepository<Stay> _stayRepo;
        private readonly IRepository<Reservation> _reservationRepo;
        private readonly IRepository<Room> _roomRepo;
        private readonly IRepository<Customer> _customerRepo;
        private readonly IActivityNotifier _notifier;

        public StayService(
            IRepository<Stay> stayRepo,
            IRepository<Reservation> reservationRepo,
            IRepository<Room> roomRepo,
            IRepository<Customer> customerRepo,
            IActivityNotifier notifier)
        {
            _stayRepo = stayRepo;
            _reservationRepo = reservationRepo;
            _roomRepo = roomRepo;
            _customerRepo = customerRepo;
            _notifier = notifier;
        }

        public List<Stay> GetAll() => _stayRepo.GetAll().OrderByDescending(s => s.Id).ToList();

        public List<Stay> GetActiveStays() => _stayRepo.Find(s => s.Status == StayStatus.Aktif).OrderByDescending(s => s.ActualCheckIn).ToList();

        public Stay GetByReservationId(int reservationId) => _stayRepo.Find(s => s.ReservationId == reservationId).FirstOrDefault();

        public Stay CheckIn(int reservationId)
        {
            var reservation = _reservationRepo.GetById(reservationId)
                ?? throw new BusinessRuleException("Check-in yapılacak rezervasyon bulunamadı.");

            if (reservation.Status != ReservationStatus.Onaylandi)
                throw new BusinessRuleException("Yalnızca 'Onaylandı' durumundaki rezervasyonlar için check-in yapılabilir.");

            var room = _roomRepo.GetById(reservation.RoomId)
                ?? throw new BusinessRuleException("Rezervasyona bağlı oda bulunamadı.");

            if (room.Status == RoomStatus.Dolu)
                throw new BusinessRuleException($"{room.DisplayTitle} odası şu anda başka bir konaklama nedeniyle Dolu.");

            if (room.Status == RoomStatus.Bakimda)
                throw new BusinessRuleException($"{room.DisplayTitle} odası Bakımda olduğu için check-in yapılamaz.");

            var stay = new Stay(reservation.Id, reservation.CustomerId, reservation.RoomId, DateTime.Now);
            var created = _stayRepo.Add(stay);

            reservation.Status = ReservationStatus.GirisYapildi;
            _reservationRepo.Update(reservation);

            room.Status = RoomStatus.Dolu;
            _roomRepo.Update(room);

            var customer = _customerRepo.GetById(reservation.CustomerId);
            _notifier.Publish("Check-In", $"{customer?.FullName ?? "Müşteri"} -> {room.DisplayTitle} giriş yaptı (Konaklama #{created.Id}).");
            return created;
        }

        public void AddExtraCharge(int stayId, decimal amount, string note)
        {
            if (amount <= 0)
                throw new BusinessRuleException("Ek ücret sıfırdan büyük olmalıdır.");

            var stay = _stayRepo.GetById(stayId)
                ?? throw new BusinessRuleException("Konaklama kaydı bulunamadı.");

            if (stay.Status != StayStatus.Aktif)
                throw new BusinessRuleException("Yalnızca aktif konaklamalara ek ücret eklenebilir.");

            stay.ExtraCharges += amount;
            string item = string.IsNullOrWhiteSpace(note) ? $"Ek Hizmet ({amount:N0} ₺)" : $"{note.Trim()} ({amount:N0} ₺)";
            stay.ExtraChargeNotes = string.IsNullOrWhiteSpace(stay.ExtraChargeNotes)
                ? item
                : $"{stay.ExtraChargeNotes}; {item}";

            _stayRepo.Update(stay);
            _notifier.Publish("Ek Ücret", $"Konaklama #{stay.Id} için {amount:N0} ₺ ek ücret işlendi ({note}).");
        }

        public Stay CheckOut(int stayId, RoomStatus postCheckOutRoomStatus)
        {
            if (postCheckOutRoomStatus != RoomStatus.Musait && postCheckOutRoomStatus != RoomStatus.Bakimda)
                throw new BusinessRuleException("Check-out sonrası oda yalnızca 'Müsait' veya 'Bakımda' durumuna alınabilir.");

            var stay = _stayRepo.GetById(stayId)
                ?? throw new BusinessRuleException("Konaklama kaydı bulunamadı.");

            if (stay.Status != StayStatus.Aktif)
                throw new BusinessRuleException("Bu konaklama zaten tamamlanmış.");

            stay.ActualCheckOut = DateTime.Now;
            stay.Status = StayStatus.Tamamlandi;
            _stayRepo.Update(stay);

            var reservation = _reservationRepo.GetById(stay.ReservationId);
            if (reservation != null)
            {
                reservation.Status = ReservationStatus.Tamamlandi;
                _reservationRepo.Update(reservation);
            }

            var room = _roomRepo.GetById(stay.RoomId);
            RoomStatus finalRoomStatus = postCheckOutRoomStatus;
            if (room != null)
            {
                // İleri tarihli onaylı başka bir rezervasyon varsa ve bakım seçilmediyse durum tutarlılığı için Rezerve yapılır
                if (postCheckOutRoomStatus == RoomStatus.Musait)
                {
                    bool hasUpcomingReservation = _reservationRepo.Find(r =>
                        r.RoomId == room.Id &&
                        r.Id != stay.ReservationId &&
                        r.Status == ReservationStatus.Onaylandi).Any();

                    if (hasUpcomingReservation)
                        finalRoomStatus = RoomStatus.Rezerve;
                }

                room.Status = finalRoomStatus;
                _roomRepo.Update(room);
            }

            var customer = _customerRepo.GetById(stay.CustomerId);
            _notifier.Publish("Check-Out", $"{customer?.FullName ?? "Müşteri"} -> {room?.DisplayTitle} çıkış yaptı. Oda: {ValidationHelper.FormatRoomStatus(finalRoomStatus)}.");
            return stay;
        }
    }
}
