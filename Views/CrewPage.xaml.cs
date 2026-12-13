using Reading_File_Tracking.Models;
using Reading_File_Tracking.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Diagnostics;
using System.IO;

namespace Reading_File_Tracking.Views
{
  public partial class CrewPage : Window
 {
    private readonly DatabaseService _databaseService;
        private List<CrewMember> _crewMembers = new();
    private Dictionary<int, Dictionary<int, FileReading>> _allReadings = new();

        public CrewPage(DatabaseService databaseService)
    {
 InitializeComponent();
   _databaseService = databaseService;
       
       // Subscribe to container generation events to handle scrolling
       CrewMemberListBox.ItemContainerGenerator.StatusChanged += ItemContainerGenerator_StatusChanged;
       
       LoadData();
}

        private void LoadData()
        {
     _crewMembers = _databaseService.GetAllCrewMembers();
            _allReadings = _databaseService.GetAllFileReadings();
   UpdateCrewMemberList();
        }

      private void UpdateCrewMemberList()
        {
            var crewMembersWithStatus = _crewMembers.Select(cm => new
        {
     cm.Id,
       cm.Name,
    IsComplete = (_databaseService.IsCrewMemberComplete(cm.Id) && 
                  _databaseService.HasQuarterlyReviewSignOff(cm.Id) && 
                  !_databaseService.GetNeedsAcademics(cm.Id))
   }).ToList();

     CrewMemberListBox.ItemsSource = crewMembersWithStatus;
      
     // Update colors after binding - use Dispatcher to ensure containers are generated
 CrewMemberListBox.Items.Refresh();
    
            // Multiple strategies to ensure colors are updated
            UpdateCrewMemberColors();
            
   Dispatcher.InvokeAsync(() =>
            {
     UpdateCrewMemberColors();
            }, System.Windows.Threading.DispatcherPriority.Loaded);
            
            Dispatcher.InvokeAsync(() =>
            {
                UpdateCrewMemberColors();
            }, System.Windows.Threading.DispatcherPriority.Background);
        }
        
        private void ItemContainerGenerator_StatusChanged(object? sender, EventArgs e)
        {
            // Update colors whenever containers are generated (including during scrolling)
            if (CrewMemberListBox.ItemContainerGenerator.Status == System.Windows.Controls.Primitives.GeneratorStatus.ContainersGenerated)
            {
                UpdateCrewMemberColors();
            }
        }

 private void UpdateCrewMemberColors()
     {
          for (int i = 0; i < CrewMemberListBox.Items.Count; i++)
  {
    var container = CrewMemberListBox.ItemContainerGenerator.ContainerFromIndex(i) as ListBoxItem;
    if (container != null)
    {
         var item = CrewMemberListBox.Items[i];
 var isComplete = (bool)item.GetType().GetProperty("IsComplete")?.GetValue(item)!;

   var ellipse = FindVisualChild<Ellipse>(container);
       if (ellipse != null)
        {
      ellipse.Fill = new SolidColorBrush(isComplete ? Colors.Green : Colors.Red);
        }
      }
     }
        }

 private T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
     for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
  {
    var child = VisualTreeHelper.GetChild(parent, i);
if (child is T typedChild)
    {
         return typedChild;
  }

    var result = FindVisualChild<T>(child);
     if (result != null)
         {
      return result;
          }
      }
            return null;
        }

 private void CrewMemberListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
      {
 if (CrewMemberListBox.SelectedItem != null)
    {
  var selectedItem = CrewMemberListBox.SelectedItem;
   var crewMemberId = (int)selectedItem.GetType().GetProperty("Id")?.GetValue(selectedItem)!;
    var crewMemberName = (string)selectedItem.GetType().GetProperty("Name")?.GetValue(selectedItem)!;

 LoadFilesForCrewMember(crewMemberId, crewMemberName);
 NoSelectionTextBlock.Visibility = Visibility.Collapsed;
   CrewFilesTabControl.Visibility = Visibility.Visible;
    }
 else
   {
      NoSelectionTextBlock.Visibility = Visibility.Visible;
      CrewFilesTabControl.Visibility = Visibility.Collapsed;
    NewInfoFilesItemsControl.ItemsSource = null;
     PermanentInfoFilesItemsControl.ItemsSource = null;
      }
  }

