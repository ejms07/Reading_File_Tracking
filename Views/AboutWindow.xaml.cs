using System.Windows;
using System.Windows.Navigation;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using Reading_File_Tracking.Services;

namespace Reading_File_Tracking.Views
{
    public partial class AboutWindow : Window
    {
        public AboutWindow()
        {
            InitializeComponent();
            VersionText.Text = $"Version {UpdateService.InstalledVersion.Split('+')[0]}";
        }

        private async void CheckUpdates_Click(object sender, RoutedEventArgs e)
        {
            CheckUpdatesButton.IsEnabled = false;
            CheckUpdatesButton.Content = "Checking...";
            try
            {
                var result = await new UpdateService().CheckAsync(UpdateService.InstalledVersion);
                if (result.UpdateAvailable)
                {
                    var choice = MessageBox.Show(this,
                        $"A new version is available.\nInstalled: {result.InstalledVersion}\nLatest: {result.LatestTag}\n\nOpen the release page to download it?",
                        "Update available", MessageBoxButton.YesNo, MessageBoxImage.Information);
                    if (choice == MessageBoxResult.Yes)
                        Process.Start(new ProcessStartInfo(UpdateService.ReleasesUrl) { UseShellExecute = true });
                }
                else
                {
                    MessageBox.Show(this,
                        $"No update is available.\nInstalled: {result.InstalledVersion}\nLatest release: {result.LatestTag}",
                        "Check for updates", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException
                or InvalidOperationException or System.ComponentModel.Win32Exception)
            {
                MessageBox.Show(this, $"Could not check for updates or open the release page: {ex.Message}",
                    "Update check failed", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            finally
            {
                CheckUpdatesButton.IsEnabled = true;
                CheckUpdatesButton.Content = "Check for updates";
            }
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
