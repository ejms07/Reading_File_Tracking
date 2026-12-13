using System.Windows;
using System.Windows.Navigation;
using System.Diagnostics;

namespace Reading_File_Tracking.Views
{
    public partial class AboutWindow : Window
    {
        public AboutWindow()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            // Open the URL in the default browser
            Process.Start(new ProcessStartInfo
            {
                FileName = e.Uri.AbsoluteUri,
                UseShellExecute = true
            });
            e.Handled = true;
        }

        private void Donate_Click(object sender, RoutedEventArgs e)
        {
            // Open PayPal donation window with QR code
            var donateWindow = new DonateWindow();
            donateWindow.ShowDialog();
        }
    }
}
