using BusinessObjects;
using FUMiniHotelSystemWPF.ViewModels;
using FUMiniHotelSystemWPF.Views.Admin.Dialogs;
using FUMiniHotelSystemWPF.Views.Admin.Dialogs;
using Services;
using System.Collections.ObjectModel;
using RoomModel = BusinessObjects.RoomInformation;

namespace FUMiniHotelSystemWPF.ViewModels.Admin
{
    public class RoomViewModel : BaseViewModel
    {
        private readonly RoomService roomService = new();
        private readonly RoomTypeService typeService = new();

        public ObservableCollection<RoomModel> Rooms { get; set; }
        public ObservableCollection<RoomType> RoomTypes { get; set; }

        private RoomModel? selectedRoom;
        public RoomModel? SelectedRoom
        {
            get => selectedRoom;
            set { selectedRoom = value; OnPropertyChanged(); }
        }

        private string searchText = "";
        public string SearchText
        {
            get => searchText;
            set
            {
                searchText = value;
                OnPropertyChanged();
                SearchCommand.Execute(null);
            }
        }

        public RelayCommand CreateCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand ClearCommand { get; }
        public RelayCommand SearchCommand { get; }

        public RoomViewModel()
        {
            Rooms = new ObservableCollection<RoomModel>(roomService.GetAll());
            RoomTypes = new ObservableCollection<RoomType>(typeService.GetAll());

            CreateCommand = new RelayCommand(_ => CreateRoom());
            UpdateCommand = new RelayCommand(_ => UpdateRoom(), _ => SelectedRoom != null);
            DeleteCommand = new RelayCommand(_ => DeleteRoom(), _ => SelectedRoom != null);
            ClearCommand = new RelayCommand(_ => LoadAll());
            SearchCommand = new RelayCommand(_ => Search());
        }

        private void LoadAll()
        {
            Rooms.Clear();
            foreach (var r in roomService.GetAll())
                Rooms.Add(r);
        }

        private void Search()
        {
            var keyword = SearchText?.Trim().ToLower();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                LoadAll();
                return;
            }

            var result = roomService.Search(keyword);
            Rooms.Clear();
            foreach (var r in result)
                Rooms.Add(r);
        }

        private void CreateRoom()
        {
            var dlg = new RoomDialog(RoomTypes);
            if (dlg.ShowDialog() == true)
            {
                roomService.Add(dlg.RoomData);
                Rooms.Add(dlg.RoomData);
            }
        }

        private void UpdateRoom()
        {
            if (SelectedRoom == null) return;
            var dlg = new RoomDialog(RoomTypes, SelectedRoom);
            if (dlg.ShowDialog() == true)
            {
                roomService.Update(dlg.RoomData);
                LoadAll();
            }
        }

        private void DeleteRoom()
        {
            if (SelectedRoom == null) return;
            if (System.Windows.MessageBox.Show($"Delete Room {SelectedRoom.RoomNumber}?",
                "Confirm", System.Windows.MessageBoxButton.YesNo) == System.Windows.MessageBoxResult.Yes)
            {
                roomService.Delete(SelectedRoom.RoomID);
                Rooms.Remove(SelectedRoom);
            }
        }
    }
}
