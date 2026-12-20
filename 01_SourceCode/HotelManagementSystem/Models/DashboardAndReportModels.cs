namespace HotelManagementSystem.Models
{
    public class ActivityLogEntry
    {
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string Category { get; set; }
        public string Message { get; set; }

        public ActivityLogEntry(string category, string message)
        {
            Category = category;
            Message = message;
        }

        public override string ToString() => $"[{Timestamp:HH:mm:ss}] ({Category}) {Message}";
    }

    public class DashboardSummary
    {
        public int TotalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public int ReservedRooms { get; set; }
        public int OccupiedRooms { get; set; }
        public int MaintenanceRooms { get; set; }
        public int TotalCustomers { get; set; }
        public int ActiveReservations { get; set; }
        public int ActiveStays { get; set; }
        public int TodayCheckIns { get; set; }
        public int TodayCheckOuts { get; set; }
        public decimal TotalCollectedRevenue { get; set; }
    }

    public class ReservationPaymentSummary
    {
        public int ReservationId { get; set; }
        public string CustomerName { get; set; }
        public string RoomDisplay { get; set; }
        public decimal ReservationAmount { get; set; }
        public decimal ExtraCharges { get; set; }
        public decimal GrandTotal => ReservationAmount + ExtraCharges;
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount => Math.Max(0, GrandTotal - PaidAmount);
        public PaymentStatus Status
        {
            get
            {
                if (PaidAmount <= 0) return PaymentStatus.Odenmedi;
                if (PaidAmount < GrandTotal) return PaymentStatus.KismiOdendi;
                return PaymentStatus.TamOdendi;
            }
        }
    }

    public class RoomTypeRevenueReportItem
    {
        public string RoomTypeName { get; set; }
        public int TierLevel { get; set; }
        public int RoomCount { get; set; }
        public int ReservationCount { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class RoomStatusReportItem
    {
        public string StatusName { get; set; }
        public int RoomCount { get; set; }
        public string RoomNames { get; set; }
    }
}
