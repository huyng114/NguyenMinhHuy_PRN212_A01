using System.Windows.Controls;
using BusinessObjects;
using CustomerModel = BusinessObjects.Customer;
using FUMiniHotelSystemWPF.ViewModels.Customer;

namespace FUMiniHotelSystemWPF.Views.Customer.Pages
{
    public partial class HistoryPage : Page
    {
        public HistoryPage(CustomerModel customer)
        {
            InitializeComponent();
            DataContext = new HistoryViewModel(customer);
        }
    }
}
