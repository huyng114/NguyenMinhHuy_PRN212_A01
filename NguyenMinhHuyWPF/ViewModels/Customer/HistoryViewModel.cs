using System;
using System.Collections.ObjectModel;
using FUMiniHotelSystemWPF.ViewModels;
using BusinessObjects;

namespace FUMiniHotelSystemWPF.ViewModels.Customer
{
    public class HistoryViewModel : BaseViewModel
    {
        // 🔹 Danh sách booking hiển thị trong DataGrid
        public ObservableCollection<Booking> BookingHistory { get; set; }

        // 🔹 Constructor — nhận Customer hiện tại (nếu cần)
        public HistoryViewModel(BusinessObjects.Customer customer)
        {
            // ⚠️ Vì chưa có DB thật, tạm dùng dữ liệu giả lập (mock)
            BookingHistory = new ObservableCollection<Booking>
            {
                new Booking
                {
                    BookingID = 1,
                    RoomNumber = "101",
                    StartDate = DateTime.Now.AddDays(-10),
                    EndDate = DateTime.Now.AddDays(-8),
                    Total = 750000,
                    Status = "Completed"
                },
                new Booking
                {
                    BookingID = 2,
                    RoomNumber = "203",
                    StartDate = DateTime.Now.AddDays(-20),
                    EndDate = DateTime.Now.AddDays(-18),
                    Total = 1500000,
                    Status = "Completed"
                },
                new Booking
                {
                    BookingID = 3,
                    RoomNumber = "305",
                    StartDate = DateTime.Now.AddDays(-3),
                    EndDate = DateTime.Now.AddDays(-1),
                    Total = 950000,
                    Status = "Completed"
                }
            };
        }
    }

    // 🔹 Mô phỏng model Booking (vì chưa có DB thật)
    public class Booking
    {
        public int BookingID { get; set; }
        public string RoomNumber { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; } = "";
    }
}
