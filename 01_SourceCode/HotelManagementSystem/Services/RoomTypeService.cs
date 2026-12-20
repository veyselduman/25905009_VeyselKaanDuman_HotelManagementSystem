using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services
{
    public class RoomTypeService : IRoomTypeService
    {
        private readonly IRepository<RoomType> _roomTypeRepo;
        private readonly IRepository<Room> _roomRepo;
        private readonly IActivityNotifier _notifier;

        public RoomTypeService(
            IRepository<RoomType> roomTypeRepo,
            IRepository<Room> roomRepo,
            IActivityNotifier notifier)
        {
            _roomTypeRepo = roomTypeRepo;
            _roomRepo = roomRepo;
            _notifier = notifier;
        }

        public List<RoomType> GetAll() => _roomTypeRepo.GetAll().OrderByDescending(x => (int)x.Tier).ThenBy(x => x.TypeName).ToList();

        public RoomType GetById(int id) => _roomTypeRepo.GetById(id);

        public RoomType Add(RoomType roomType)
        {
            if (_roomTypeRepo.Find(x => x.TypeName.Equals(roomType.TypeName, StringComparison.OrdinalIgnoreCase)).Any())
                throw new BusinessRuleException($"'{roomType.TypeName}' adında bir oda türü zaten mevcut.");

            var created = _roomTypeRepo.Add(roomType);
            _notifier.Publish("Oda Türü", $"Yeni oda türü eklendi: {created.TypeName} ({created.BaseRate:N0} ₺)");
            return created;
        }

        public void Update(RoomType roomType)
        {
            if (_roomTypeRepo.Find(x => x.Id != roomType.Id && x.TypeName.Equals(roomType.TypeName, StringComparison.OrdinalIgnoreCase)).Any())
                throw new BusinessRuleException($"'{roomType.TypeName}' adında başka bir oda türü mevcut.");

            _roomTypeRepo.Update(roomType);
            _notifier.Publish("Oda Türü", $"Oda türü güncellendi: {roomType.TypeName}");
        }

        public void Delete(int id)
        {
            var existing = _roomTypeRepo.GetById(id)
                ?? throw new BusinessRuleException("Silinecek oda türü bulunamadı.");

            if (_roomRepo.Find(r => r.RoomTypeId == id).Any())
                throw new BusinessRuleException($"'{existing.TypeName}' türüne bağlı odalar bulunduğu için silinemez.");

            _roomTypeRepo.Delete(id);
            _notifier.Publish("Oda Türü", $"Oda türü silindi: {existing.TypeName}");
        }
    }
}