 private void LoadFilesForCrewMember(int crewMemberId, string crewMemberName)
     {
   SelectedCrewTextBlock.Text = $"Reading Files for: {crewMemberName}";

   // Check if crew member needs academics
   if (_databaseService.GetNeedsAcademics(crewMemberId))
   {
       MessageBox.Show("⚠️ This crew member has pending academics requirements.\n\nPlease see the ASO for more information.",
           "Academics Required", MessageBoxButton.OK, MessageBoxImage.Warning);
   }

    var files = _databaseService.GetAllFiles();
   var readings = _databaseService.GetFileReadingsForCrew(crewMemberId);
    var readingsDict = readings.ToDictionary(r => r.FileId);

      // Separate files by category
 var newInfoFiles = files.Where(f => f.Category == "NewInfo").Select(f => CreateFileStatus(f, readingsDict, crewMemberId)).ToList();
 var permanentInfoFiles = files.Where(f => f.Category == "PermanentInfo").Select(f => CreateFileStatus(f, readingsDict, crewMemberId)).ToList();

      NewInfoFilesItemsControl.ItemsSource = newInfoFiles;
    PermanentInfoFilesItemsControl.ItemsSource = permanentInfoFiles;

    // Load quarterly review sign-off data
    LoadQuarterlyReviewSignOff(crewMemberId);
 }

