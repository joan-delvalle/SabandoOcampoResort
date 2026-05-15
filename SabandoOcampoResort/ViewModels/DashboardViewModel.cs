namespace SabandoOcampoResort.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalBookings { get; set; }
        public int AvailableRooms { get; set; }
        public int OccupiedRooms { get; set; }
        public int PendingPayments { get; set; }
        public int TotalCustomers { get; set; }
        public int TodayCheckIns { get; set; }
        public int TodayCheckOuts { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public List<RecentBookingItem> RecentBookings { get; set; } = new();
        public List<MonthlyStatItem> MonthlyStats { get; set; } = new();
    }

    public class RecentBookingItem
    {
        public int BookingID { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string RoomName { get; set; } = string.Empty;
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
    }

    public class MonthlyStatItem
    {
        public string Month { get; set; } = string.Empty;
        public int BookingCount { get; set; }
        public decimal Revenue { get; set; }
    }
}
