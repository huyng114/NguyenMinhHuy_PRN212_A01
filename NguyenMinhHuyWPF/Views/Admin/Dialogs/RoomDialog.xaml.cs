using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using BusinessObjects;
using RoomModel = BusinessObjects.RoomInformation;

namespace FUMiniHotelSystemWPF.Views.Admin.Dialogs
{
    public partial class RoomDialog : Window
    {
        public RoomModel RoomData { get; private set; }
        private bool isEditMode = false;

        public RoomDialog(ObservableCollection<RoomType> roomTypes, RoomModel? existingRoom = null)
        {
            InitializeComponent();
            cbType.ItemsSource = roomTypes;
            cbType.SelectedIndex = 0;
            cbStatus.SelectedIndex = 0;

            if (existingRoom != null)
            {
                isEditMode = true;
                RoomData = existingRoom;
                txtNumber.Text = existingRoom.RoomNumber;
                txtDescription.Text = existingRoom.RoomDescription;
                txtCapacity.Text = existingRoom.RoomMaxCapacity.ToString();
                txtPrice.Text = existingRoom.RoomPricePerDate.ToString("0.00");
                cbType.SelectedValue = existingRoom.RoomTypeID;
                cbStatus.SelectedIndex = existingRoom.RoomStatus == 2 ? 1 : 0;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string number = txtNumber.Text.Trim();
            string description = txtDescription.Text.Trim();
            string capacityText = txtCapacity.Text.Trim();
            string priceText = txtPrice.Text.Trim();

            if (string.IsNullOrEmpty(number) || string.IsNullOrEmpty(capacityText) || string.IsNullOrEmpty(priceText))
            {
                MessageBox.Show("All fields except description are required!", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(capacityText, out int capacity) || capacity <= 0)
            {
                MessageBox.Show("Max Capacity must be a positive integer!", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(priceText, out decimal price) || price < 0)
            {
                MessageBox.Show("Price must be a valid number!", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int typeID = (int)cbType.SelectedValue;
            byte status = (cbStatus.SelectedItem as ComboBoxItem)?.Tag?.ToString() == "2" ? (byte)2 : (byte)1;

            if (!isEditMode)
            {
                RoomData = new RoomModel
                {
                    RoomID = new Random().Next(100, 999),
                    RoomNumber = number,
                    RoomDescription = description,
                    RoomMaxCapacity = capacity,
                    RoomPricePerDate = price,
                    RoomStatus = status,
                    RoomTypeID = typeID
                };
            }
            else
            {
                RoomData.RoomNumber = number;
                RoomData.RoomDescription = description;
                RoomData.RoomMaxCapacity = capacity;
                RoomData.RoomPricePerDate = price;
                RoomData.RoomStatus = status;
                RoomData.RoomTypeID = typeID;
            }

            DialogResult = true;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
