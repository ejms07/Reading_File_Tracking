using System.Configuration;
using System.Data;
using System.Windows;
using Reading_File_Tracking.Services;
using System.IO;

namespace Reading_File_Tracking
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Check for reset password command-line argument
            if (e.Args != null && e.Args.Length > 0 && e.Args[0] == "--reset-password")
            {
                try
                {
                    var dbService = new DatabaseService();
                    dbService.ResetAdminPasswordToDefault();
                    MessageBox.Show(
                        "✓ Admin password has been reset to: admin123",
                        "Password Reset Success",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"✗ Error resetting password:\n{ex.Message}",
                        "Password Reset Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }

            // Check for database info
            if (e.Args != null && e.Args.Length > 0 && e.Args[0] == "--db-path")
            {
                var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ReadingTracker.db");
                MessageBox.Show(
                    $"Database Location:\n{dbPath}\n\nDatabase Exists: {File.Exists(dbPath)}",
                    "Database Information",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
    }

}
