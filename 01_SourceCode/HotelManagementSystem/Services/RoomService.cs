using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRepository<Room> _roomRepo;
        private readonly IRepository<RoomType> _roomTypeRepo;
        private readonly IRepository<Reservation> _reservationRepo;
        private readonly IRepository<Stay> _stayRepo;
        private readonly IActivityNotifier _notifier;

        public RoomService(
            IRepository<Room> roomRepo,
            IRepository<RoomType> roomTypeRepo,
            IRepository<Reservation> reservationRepo,
            IRepository<Stay> stayRepo,
            IActivityNotifier notifier)
        {
            _roomRepo = roomRepo;
            _roomTypeRepo = roomTypeRepo;
            _reservationRepo = reservationRepo;
            _stayRepo = stayRepo;
            _notifier = notifier;
        }

        public List<Room> GetAll() => _roomRepo.GetAll().OrderByDescending(r => r.FloorLevel).ThenBy(r => r.RoomNumber).ToList();

        public Room GetById(int id) => _roomRepo.GetById(id);

        public Room Add(Room room)
        {
            if (_roomTypeRepo.GetById(room.RoomTypeId) == null)
                throw new BusinessRuleException("Geçerli bir oda türü seçilmelidir.");

            if (_roomRepo.Find(r => r.RoomNumber.Equals(room.RoomNumber, StringComparison.OrdinalIgnoreCase)).Any())
                throw new BusinessRuleException($"'{room.RoomNumber}' numaralı oda zaten kayıtlı. Oda numarası benzersiz olmalıdır.");

            if (_roomRepo.Find(r => r.DistrictName.Equals(room.DistrictName, StringComparison.OrdinalIgnoreCase)).Any())
                throw new BusinessRuleException("Bu isimde oda mevcut.");

            var created = _roomRepo.Add(room);
            _notifier.Publish("Oda", $"Yeni oda eklendi: {created.DisplayTitle} (Kat {created.FloorLevel})");
            return created;
        }

        public void Update(Room room)
        {
            if (_roomTypeRepo.GetById(room.RoomTypeId) == null)
                throw new BusinessRuleException("Geçerli bir oda türü seçilmelidir.");

            if (_roomRepo.Find(r => r.Id != room.Id && r.RoomNumber.Equals(room.RoomNumber, StringComparison.OrdinalIgnoreCase)).Any())
                throw new BusinessRuleException($"'{room.RoomNumber}' numarası başka bir odada kullanılıyor.");

            if (_roomRepo.Find(r => r.Id != room.Id && r.DistrictName.Equals(room.DistrictName, StringComparison.OrdinalIgnoreCase)).Any())
                throw new BusinessRuleException("Bu isimde oda mevcut.");

            _roomRepo.Update(room);
            _notifier.Publish("Oda", $"Oda güncellendi: {room.DisplayTitle} ({ValidationHelper.FormatRoomStatus(room.Status)})");
        }

        public void Delete(int id)
        {
            var room = _roomRepo.GetById(id)
                ?? throw new BusinessRuleException("Silinecek oda bulunamadı.");

            bool hasActiveReservation = _reservationRepo.Find(r =>
                r.RoomId == id && (r.Status == ReservationStatus.Onaylandi || r.Status == ReservationStatus.GirisYapildi)).Any();

            bool hasActiveStay = _stayRepo.Find(s => s.RoomId == id && s.Status == StayStatus.Aktif).Any();

            if (hasActiveReservation || hasActiveStay)
                throw new BusinessRuleException($"{room.DisplayTitle} odasının aktif rezervasyonu veya konaklaması bulunduğu için silinemez.");

            _roomRepo.Delete(id);
            _notifier.Publish("Oda", $"Oda silindi: {room.DisplayTitle}");
        }

        public List<Room> Filter(string searchText, RoomStatus? status, int? roomTypeId)
        {
            IEnumerable<Room> query = GetAll();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var q = searchText.Trim();
                query = query.Where(r =>
                    r.RoomNumber.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    r.DistrictName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    r.SpecialNotes.Contains(q, StringComparison.OrdinalIgnoreCase));
            }

            if (status.HasValue)
                query = query.Where(r => r.Status == status.Value);

            if (roomTypeId.HasValue && roomTypeId.Value > 0)
                query = query.Where(r => r.RoomTypeId == roomTypeId.Value);

            return query.ToList();
        }

        public void UpdateStatus(int roomId, RoomStatus newStatus)
        {
            var room = _roomRepo.GetById(roomId)
                ?? throw new BusinessRuleException("Oda bulunamadı.");

            room.Status = newStatus;
            _roomRepo.Update(room);
            _notifier.Publish("Oda Durumu", $"{room.DisplayTitle} -> {ValidationHelper.FormatRoomStatus(newStatus)}");
        }
    }
}
