using System.Windows;
using FUMiniHotelSystemWPF.ViewModels;
using BusinessObjects;
using Services;
using CustomerModel = BusinessObjects.Customer;

namespace FUMiniHotelSystemWPF.ViewModels.Customer
{
    public class ProfileViewModel : BaseViewModel
    {
        private readonly CustomerService service = new();

        private CustomerModel currentCustomer;
        public CustomerModel CurrentCustomer
        {
            get => currentCustomer;
            set { currentCustomer = value; OnPropertyChanged(); }
        }

        public RelayCommand SaveCommand { get; }

        public ProfileViewModel(CustomerModel customer)
        {
            CurrentCustomer = customer;
            SaveCommand = new RelayCommand(_ => SaveProfile());
        }

        private void SaveProfile()
        {
            if (string.IsNullOrWhiteSpace(CurrentCustomer.CustomerFullName) ||
                string.IsNullOrWhiteSpace(CurrentCustomer.EmailAddress) ||
                string.IsNullOrWhiteSpace(CurrentCustomer.Telephone))
            {
                MessageBox.Show("Please fill in all required fields!", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            service.Update(CurrentCustomer);
            MessageBox.Show("Profile updated successfully!", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
