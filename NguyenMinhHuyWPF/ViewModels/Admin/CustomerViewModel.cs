using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using BusinessObjects;
using FUMiniHotelSystemWPF.ViewModels;
using FUMiniHotelSystemWPF.Views.Admin.Dialogs;
using Services;

// Alias tránh trùng namespace
using BO = BusinessObjects.Customer;

namespace FUMiniHotelSystemWPF.ViewModels.Admin
{
    public class CustomerViewModel : BaseViewModel
    {
        private readonly CustomerService service = new();

        // 🔹 Danh sách khách hàng hiển thị trong DataGrid
        public ObservableCollection<BO> Customers { get; set; }

        private BO? selectedCustomer;
        public BO? SelectedCustomer
        {
            get => selectedCustomer;
            set
            {
                selectedCustomer = value;
                OnPropertyChanged();
                UpdateCommand.NotifyCanExecuteChanged();
                DeleteCommand.NotifyCanExecuteChanged();
            }
        }

        private string searchText = "";
        public string SearchText
        {
            get => searchText;
            set
            {
                searchText = value;
                OnPropertyChanged();
            }
        }

        // 🔹 Command cho CRUD
        public RelayCommand CreateCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand SearchCommand { get; }
        public RelayCommand ClearCommand { get; }

        public CustomerViewModel()
        {
            Customers = new ObservableCollection<BO>(service.GetAll());

            CreateCommand = new RelayCommand(_ => CreateCustomer());
            UpdateCommand = new RelayCommand(_ => UpdateCustomer(), _ => SelectedCustomer != null);
            DeleteCommand = new RelayCommand(_ => DeleteCustomer(), _ => SelectedCustomer != null);
            SearchCommand = new RelayCommand(_ => Search());
            ClearCommand = new RelayCommand(_ => LoadAll());
        }

        private void LoadAll()
        {
            Customers.Clear();
            foreach (var c in service.GetAll())
                Customers.Add(c);
        }

        private void Search()
        {
            var keyword = SearchText?.Trim().ToLower();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                LoadAll();
                return;
            }

            var result = service.Search(keyword);
            Customers.Clear();
            foreach (var c in result)
                Customers.Add(c);
        }

        private void CreateCustomer()
        {
            var dialog = new CustomerDialog();
            if (dialog.ShowDialog() == true)
            {
                service.Add(dialog.CustomerData);
                Customers.Add(dialog.CustomerData);
                MessageBox.Show("Customer added successfully!", "Info",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void UpdateCustomer()
        {
            if (SelectedCustomer == null) return;

            var dialog = new CustomerDialog(SelectedCustomer);
            if (dialog.ShowDialog() == true)
            {
                service.Update(dialog.CustomerData);
                LoadAll();
                MessageBox.Show("Customer updated successfully!", "Info",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteCustomer()
        {
            if (SelectedCustomer == null) return;

            if (MessageBox.Show($"Delete {SelectedCustomer.CustomerFullName}?",
                "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                service.Delete(SelectedCustomer.CustomerID);
                Customers.Remove(SelectedCustomer);
                MessageBox.Show("Customer deleted successfully!", "Info",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
