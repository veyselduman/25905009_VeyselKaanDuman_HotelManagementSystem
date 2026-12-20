using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services
{
    /// <summary>
    /// Tüm Dashboard özetlerini ve raporları LINQ ile bellek içi koleksiyonlardan dinamik hesaplar.
    /// </summary>
    public class ReportService : IReportService
    {
        private readonly IRepository<Room> _roomRepo;
        private readonly IRepository<RoomType> _roomTypeRepo;
        private readonly IRepository<Customer> _customerRepo;
        private readonly IRepository<Reservation> _reservationRepo;
        private readonly IRepository<Stay> _stayRepo;
        private readonly IRepository<Payment> _paymentRepo;

        public ReportService(
            IRepository<Room> roomRepo,
            IRepository<RoomType> roomTypeRepo,
            IRepository<Customer> customerRepo,
            IRepository<Reservation> reservationRepo,
            IRepository<Stay> stayRepo,
            IRepository<Payment> paymentRepo)
        {
            _roomRepo = roomRepo;
            _roomTypeRepo = roomTypeRepo;
            _customerRepo = customerRepo;
            _reservationRepo = reservationRepo;
            _stayRepo = stayRepo;
            _paymentRepo = paymentRepo;
        }

        public DashboardSummary GetDashboardSummary()
        {
            var rooms = _roomRepo.GetAll();
            var reservations = _reservationRepo.GetAll();
            var stays = _stayRepo.GetAll();
            var payments = _paymentRepo.GetAll();
            var today = DateTime.Today;

            return new DashboardSummary
            {
                TotalRooms = rooms.Count,
                AvailableRooms = rooms.Count(r => r.Status == RoomStatus.Musait),
                ReservedRooms = rooms.Count(r => r.Status == RoomStatus.Rezerve),
                OccupiedRooms = rooms.Count(r => r.Status == RoomStatus.Dolu),
                MaintenanceRooms = rooms.Count(r => r.Status == RoomStatus.Bakimda),
                TotalCustomers = _customerRepo.GetAll().Count,
                ActiveReservations = reservations.Count(r => r.Status == ReservationStatus.Onaylandi || r.Status == ReservationStatus.GirisYapildi),
                ActiveStays = stays.Count(s => s.Status == StayStatus.Aktif),
                TodayCheckIns = reservations.Count(r => r.CheckInDate.Date == today && r.Status != ReservationStatus.IptalEdildi),
                TodayCheckOuts = reservations.Count(r => r.CheckOutDate.Date == today && r.Status != ReservationStatus.IptalEdildi),
                TotalCollectedRevenue = payments.Sum(p => p.Amount)
            };
        }

        public List<Reservation> GetReservationsByDateRange(DateTime startDate, DateTime endDate)
        {
            return _reservationRepo.GetAll()
                .Where(r => r.CheckInDate.Date <= endDate.Date && r.CheckOutDate.Date >= startDate.Date)
                .OrderBy(r => r.CheckInDate)
                .ToList();
        }

        public List<RoomStatusReportItem> GetRoomStatusDistribution()
        {
            var rooms = _roomRepo.GetAll();
            return Enum.GetValues<RoomStatus>()
                .Select(status =>
                {
                    var matching = rooms.Where(r => r.Status == status).OrderByDescending(r => r.FloorLevel).ToList();
                    return new RoomStatusReportItem
                    {
                        StatusName = ValidationHelper.FormatRoomStatus(status),
                        RoomCount = matching.Count,
                        RoomNames = matching.Any() ? string.Join(", ", matching.Select(m => m.DisplayTitle)) : "-"
                    };
                })
                .ToList();
        }

        public List<RoomTypeRevenueReportItem> GetRevenueByRoomType()
        {
            var roomTypes = _roomTypeRepo.GetAll().OrderByDescending(rt => (int)rt.Tier).ToList();
            var rooms = _roomRepo.GetAll();
            var reservations = _reservationRepo.GetAll().Where(r => r.Status != ReservationStatus.IptalEdildi).ToList();
            var payments = _paymentRepo.GetAll();

            return roomTypes.Select(rt =>
            {
                var typeRoomIds = rooms.Where(r => r.RoomTypeId == rt.Id).Select(r => r.Id).ToHashSet();
                var typeRes = reservations.Where(res => typeRoomIds.Contains(res.RoomId)).ToList();
                var typeResIds = typeRes.Select(res => res.Id).ToHashSet();
                decimal collected = payments.Where(p => typeResIds.Contains(p.ReservationId)).Sum(p => p.Amount);

                return new RoomTypeRevenueReportItem
                {
                    RoomTypeName = rt.TypeName,
                    TierLevel = (int)rt.Tier,
                    RoomCount = typeRoomIds.Count,
                    ReservationCount = typeRes.Count,
                    TotalRevenue = collected
                };
            }).ToList();
        }
    }
}
