using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using BusinessObjects;
using Services;

namespace FUMiniHotelSystemWPF
{
    public partial class LoginWindow : Window
    {
        private readonly CustomerService customerService = new();
        private string adminEmail;
        private string adminPassword;

        public LoginWindow()
        {
            InitializeComponent();
            LoadAdminAccount();
        }

        // 🔹 Đọc thông tin admin từ appsettings.json
        private void LoadAdminAccount()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
                if (!File.Exists(path))
                {
                    MessageBox.Show("appsettings.json not found!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string json = File.ReadAllText(path);
                using var doc = JsonDocument.Parse(json);
                var admin = doc.RootElement.GetProperty("AdminAccount");
                adminEmail = admin.GetProperty("Email").GetString() ?? "";
                adminPassword = admin.GetProperty("Password").GetString() ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading admin config: {ex.Message}");
            }
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string pass = txtPass.Password.Trim();

            // ✅ Admin
            if (email.Equals(adminEmail, StringComparison.OrdinalIgnoreCase)
                && pass == adminPassword)
            {
                MessageBox.Show("Login success as Admin!");
                var adminMain = new MainWindow();
                adminMain.Show();
                this.Close();
                return;
            }

            // ✅ Customer
            var customer = customerService.GetAll()
                .Find(c => c.EmailAddress.Equals(email, StringComparison.OrdinalIgnoreCase)
                        && c.Password == pass);

            if (customer != null)
            {
                MessageBox.Show($"Welcome {customer.CustomerFullName}!");
                var customerMain = new Views.Customer.CustomerMainWindow(customer);
                customerMain.Show();
                this.Close();
                return;
            }

            MessageBox.Show("Invalid email or password!", "Login Failed", MessageBoxButton.OK, MessageBoxImage.Error);
        }


        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
