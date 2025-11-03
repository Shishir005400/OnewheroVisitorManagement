using System;
using System.Collections.Generic;
using System.Windows;
using OnewheroVisitorManagement.Models;
using OnewheroVisitorManagement.Services;

namespace OnewheroVisitorManagement.Windows
{
    public partial class VisitorRegistrationWindow : Window
    {
        private VisitorService _visitorService;

        public VisitorRegistrationWindow()
        {
            InitializeComponent();
            _visitorService = new VisitorService();

            // Set minimum date to today
            dpVisitDate.DisplayDateStart = DateTime.Today;
        }

        private async void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please enter the first name.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtFirstName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please enter the last name.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtLastName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please enter the email address.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Please enter the phone number.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPhone.Focus();
                return;
            }

            if (dpVisitDate.SelectedDate == null)
            {
                MessageBox.Show("Please select a visit date.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                dpVisitDate.Focus();
                return;
            }

            // Collect selected interests
            var interests = new List<string>();
            if (chkMuseum.IsChecked == true) interests.Add("Museum");
            if (chkKiwiHouse.IsChecked == true) interests.Add("Nocturnal Kiwi House");
            if (chkBirds.IsChecked == true) interests.Add("Native Bird Exhibits");
            if (chkReptiles.IsChecked == true) interests.Add("Reptile Displays");
            if (chkMarae.IsChecked == true) interests.Add("Traditional Marae");

            // Create visitor object
            var visitor = new Visitor
            {
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                VisitDate = dpVisitDate.SelectedDate.Value,
                Interests = interests
            };

            // Disable button while saving
            btnRegister.IsEnabled = false;
            btnRegister.Content = "⏳ Registering...";

            try
            {
                // Save to database
                bool success = await _visitorService.AddVisitor(visitor);

                if (success)
                {
                    MessageBox.Show(
                        $"Visitor {visitor.FirstName} {visitor.LastName} has been successfully registered!\n\n" +
                        $"Visit Date: {visitor.VisitDate.ToShortDateString()}\n" +
                        $"Confirmation will be sent to: {visitor.Email}",
                        "Registration Successful",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to register visitor. Please try again.",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    btnRegister.IsEnabled = true;
                    btnRegister.Content = "✓ Register Visitor";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                btnRegister.IsEnabled = true;
                btnRegister.Content = "✓ Register Visitor";
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to cancel? All entered data will be lost.",
                "Confirm Cancel",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.DialogResult = false;
                this.Close();
            }
        }
    }
}