  private FileStatus CreateFileStatus(ReadingFile file, Dictionary<int, FileReading> readingsDict, int crewMemberId)
  {
   return new FileStatus
     {
   FileId = file.Id,
  FileName = file.FileName,
   FilePath = file.FilePath,
      Category = file.Category,
 IsRead = readingsDict.ContainsKey(file.Id) && readingsDict[file.Id].IsRead,
  ReadDate = readingsDict.ContainsKey(file.Id) ? readingsDict[file.Id].ReadDate : null,
  ReadDateDisplay = readingsDict.ContainsKey(file.Id) && readingsDict[file.Id].IsRead 
         ? $"Read on: {readingsDict[file.Id].ReadDate?.ToString("MMM dd, yyyy HH:mm")}"

: "Not read yet",
    CrewMemberId = crewMemberId
   };
 }
      private void OpenFile_Click(object sender, RoutedEventArgs e)
   {
     if (sender is Button button && button.Tag is FileStatus fileStatus)
    {
    try
      {
          if (!File.Exists(fileStatus.FilePath))
     {
         MessageBox.Show($"File not found at: {fileStatus.FilePath}\n\nThe file may have been moved or deleted.", 
      "File Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
       return;
     }

    // Open file with default application
     var processStartInfo = new ProcessStartInfo
 {
  FileName = fileStatus.FilePath,
     UseShellExecute = true
    };
       Process.Start(processStartInfo);

       // Automatically mark as read when opened
  _databaseService.MarkFileAsRead(fileStatus.CrewMemberId, fileStatus.FileId);
  
          // Store the current crew member ID before reloading
  var currentCrewMemberId = fileStatus.CrewMemberId;
        var currentCrewMemberName = fileStatus.FileName; // We'll get the actual name from the selection
         
    // Get the current selected item info
            var selectedItem = CrewMemberListBox.SelectedItem;
        if (selectedItem != null)
  {
       currentCrewMemberId = (int)selectedItem.GetType().GetProperty("Id")?.GetValue(selectedItem)!;
  currentCrewMemberName = (string)selectedItem.GetType().GetProperty("Name")?.GetValue(selectedItem)!;
  }
      
     // Reload data to reflect changes
     LoadData();
         
    // Reselect the same crew member and reload their files
            var itemToSelect = CrewMemberListBox.Items.Cast<object>()
        .FirstOrDefault(item => (int)item.GetType().GetProperty("Id")?.GetValue(item)! == currentCrewMemberId);
      
   if (itemToSelect != null)
       {
   CrewMemberListBox.SelectedItem = itemToSelect;
      LoadFilesForCrewMember(currentCrewMemberId, currentCrewMemberName);
 }
  }
  catch (Exception ex)
 {
    MessageBox.Show($"Error opening file: {ex.Message}", "Error", 
    MessageBoxButton.OK, MessageBoxImage.Error);
  }
  }
   }

    private void GoToAdminPanel_Click(object sender, RoutedEventArgs e)
      {
   var loginWindow = new AdminLoginWindow(_databaseService);
   if (loginWindow.ShowDialog() == true)
       {
      var adminPage = new AdminPage(_databaseService);
     adminPage.Show();
     this.Close();
            }
        }

 private void RefreshButton_Click(object sender, RoutedEventArgs e)
{
    // Reload data and refresh UI
    LoadData();
    MessageBox.Show("Crew status refreshed.", "Refresh", MessageBoxButton.OK, MessageBoxImage.Information);
}

// Public method to refresh from other windows if needed
public void RefreshCrewStatus()
{
    LoadData();
}

private void LoadQuarterlyReviewSignOff(int crewMemberId)
{
    // Get current quarter info
    var currentQuarter = _databaseService.GetCurrentFiscalQuarter();
    var currentFY = _databaseService.GetCurrentFiscalYear();
    var quarterStartDate = _databaseService.GetFiscalQuarterStartDate(currentQuarter, currentFY);

    // Load existing sign-off data if available
    var signOff = _databaseService.GetQuarterlyReviewSignOff(crewMemberId);

    // Clear previous values
    InitialsTextBox.Text = string.Empty;
    SignOffDatePicker.SelectedDate = null;
    SignOffStatusBorder.Visibility = Visibility.Collapsed;

    if (signOff != null && _databaseService.IsSignOffValidForCurrentQuarter(signOff))
    {
        // Display existing sign-off data if it's valid for current quarter
        InitialsTextBox.Text = signOff.Initials;
        SignOffDatePicker.SelectedDate = signOff.SignOffDate;

        // Show status message with quarter info
        SignOffStatusMessage.Text = "Sign-off recorded for current quarter";
        SignOffStatusDetails.Text = $"Q{currentQuarter} FY{currentFY}: Signed off by {signOff.Initials} on {signOff.SignOffDate:MMMM dd, yyyy}";
        SignOffStatusBorder.Visibility = Visibility.Visible;
    }
    else
    {
        // Pre-populate with today's date for new sign-off
        SignOffDatePicker.SelectedDate = DateTime.Today;
    }
}

private void SaveQuarterlySignOff_Click(object sender, RoutedEventArgs e)
{
    if (CrewMemberListBox.SelectedItem == null)
    {
        MessageBox.Show("Please select a crew member first.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
        return;
    }

    var selectedItem = CrewMemberListBox.SelectedItem;
    var crewMemberId = (int)selectedItem.GetType().GetProperty("Id")?.GetValue(selectedItem)!;
    var initials = InitialsTextBox.Text.Trim();
    var signOffDate = SignOffDatePicker.SelectedDate;

    if (string.IsNullOrEmpty(initials))
    {
        MessageBox.Show("Please enter your initials.", "Missing Initials", MessageBoxButton.OK, MessageBoxImage.Warning);
        InitialsTextBox.Focus();
        return;
    }

    if (signOffDate == null)
    {
        MessageBox.Show("Please select a sign-off date.", "Missing Date", MessageBoxButton.OK, MessageBoxImage.Warning);
        SignOffDatePicker.Focus();
        return;
    }

    try
    {
        // Save the sign-off to database
        _databaseService.SaveQuarterlyReviewSignOff(crewMemberId, initials, signOffDate.Value);

        // Show success message
        SignOffStatusMessage.Text = "Sign-off saved successfully!";
        SignOffStatusDetails.Text = $"Signed off by {initials} on {signOffDate:MMMM dd, yyyy}";
        SignOffStatusBorder.Visibility = Visibility.Visible;

        // Refresh crew member list to update status colors
        UpdateCrewMemberList();

        MessageBox.Show("Quarterly review sign-off has been recorded.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Error saving sign-off: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}

 public class FileStatus
        {
   public int FileId { get; set; }
       public string FileName { get; set; } = string.Empty;
   public string FilePath { get; set; } = string.Empty;
 public string Category { get; set; } = string.Empty;
  public bool IsRead { get; set; }
   public DateTime? ReadDate { get; set; }
       public string ReadDateDisplay { get; set; } = string.Empty;
  public int CrewMemberId { get; set; }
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
