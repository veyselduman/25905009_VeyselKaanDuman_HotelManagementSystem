using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IRepository<Customer> _customerRepo;
        private readonly IRepository<Reservation> _reservationRepo;
        private readonly IRepository<Stay> _stayRepo;
        private readonly IActivityNotifier _notifier;

        public CustomerService(
            IRepository<Customer> customerRepo,
            IRepository<Reservation> reservationRepo,
            IRepository<Stay> stayRepo,
            IActivityNotifier notifier)
        {
            _customerRepo = customerRepo;
            _reservationRepo = reservationRepo;
            _stayRepo = stayRepo;
            _notifier = notifier;
        }

        public List<Customer> GetAll() => _customerRepo.GetAll().OrderBy(c => c.FullName).ToList();

        public Customer GetById(int id) => _customerRepo.GetById(id);

        public Customer Add(Customer customer)
        {
            if (_customerRepo.Find(c => c.IdentityNo.Equals(customer.IdentityNo, StringComparison.OrdinalIgnoreCase)).Any())
                throw new BusinessRuleException($"'{customer.IdentityNo}' kimlik/pasaport numarasıyla kayıtlı müşteri zaten mevcut.");

            var created = _customerRepo.Add(customer);
            _notifier.Publish("Müşteri", $"Yeni müşteri kaydedildi: {created.GetProfileSummary()}");
            return created;
        }

        public void Update(Customer customer)
        {
            if (_customerRepo.Find(c => c.Id != customer.Id && c.IdentityNo.Equals(customer.IdentityNo, StringComparison.OrdinalIgnoreCase)).Any())
                throw new BusinessRuleException($"'{customer.IdentityNo}' kimlik/pasaport numarası başka bir müşteriye ait.");

            _customerRepo.Update(customer);
            _notifier.Publish("Müşteri", $"Müşteri bilgileri güncellendi: {customer.FullName}");
        }

        public void Delete(int id)
        {
            var customer = _customerRepo.GetById(id)
                ?? throw new BusinessRuleException("Silinecek müşteri bulunamadı.");

            bool hasActiveReservation = _reservationRepo.Find(r =>
                r.CustomerId == id && (r.Status == ReservationStatus.Onaylandi || r.Status == ReservationStatus.GirisYapildi)).Any();

            bool hasActiveStay = _stayRepo.Find(s => s.CustomerId == id && s.Status == StayStatus.Aktif).Any();

            if (hasActiveReservation || hasActiveStay)
                throw new BusinessRuleException($"{customer.FullName} adlı müşterinin aktif rezervasyonu veya konaklaması bulunduğu için silinemez.");

            _customerRepo.Delete(id);
            _notifier.Publish("Müşteri", $"Müşteri kaydı silindi: {customer.FullName}");
        }

        public List<Customer> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return GetAll();
            var q = keyword.Trim();
            return GetAll().Where(c =>
                c.FullName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                c.Phone.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                c.Email.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                c.IdentityNo.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Reservation> GetCustomerReservations(int customerId) =>
            _reservationRepo.Find(r => r.CustomerId == customerId).OrderByDescending(r => r.CheckInDate).ToList();

        public List<Stay> GetCustomerStays(int customerId) =>
            _stayRepo.Find(s => s.CustomerId == customerId).OrderByDescending(s => s.ActualCheckIn).ToList();
    }
}
