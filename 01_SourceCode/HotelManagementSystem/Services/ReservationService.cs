using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IRepository<Reservation> _reservationRepo;
        private readonly IRepository<Room> _roomRepo;
        private readonly IRepository<RoomType> _roomTypeRepo;
        private readonly IRepository<Customer> _customerRepo;
        private readonly PricingStrategySelector _pricingSelector;
        private readonly IActivityNotifier _notifier;

        public ReservationService(
            IRepository<Reservation> reservationRepo,
            IRepository<Room> roomRepo,
            IRepository<RoomType> roomTypeRepo,
            IRepository<Customer> customerRepo,
            PricingStrategySelector pricingSelector,
            IActivityNotifier notifier)
        {
            _reservationRepo = reservationRepo;
            _roomRepo = roomRepo;
            _roomTypeRepo = roomTypeRepo;
            _customerRepo = customerRepo;
            _pricingSelector = pricingSelector;
            _notifier = notifier;
        }

        public List<Reservation> GetAll() => _reservationRepo.GetAll().OrderByDescending(r => r.Id).ToList();

        public Reservation GetById(int id) => _reservationRepo.GetById(id);

        public List<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut, int guestCount)
        {
            if (checkOut.Date <= checkIn.Date)
                throw new BusinessRuleException("Çıkış tarihi giriş tarihinden sonra olmalıdır.");

            if (guestCount < 1)
                throw new BusinessRuleException("Konuk sayısı en az 1 olmalıdır.");

            var rooms = _roomRepo.GetAll()
                .Where(r => r.Status != RoomStatus.Bakimda && r.Capacity >= guestCount)
                .ToList();

            var available = new List<Room>();
            foreach (var room in rooms)
            {
                if (!HasDateConflict(room.Id, checkIn.Date, checkOut.Date))
                    available.Add(room);
            }

            return available.OrderByDescending(r => r.FloorLevel).ThenBy(r => r.RoomNumber).ToList();
        }

        public decimal PreviewPrice(int roomId, int customerId, DateTime checkIn, DateTime checkOut, out decimal baseAmount, out decimal discountAmount, out string strategyName)
        {
            if (checkOut.Date <= checkIn.Date)
                throw new BusinessRuleException("Çıkış tarihi giriş tarihinden sonra olmalıdır.");

            var room = _roomRepo.GetById(roomId) ?? throw new BusinessRuleException("Seçilen oda bulunamadı.");
            var roomType = _roomTypeRepo.GetById(room.RoomTypeId);
            var customer = _customerRepo.GetById(customerId);

            IPricingStrategy strategy = _pricingSelector.Select(customer, checkIn, checkOut);
            strategyName = strategy.StrategyName;
            return strategy.CalculateTotal(room, roomType, customer, checkIn, checkOut, out baseAmount, out discountAmount);
        }

        public Reservation CreateReservation(int customerId, int roomId, DateTime checkIn, DateTime checkOut, int guestCount)
        {
            if (checkOut.Date <= checkIn.Date)
                throw new BusinessRuleException("Çıkış tarihi giriş tarihinden sonra olmalıdır.");

            var customer = _customerRepo.GetById(customerId)
                ?? throw new BusinessRuleException("Geçerli bir müşteri seçilmelidir.");

            var room = _roomRepo.GetById(roomId)
                ?? throw new BusinessRuleException("Geçerli bir oda seçilmelidir.");

            if (room.Status == RoomStatus.Bakimda)
                throw new BusinessRuleException($"{room.DisplayTitle} odası şu anda bakımda olduğu için rezervasyona kapalıdır.");

            if (guestCount < 1)
                throw new BusinessRuleException("Konuk sayısı en az 1 olmalıdır.");

            if (guestCount > room.Capacity)
                throw new BusinessRuleException($"Konuk sayısı ({guestCount}), {room.DisplayTitle} odasının kapasitesini ({room.Capacity} kişi) aşamaz.");

            if (HasDateConflict(room.Id, checkIn.Date, checkOut.Date))
                throw new BusinessRuleException($"{room.DisplayTitle} odası için {checkIn:dd.MM.yyyy} - {checkOut:dd.MM.yyyy} tarihleri arasında çakışan aktif bir rezervasyon bulunmaktadır.");

            decimal totalAmount = PreviewPrice(roomId, customerId, checkIn, checkOut, out decimal baseAmount, out decimal discountAmount, out string strategyName);

            var reservation = new Reservation(
                customerId,
                roomId,
                checkIn.Date,
                checkOut.Date,
                guestCount,
                baseAmount,
                discountAmount,
                totalAmount,
                strategyName);

            var created = _reservationRepo.Add(reservation);

            // Oda müsaitse durumunu Rezerve yap (Doluysa mevcut konaklama bitene kadar Dolu kalır)
            if (room.Status == RoomStatus.Musait)
            {
                room.Status = RoomStatus.Rezerve;
                _roomRepo.Update(room);
            }

            _notifier.Publish("Rezervasyon", $"#{created.Id} oluşturuldu: {customer.FullName} -> {room.DisplayTitle} ({created.Nights} gece, {created.TotalAmount:N0} ₺)");
            return created;
        }

        public void CancelReservation(int reservationId)
        {
            var reservation = _reservationRepo.GetById(reservationId)
                ?? throw new BusinessRuleException("İptal edilecek rezervasyon bulunamadı.");

            if (reservation.Status != ReservationStatus.Onaylandi)
                throw new BusinessRuleException("Yalnızca 'Onaylandı' durumundaki rezervasyonlar iptal edilebilir.");

            reservation.Status = ReservationStatus.IptalEdildi;
            _reservationRepo.Update(reservation);

            // Odanın başka aktif rezervasyonu yoksa ve Dolu/Bakımda değilse Müsait yap
            var room = _roomRepo.GetById(reservation.RoomId);
            if (room != null && room.Status == RoomStatus.Rezerve)
            {
                bool hasOtherActive = _reservationRepo.Find(r =>
                    r.RoomId == room.Id && r.Id != reservation.Id && r.Status == ReservationStatus.Onaylandi).Any();
                if (!hasOtherActive)
                {
                    room.Status = RoomStatus.Musait;
                    _roomRepo.Update(room);
                }
            }

            _notifier.Publish("Rezervasyon", $"Rezervasyon #{reservation.Id} iptal edildi.");
        }

        public List<Reservation> Filter(DateTime? startDate, DateTime? endDate, ReservationStatus? status, string search)
        {
            IEnumerable<Reservation> query = GetAll();

            if (startDate.HasValue)
                query = query.Where(r => r.CheckOutDate.Date >= startDate.Value.Date);

            if (endDate.HasValue)
                query = query.Where(r => r.CheckInDate.Date <= endDate.Value.Date);

            if (status.HasValue)
                query = query.Where(r => r.Status == status.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var q = search.Trim();
                query = query.Where(r =>
                {
                    var customer = _customerRepo.GetById(r.CustomerId);
                    var room = _roomRepo.GetById(r.RoomId);
                    return (customer != null && customer.FullName.Contains(q, StringComparison.OrdinalIgnoreCase)) ||
                           (room != null && (room.DistrictName.Contains(q, StringComparison.OrdinalIgnoreCase) || room.RoomNumber.Contains(q, StringComparison.OrdinalIgnoreCase))) ||
                           r.Id.ToString() == q;
                });
            }

            return query.ToList();
        }

        private bool HasDateConflict(int roomId, DateTime checkIn, DateTime checkOut)
        {
            var activeForRoom = _reservationRepo.Find(r =>
                r.RoomId == roomId &&
                (r.Status == ReservationStatus.Onaylandi || r.Status == ReservationStatus.GirisYapildi));

            return activeForRoom.Any(r => checkIn < r.CheckOutDate.Date && checkOut > r.CheckInDate.Date);
        }
    }
}
