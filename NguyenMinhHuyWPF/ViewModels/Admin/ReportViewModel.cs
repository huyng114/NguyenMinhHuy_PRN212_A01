using System;
using System.Collections.ObjectModel;
using System.Linq;
using FUMiniHotelSystemWPF.ViewModels;
using BusinessObjects;
using Services;
using RoomModel = BusinessObjects.RoomInformation;

namespace FUMiniHotelSystemWPF.ViewModels.Admin
{
    public class ReportViewModel : BaseViewModel
    {
        private readonly RoomService roomService = new();

        public ObservableCollection<RoomModel> ReportRooms { get; set; }

        private DateTime startDate = DateTime.Now.AddDays(-7);
        public DateTime StartDate
        {
            get => startDate;
            set { startDate = value; OnPropertyChanged(); GenerateReport(); }
        }

        private DateTime endDate = DateTime.Now;
        public DateTime EndDate
        {
            get => endDate;
            set { endDate = value; OnPropertyChanged(); GenerateReport(); }
        }

        public RelayCommand GenerateCommand { get; }

        public ReportViewModel()
        {
            ReportRooms = new ObservableCollection<RoomModel>();
            GenerateCommand = new RelayCommand(_ => GenerateReport());
            GenerateReport();
        }

        private void GenerateReport()
        {
            // 🔹 Giả lập: vì chưa có booking, ta giả định mỗi phòng có doanh thu theo ngày
            var allRooms = roomService.GetAll();

            var random = new Random();
            var report = allRooms
                .Select(r => new RoomModel
                {
                    RoomID = r.RoomID,
                    RoomNumber = r.RoomNumber,
                    RoomPricePerDate = r.RoomPricePerDate,
                    RoomDescription = $"Revenue from {StartDate:dd/MM} → {EndDate:dd/MM}",
                    RoomStatus = r.RoomStatus,
                    RoomTypeID = r.RoomTypeID,
                    RoomMaxCapacity = r.RoomMaxCapacity
                })
                .OrderByDescending(r => r.RoomPricePerDate)
                .ToList();

            ReportRooms.Clear();
            foreach (var room in report)
                ReportRooms.Add(room);
        }
    }
}
