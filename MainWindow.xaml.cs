using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using Reading_File_Tracking.Services;
using Reading_File_Tracking.Views;

namespace Reading_File_Tracking
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly DatabaseService _databaseService;

        public MainWindow()
        {
            InitializeComponent();
            _databaseService = new DatabaseService();
        }

        private void CrewView_Click(object sender, RoutedEventArgs e)
        {
            var crewPage = new CrewPage(_databaseService);
            crewPage.Show();
            this.Close();
        }

        private void AdminPanel_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new AdminLoginWindow(_databaseService);
            if (loginWindow.ShowDialog() == true)
            {
                var adminPage = new AdminPage(_databaseService);
                adminPage.Show();
                this.Close();
            }
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            var aboutWindow = new Views.AboutWindow();
            aboutWindow.ShowDialog();
        }

        private void Help_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                var appPath = AppDomain.CurrentDomain.BaseDirectory;
                var helpFile = System.IO.Path.Combine(appPath, "Reading_File_Tracker_User_Guide.html");

                // If file is in app directory, use it; otherwise try Desktop
                if (!System.IO.File.Exists(helpFile))
                {
                    helpFile = System.IO.Path.Combine(desktopPath, "Reading_File_Tracker_User_Guide.html");
                }

                // If still not found, look in current directory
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