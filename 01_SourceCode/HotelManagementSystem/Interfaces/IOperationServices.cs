using HotelManagementSystem.Models;

namespace HotelManagementSystem.Interfaces
{
    public interface IReservationService
    {
        List<Reservation> GetAll();
        Reservation GetById(int id);
        List<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut, int guestCount);
        decimal PreviewPrice(int roomId, int customerId, DateTime checkIn, DateTime checkOut, out decimal baseAmount, out decimal discountAmount, out string strategyName);
        Reservation CreateReservation(int customerId, int roomId, DateTime checkIn, DateTime checkOut, int guestCount);
        void CancelReservation(int reservationId);
        List<Reservation> Filter(DateTime? startDate, DateTime? endDate, ReservationStatus? status, string search);
    }

    public interface IStayService
    {
        List<Stay> GetAll();
        List<Stay> GetActiveStays();
        Stay GetByReservationId(int reservationId);
        Stay CheckIn(int reservationId);
        void AddExtraCharge(int stayId, decimal amount, string note);
        Stay CheckOut(int stayId, RoomStatus postCheckOutRoomStatus);
    }

    public interface IPaymentService
    {
        List<Payment> GetAll();
        List<Payment> GetByReservationId(int reservationId);
        List<ReservationPaymentSummary> GetAllPaymentSummaries();
        ReservationPaymentSummary GetPaymentSummary(int reservationId);
        Payment RecordPayment(
            int reservationId,
            decimal amount,
            PaymentMethod method,
            string notes,
            string cardNumber = "",
            string cvv = "",
            string accountNumber = "");
    }

    public interface IReportService
    {
        DashboardSummary GetDashboardSummary();
        List<Reservation> GetReservationsByDateRange(DateTime startDate, DateTime endDate);
        List<RoomStatusReportItem> GetRoomStatusDistribution();
        List<RoomTypeRevenueReportItem> GetRevenueByRoomType();
    }
}
