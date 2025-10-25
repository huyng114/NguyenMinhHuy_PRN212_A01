using System.Windows.Controls;
using BusinessObjects;
using CustomerModel = BusinessObjects.Customer;
using FUMiniHotelSystemWPF.ViewModels.Customer;

namespace FUMiniHotelSystemWPF.Views.Customer.Pages
{
    public partial class ProfilePage : Page
    {
        public ProfilePage(CustomerModel customer)
        {
            InitializeComponent();
            DataContext = new ProfileViewModel(customer);
        }
    }
}
