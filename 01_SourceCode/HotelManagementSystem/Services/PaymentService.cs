using System.Text.RegularExpressions;
using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IRepository<Payment> _paymentRepo;
        private readonly IRepository<Reservation> _reservationRepo;
        private readonly IRepository<Stay> _stayRepo;
        private readonly IRepository<Customer> _customerRepo;
        private readonly IRepository<Room> _roomRepo;
        private readonly IActivityNotifier _notifier;

        public PaymentService(
            IRepository<Payment> paymentRepo,
            IRepository<Reservation> reservationRepo,
            IRepository<Stay> stayRepo,
            IRepository<Customer> customerRepo,
            IRepository<Room> roomRepo,
            IActivityNotifier notifier)
        {
            _paymentRepo = paymentRepo;
            _reservationRepo = reservationRepo;
            _stayRepo = stayRepo;
            _customerRepo = customerRepo;
            _roomRepo = roomRepo;
            _notifier = notifier;
        }

        public List<Payment> GetAll() => _paymentRepo.GetAll().OrderByDescending(p => p.PaymentDate).ToList();

        public List<Payment> GetByReservationId(int reservationId) =>
            _paymentRepo.Find(p => p.ReservationId == reservationId).OrderByDescending(p => p.PaymentDate).ToList();

        public ReservationPaymentSummary GetPaymentSummary(int reservationId)
        {
            var reservation = _reservationRepo.GetById(reservationId)
                ?? throw new BusinessRuleException("Rezervasyon bulunamadı.");

            var stay = _stayRepo.Find(s => s.ReservationId == reservationId).FirstOrDefault();
            var customer = _customerRepo.GetById(reservation.CustomerId);
            var room = _roomRepo.GetById(reservation.RoomId);
            decimal paid = _paymentRepo.Find(p => p.ReservationId == reservationId).Sum(p => p.Amount);

            return new ReservationPaymentSummary
            {
                ReservationId = reservation.Id,
                CustomerName = customer?.FullName ?? "-",
                RoomDisplay = room?.DisplayTitle ?? "-",
                ReservationAmount = reservation.TotalAmount,
                ExtraCharges = stay?.ExtraCharges ?? 0m,
                PaidAmount = paid
            };
        }

        public List<ReservationPaymentSummary> GetAllPaymentSummaries()
        {
            return _reservationRepo.GetAll()
                .Where(r => r.Status != ReservationStatus.IptalEdildi)
                .OrderByDescending(r => r.Id)
                .Select(r => GetPaymentSummary(r.Id))
                .ToList();
        }

        public Payment RecordPayment(
            int reservationId,
            decimal amount,
            PaymentMethod method,
            string notes,
            string cardNumber = "",
            string cvv = "",
            string accountNumber = "")
        {
            if (amount <= 0)
                throw new BusinessRuleException("Ödeme tutarı sıfırdan büyük olmalıdır.");

            var summary = GetPaymentSummary(reservationId);
            if (summary.RemainingAmount <= 0)
                throw new BusinessRuleException($"Rezervasyon #{reservationId} için kalan borç bulunmamaktadır.");

            if (amount > summary.RemainingAmount)
                throw new BusinessRuleException($"Ödeme tutarı ({amount:N2} ₺) kalan tutarı ({summary.RemainingAmount:N2} ₺) aşamaz.");

            string paymentDetail;
            string cleanAccount = string.Empty;

            switch (method)
            {
                case PaymentMethod.KrediKarti:
                    if (!ValidationHelper.IsValidCardNumber(cardNumber))
                        throw new BusinessRuleException("Kart numarası tam 16 haneli olmalı ve aynı sayılardan oluşmamalıdır.");
                    if (!ValidationHelper.IsValidCvv(cvv))
                        throw new BusinessRuleException("CVV kodu tam 3 haneli rakam olmalıdır.");
                    paymentDetail = $"Kart: {ValidationHelper.MaskCardNumber(cardNumber)}";
                    break;

                case PaymentMethod.Nakit:
                    paymentDetail = "Elden Nakit Ödeme";
                    break;

                case PaymentMethod.HavaleEFT:
                    if (!ValidationHelper.IsValidAccountNumber(accountNumber))
                        throw new BusinessRuleException("Hesap numarası 10-26 haneli rakam olmalı ve aynı sayılardan oluşmamalıdır.");
                    cleanAccount = Regex.Replace(accountNumber, @"\s+", "");
                    bool alreadyUsed = _paymentRepo.Find(p =>
                        p.Method == PaymentMethod.HavaleEFT &&
                        !string.IsNullOrEmpty(p.AccountNumber) &&
                        p.AccountNumber.Equals(cleanAccount, StringComparison.OrdinalIgnoreCase)).Any();
                    if (alreadyUsed)
                        throw new BusinessRuleException("Bu hesap numarası daha önce kullanılmış. Hesap numaraları birbirinden farklı olmalıdır.");
                    paymentDetail = $"Hesap No: {cleanAccount}";
                    break;

                default:
                    paymentDetail = method.ToString();
                    break;
            }

            var stay = _stayRepo.Find(s => s.ReservationId == reservationId).FirstOrDefault();
            var payment = new Payment(reservationId, stay?.Id, amount, method, paymentDetail, cleanAccount, notes);
            var created = _paymentRepo.Add(payment);

            _notifier.Publish("Ödeme", $"Rezervasyon #{reservationId} için {amount:N2} ₺ ({ValidationHelper.FormatPaymentMethod(method)}) tahsil edildi.");
            return created;
        }
    }
}
