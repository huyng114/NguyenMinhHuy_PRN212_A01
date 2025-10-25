using System.Windows;
using BusinessObjects;
using FUMiniHotelSystemWPF.Views.Admin.Pages;
using FUMiniHotelSystemWPF.Views.Customer.Pages;

namespace FUMiniHotelSystemWPF
{
    public partial class MainWindow : Window
    {
        private readonly string role;
        private readonly Customer? currentCustomer;

        public MainWindow(string role = "Admin", Customer? customer = null)
        {
            InitializeComponent();
            this.role = role;
            this.currentCustomer = customer;
            SetupRoleUI();
        }

        private void SetupRoleUI()
        {
            if (role == "Admin")
            {
                adminMenu.Visibility = Visibility.Visible;
                cusMenu.Visibility = Visibility.Collapsed;
                frameMain.Navigate(new CustomerPage());
            }
            else
            {
                cusMenu.Visibility = Visibility.Visible;
                adminMenu.Visibility = Visibility.Collapsed;
                frameMain.Navigate(new ProfilePage(currentCustomer!));
            }
        }

        // 🧭 ADMIN Navigation
        private void Admin_Customer_Click(object sender, RoutedEventArgs e)
            => frameMain.Navigate(new CustomerPage());

        private void Admin_Room_Click(object sender, RoutedEventArgs e)
            => frameMain.Navigate(new RoomPage());

        private void Admin_Report_Click(object sender, RoutedEventArgs e)
            => frameMain.Navigate(new ReportPage());

        // 👤 CUSTOMER Navigation
        private void Cus_Profile_Click(object sender, RoutedEventArgs e)
            => frameMain.Navigate(new ProfilePage(currentCustomer!));

        private void Cus_History_Click(object sender, RoutedEventArgs e)
            => frameMain.Navigate(new HistoryPage(currentCustomer!));

        // 🚪 Logout
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
