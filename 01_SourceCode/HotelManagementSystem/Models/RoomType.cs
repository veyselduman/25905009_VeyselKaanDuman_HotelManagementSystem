using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;

namespace HotelManagementSystem.Models
{
    /// <summary>
    /// Dream Kingdom Resort'un tepe yüksekliğine göre kademeli oda türlerini temsil eder.
    /// </summary>
    public class RoomType : IEntity
    {
        private string _typeName;
        private decimal _baseRate;

        public int Id { get; set; }

        public string TypeName
        {
            get => _typeName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new BusinessRuleException("Oda türü adı boş bırakılamaz.");
                _typeName = value.Trim();
            }
        }

        public RoomTier Tier { get; set; }
        public string ElevationDescription { get; set; }
        public string Description { get; set; }

        public decimal BaseRate
        {
            get => _baseRate;
            set
            {
                if (value <= 0)
                    throw new BusinessRuleException("Taban gecelik ücret sıfırdan büyük olmalıdır.");
                _baseRate = value;
            }
        }

        public bool HasInfinityPool { get; set; }
        public bool HasStandardPool { get; set; }
        public bool HasJacuzzi { get; set; }
        public bool HasAirConditioning { get; set; }
        public bool HasScenicView { get; set; }
        public bool HasBreakfastIncluded { get; set; }

        public RoomType(
            string typeName,
            RoomTier tier,
            string elevationDescription,
            decimal baseRate,
            string description,
            bool hasInfinityPool,
            bool hasStandardPool,
            bool hasJacuzzi,
            bool hasAirConditioning,
            bool hasScenicView,
            bool hasBreakfastIncluded)
        {
            TypeName = typeName;
            Tier = tier;
            ElevationDescription = elevationDescription?.Trim() ?? string.Empty;
            BaseRate = baseRate;
            Description = description?.Trim() ?? string.Empty;
            HasInfinityPool = hasInfinityPool;
            HasStandardPool = hasStandardPool;
            HasJacuzzi = hasJacuzzi;
            HasAirConditioning = hasAirConditioning;
            HasScenicView = hasScenicView;
            HasBreakfastIncluded = hasBreakfastIncluded;
        }

        public string GetAmenitiesSummary()
        {
            var amenities = new List<string>();
            if (HasInfinityPool) amenities.Add("Sonsuzluk Havuzu");
            if (HasStandardPool) amenities.Add("Havuz");
            if (HasJacuzzi) amenities.Add("Jakuzi");
            if (HasAirConditioning) amenities.Add("Klima");
            if (HasScenicView) amenities.Add("Panoramik Manzara");
            amenities.Add(HasBreakfastIncluded ? "Odaya Kahvaltı Dahil" : "Odaya Kahvaltı Hariç");
            return string.Join(" • ", amenities);
        }

        public override string ToString() => $"{TypeName} (Kat {(int)Tier})";
    }
}
