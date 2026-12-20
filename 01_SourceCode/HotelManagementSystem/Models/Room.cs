using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;

namespace HotelManagementSystem.Models
{
    /// <summary>
    /// Muğla ilçelerinin isimlerini taşıyan butik otel odalarını temsil eder.
    /// Tepe kat seviyesi 1 ile 4 arasındadır; oda adı sayı ve noktalama içeremez.
    /// </summary>
    public class Room : IEntity
    {
        private string _roomNumber;
        private string _districtName;
        private int _capacity;
        private decimal _nightlyRate;
        private int _floorLevel;

        public int Id { get; set; }

        public string RoomNumber
        {
            get => _roomNumber;
            set
            {
                if (!ValidationHelper.IsValidRoomNumber(value))
                    throw new BusinessRuleException("Oda numarası yalnızca rakamlardan oluşmalıdır (noktalama işareti girilemez).");
                _roomNumber = value.Trim();
            }
        }

        public string DistrictName
        {
            get => _districtName;
            set
            {
                if (!ValidationHelper.IsValidRoomName(value))
                    throw new BusinessRuleException("Oda adı yalnızca harflerden oluşmalıdır (sayı ve noktalama işareti girilemez).");
                _districtName = value.Trim();
            }
        }

        public int RoomTypeId { get; set; }

        public int FloorLevel
        {
            get => _floorLevel;
            set
            {
                if (value < 1 || value > 4)
                    throw new BusinessRuleException("Tepe kat seviyesi en fazla 4 olabilir (1 ile 4 arasında giriniz).");
                _floorLevel = value;
            }
        }

        public int Capacity
        {
            get => _capacity;
            set
            {
                if (value < 1 || value > 10)
                    throw new BusinessRuleException("Oda kapasitesi 1 ile 10 kişi arasında olmalıdır.");
                _capacity = value;
            }
        }

        public decimal NightlyRate
        {
            get => _nightlyRate;
            set
            {
                if (value <= 0)
                    throw new BusinessRuleException("Gecelik ücret sıfırdan büyük olmalıdır.");
                _nightlyRate = value;
            }
        }

        public RoomStatus Status { get; set; } = RoomStatus.Musait;
        public string SpecialNotes { get; set; }

        public Room(
            string roomNumber,
            string districtName,
            int roomTypeId,
            int floorLevel,
            int capacity,
            decimal nightlyRate,
            RoomStatus status = RoomStatus.Musait,
            string specialNotes = "")
        {
            RoomNumber = roomNumber;
            DistrictName = districtName;
            RoomTypeId = roomTypeId;
            FloorLevel = floorLevel;
            Capacity = capacity;
            NightlyRate = nightlyRate;
            Status = status;
            SpecialNotes = specialNotes?.Trim() ?? string.Empty;
        }

        public string DisplayTitle => $"{RoomNumber} - {DistrictName}";

        public override string ToString() => $"{RoomNumber} - {DistrictName} (Kat {FloorLevel} | {Capacity} Kişi | {NightlyRate:N0} ₺)";
    }
}
