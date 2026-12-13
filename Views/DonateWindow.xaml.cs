using System.Windows;
using System.Diagnostics;
using System.IO;

namespace Reading_File_Tracking.Views
{
    public partial class DonateWindow : Window
    {
        // Replace this with your actual PayPal donation link
        private const string PayPalDonationUrl = "https://www.paypal.com/donate/?hosted_button_id=YOUR_BUTTON_ID";

        public DonateWindow()
        {
            InitializeComponent();
            LoadPayPalQRCode();
        }

        private void LoadPayPalQRCode()
        {
            try
            {
                // Load PayPal QR code from embedded resource
                var uri = new Uri("/PayPalQRCode.png", UriKind.Relative);
                PayPalQRCode.Source = new System.Windows.Media.Imaging.BitmapImage(uri);
                QRCodePlaceholder.Visibility = Visibility.Collapsed;
            }
            catch
            {
                // If loading fails, hide QR code and show placeholder text
                PayPalQRCode.Visibility = Visibility.Collapsed;
                QRCodePlaceholder.Visibility = Visibility.Visible;
            }
        }

        private void OpenPayPal_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Open PayPal donation link in default browser
                Process.Start(new ProcessStartInfo
                {
                    FileName = PayPalDonationUrl,
                    UseShellExecute = true
                });
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Could not open PayPal link: {ex.Message}", 
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            var aboutWindow = new AboutWindow();
            aboutWindow.ShowDialog();
        }

        private void Help_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var appPath = AppDomain.CurrentDomain.BaseDirectory;
                var helpFile = System.IO.Path.Combine(appPath, "Reading_File_Tracker_User_Guide.html");

                if (!System.IO.File.Exists(helpFile))
                {
                    helpFile = "Reading_File_Tracker_User_Guide.html";
                }

                if (System.IO.File.Exists(helpFile))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = helpFile,
                        UseShellExecute = true
                    });
                }
                else
                {
                    MessageBox.Show("User guide file not found. Please ensure 'Reading_File_Tracker_User_Guide.html' is in the application folder.", 
                        "Help File Not Found", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening help file: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
