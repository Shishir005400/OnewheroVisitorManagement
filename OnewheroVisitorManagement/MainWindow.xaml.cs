using System.Windows;
using OnewheroVisitorManagement.Services;

namespace OnewheroVisitorManagement
{
    public partial class MainWindow : Window
    {
        private VisitorService _visitorService;
        private EventService _eventService;
        private BookingService _bookingService;

        public MainWindow()
        {
            InitializeComponent();

            // Initialize services
            _visitorService = new VisitorService();
            _eventService = new EventService();
            _bookingService = new BookingService();

            LoadDashboardData();
        }

        private async void LoadDashboardData()
        {
            try
            {
                // Get real counts from database
                var visitorCount = await _visitorService.GetVisitorCount();
                var eventCount = await _eventService.GetEventCount();
                var bookingCount = await _bookingService.GetBookingCount();

                // Update UI
                txtTotalVisitors.Text = visitorCount.ToString();
                txtUpcomingEvents.Text = eventCount.ToString();
                txtTotalBookings.Text = bookingCount.ToString();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error loading dashboard data: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);

                // Set to 0 if error
                txtTotalVisitors.Text = "0";
                txtUpcomingEvents.Text = "0";
                txtTotalBookings.Text = "0";
            }
        }

        private void btnRegisterVisitor_Click(object sender, RoutedEventArgs e)
        {
            // Open the registration window
            var registrationWindow = new Windows.VisitorRegistrationWindow();
            bool? result = registrationWindow.ShowDialog();

            if (result == true)
            {
                // Refresh dashboard after successful registration
                LoadDashboardData();
            }
        }

        private void btnBookEvent_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Book Event window will open here!",
                          "Coming Soon",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }

        private void btnViewVisitors_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("View Visitors window will open here!",
                          "Coming Soon",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }

        private void btnManageEvents_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Manage Events window will open here!",
                          "Coming Soon",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }

        private void btnViewAnalytics_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Analytics window will open here!",
                          "Coming Soon",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }
    }
}