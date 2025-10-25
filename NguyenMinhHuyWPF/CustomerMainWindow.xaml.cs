using System.Windows;
using BusinessObjects;

namespace FUMiniHotelSystemWPF.Views.Customer
{
    public partial class CustomerMainWindow : Window
    {
        private readonly BusinessObjects.Customer currentCustomer;

        public CustomerMainWindow(BusinessObjects.Customer customer)
        {
            InitializeComponent();
            currentCustomer = customer;
            MainFrame.Content = new Pages.ProfilePage(currentCustomer);
        }

        private void BtnProfile_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new Pages.ProfilePage(currentCustomer);
        }

        private void BtnHistory_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new Pages.HistoryPage(currentCustomer);
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
