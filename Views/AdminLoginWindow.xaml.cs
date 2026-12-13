using Reading_File_Tracking.Services;
using System.Windows;
using System.Windows.Input;
using System.IO;

namespace Reading_File_Tracking.Views
{
    public partial class AdminLoginWindow : Window
    {
   private readonly DatabaseService _databaseService;

     public AdminLoginWindow(DatabaseService databaseService)
     {
    InitializeComponent();
      _databaseService = databaseService;
   PasswordBox.Focus();
  }

private void Login_Click(object sender, RoutedEventArgs e)
        {
   AttemptLogin();
        }

     private void Cancel_Click(object sender, RoutedEventArgs e)
        {
      DialogResult = false;
   Close();
 }

private void PasswordBox_KeyDown(object sender, KeyEventArgs e)
 {
   if (e.Key == Key.Enter)
     {
   AttemptLogin();
       }
    }

        private void AttemptLogin()
  {
       var password = PasswordBox.Password;

   if (string.IsNullOrEmpty(password))
         {
     ShowError("Please enter a password.");
    return;
 }

     if (_databaseService.ValidateAdminPassword(password))
   {
    DialogResult = true;
     Close();
    }
       else
   {
   ShowError("Invalid password. Please try again.");
PasswordBox.Clear();
     PasswordBox.Focus();
     }
    }

     private void ShowError(string message)
 {
 ErrorMessageTextBlock.Text = message;
 ErrorMessageTextBlock.Visibility = Visibility.Visible;
  }
    }
}
