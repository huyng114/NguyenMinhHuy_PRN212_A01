using System;
using System.Windows;
using System.Windows.Controls;
using BusinessObjects;
using CustomerModel = BusinessObjects.Customer;

namespace FUMiniHotelSystemWPF.Views.Admin.Dialogs
{
    public partial class CustomerDialog : Window
    {
        public CustomerModel CustomerData { get; private set; }
        private bool isEditMode = false;

        public CustomerDialog()
        {
            InitializeComponent();
            dpBirthday.SelectedDate = DateTime.Now;
            cbStatus.SelectedIndex = 0;
        }

        public CustomerDialog(CustomerModel existingCustomer) : this()
        {
            if (existingCustomer != null)
            {
                isEditMode = true;
                CustomerData = existingCustomer;
                txtName.Text = existingCustomer.CustomerFullName;
                txtPhone.Text = existingCustomer.Telephone;
                txtEmail.Text = existingCustomer.EmailAddress;
                dpBirthday.SelectedDate = existingCustomer.CustomerBirthday;
                cbStatus.SelectedIndex = existingCustomer.CustomerStatus == 2 ? 1 : 0;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("All fields are required!", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\d{10}$"))
            {
                MessageBox.Show("Phone number must be 10 digits!", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Invalid email format!", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime birthday = dpBirthday.SelectedDate ?? DateTime.Now;
            byte status = (cbStatus.SelectedItem as ComboBoxItem)?.Tag?.ToString() == "2" ? (byte)2 : (byte)1;

            if (!isEditMode)
            {
                CustomerData = new CustomerModel
                {
                    CustomerID = new Random().Next(100, 999),
                    CustomerFullName = name,
                    Telephone = phone,
                    EmailAddress = email,
                    CustomerBirthday = birthday,
                    CustomerStatus = status,
                    Password = "123@"
                };
            }
            else
            {
                CustomerData.CustomerFullName = name;
                CustomerData.Telephone = phone;
                CustomerData.EmailAddress = email;
                CustomerData.CustomerBirthday = birthday;
                CustomerData.CustomerStatus = status;
            }

            DialogResult = true;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
