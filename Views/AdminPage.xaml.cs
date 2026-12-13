using Reading_File_Tracking.Models;
using Reading_File_Tracking.Services;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using System.IO;

namespace Reading_File_Tracking.Views
{
    public partial class AdminPage : Window
 {
        private readonly DatabaseService _databaseService;

    public AdminPage(DatabaseService databaseService)
    {
   InitializeComponent();
       _databaseService = databaseService;
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        LoadData();
    }

    private void LoadData()
        {
        CrewMemberListBox.ItemsSource = _databaseService.GetAllCrewMembers();
        var academicsListBox = this.FindName("AcademicsListBox") as ListBox;
        if (academicsListBox != null)
        {
            academicsListBox.ItemsSource = _databaseService.GetAllCrewMembers();
        }
     LoadFilesByCategory();
        }

  private void LoadFilesByCategory()
  {
 NewInfoFilesListBox.ItemsSource = _databaseService.GetFilesByCategory("NewInfo");
        PermanentInfoFilesListBox.ItemsSource = _databaseService.GetFilesByCategory("PermanentInfo");
        }

        private void AddCrewMember_Click(object sender, RoutedEventArgs e)
      {
   var name = NewCrewMemberTextBox.Text?.Trim();
   if (string.IsNullOrEmpty(name))
    {
     MessageBox.Show("Please enter a crew member name.", "Validation", 
    MessageBoxButton.OK, MessageBoxImage.Warning);
  return;
     }

     try
   {
 _databaseService.AddCrewMember(name);
  NewCrewMemberTextBox.Clear();
     LoadData();
      }
    catch (Exception ex)
  {
   MessageBox.Show($"Error adding crew member: {ex.Message}", "Error", 
     MessageBoxButton.OK, MessageBoxImage.Error);
    }
 }

private void RemoveCrewMember_Click(object sender, RoutedEventArgs e)
        {
     if (CrewMemberListBox.SelectedItem is CrewMember selectedCrew)
  {
        var result = MessageBox.Show($"Are you sure you want to remove '{selectedCrew.Name}'?", 
             "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
  
   if (result == MessageBoxResult.Yes)
       {
          try
  {
   _databaseService.RemoveCrewMember(selectedCrew.Id);
   LoadData();
      }
   catch (Exception ex)
      {
   MessageBox.Show($"Error removing crew member: {ex.Message}", "Error", 
      MessageBoxButton.OK, MessageBoxImage.Error);
        }
  }
    }
   else
     {
 MessageBox.Show("Please select a crew member to remove.", "Validation", 
      MessageBoxButton.OK, MessageBoxImage.Warning);
       }
        }

   private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
  var newPassword = NewPasswordBox.Password?.Trim();
   if (string.IsNullOrEmpty(newPassword))
  {
    MessageBox.Show("Please enter a new password.", "Validation", 
MessageBoxButton.OK, MessageBoxImage.Warning);
  return;
            }

     try
     {
    _databaseService.UpdateAdminPassword(newPassword);
       NewPasswordBox.Clear();
 MessageBox.Show("Admin password changed successfully!", "Success", 
    MessageBoxButton.OK, MessageBoxImage.Information);
       }
     catch (Exception ex)
   {
       MessageBox.Show($"Error changing password: {ex.Message}", "Error", 
    MessageBoxButton.OK, MessageBoxImage.Error);
         }
      }

        private void GoToCrewView_Click(object sender, RoutedEventArgs e)
   {
         var crewPage = new CrewPage(_databaseService);
crewPage.Show();
    this.Close();
    }

    // New Info Tab Methods
  private void AddNewInfoFiles_Click(object sender, RoutedEventArgs e)
        {
   AddFilesToCategory("NewInfo");
 }

    private void AddNewInfoFolder_Click(object sender, RoutedEventArgs e)
        {
   AddFolderToCategory("NewInfo");
        }

 private void RemoveNewInfoFile_Click(object sender, RoutedEventArgs e)
        {
   RemoveFileFromCategory(NewInfoFilesListBox);
        }

    // Permanent Info Tab Methods
        private void AddPermanentInfoFiles_Click(object sender, RoutedEventArgs e)
        {
   AddFilesToCategory("PermanentInfo");
  }

private void AddPermanentInfoFolder_Click(object sender, RoutedEventArgs e)
        {
   AddFolderToCategory("PermanentInfo");
  }

  private void RemovePermanentInfoFile_Click(object sender, RoutedEventArgs e)
 {
 RemoveFileFromCategory(PermanentInfoFilesListBox);
   }

        // Helper Methods
 private void AddFilesToCategory(string category)
      {
  var openFileDialog = new OpenFileDialog
  {
    Title = $"Select Files for {GetCategoryDisplayName(category)}",
Filter = "All Files (*.*)|*.*|PDF Files (*.pdf)|*.pdf|Word Documents (*.docx;*.doc)|*.docx;*.doc|Text Files (*.txt)|*.txt",
     Multiselect = true
    };

   if (openFileDialog.ShowDialog() == true)
  {
    int addedCount = 0;
  int skippedCount = 0;

  foreach (var filePath in openFileDialog.FileNames)
   {
        try
   {
var fileName = Path.GetFileName(filePath);
    _databaseService.AddFile(fileName, filePath, category);
     addedCount++;
   }
       catch (Exception)
       {
  skippedCount++;
    }
   }

         LoadFilesByCategory();
    }
        }

  private void AddFolderToCategory(string category)
        {
   var folderDialog = new OpenFolderDialog
 {
      Title = $"Select Folder for {GetCategoryDisplayName(category)}"
       };

    if (folderDialog.ShowDialog() == true)
   {
    try
   {
     var files = Directory.GetFiles(folderDialog.FolderName);
   
      if (files.Length == 0)
        {
    MessageBox.Show("No files found in the selected folder.", "No Files", 
      MessageBoxButton.OK, MessageBoxImage.Information);
 return;
    }

        int addedCount = 0;
    int skippedCount = 0;

       foreach (var filePath in files)
     {
 try
        {
     var fileName = Path.GetFileName(filePath);
      _databaseService.AddFile(fileName, filePath, category);
       addedCount++;
       }
    catch (Exception)
      {
        skippedCount++;
 }
       }

     LoadFilesByCategory();
  }
    catch (Exception ex)
     {
    MessageBox.Show($"Error reading folder: {ex.Message}", "Error", 
  MessageBoxButton.OK, MessageBoxImage.Error);
        }
  }
 }

  private void RemoveFileFromCategory(System.Windows.Controls.ListBox listBox)
        {
    if (listBox.SelectedItem is ReadingFile selectedFile)
  {
          var result = MessageBox.Show($"Are you sure you want to remove '{selectedFile.FileName}' from {GetCategoryDisplayName(selectedFile.Category)}?", 
   "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
  
      if (result == MessageBoxResult.Yes)
     {
 try
  {
      _databaseService.RemoveFile(selectedFile.Id);
    LoadFilesByCategory();
        }
    catch (Exception ex)
         {
MessageBox.Show($"Error removing file: {ex.Message}", "Error", 
   MessageBoxButton.OK, MessageBoxImage.Error);
         }
 }
        }
       else
  {
    MessageBox.Show("Please select a file to remove.", "Validation", 
  MessageBoxButton.OK, MessageBoxImage.Warning);
   }
}

 private string GetCategoryDisplayName(string category)
 {
   return category switch
     {
 "NewInfo" => "New Info",
   "PermanentInfo" => "Permanent Info",
      _ => category
     };
 }

      private void GenerateDelinquentReport_Click(object sender, RoutedEventArgs e)
        {
 try
        {
    var delinquentMembers = _databaseService.GetDelinquentCrewMembers();

       if (delinquentMembers.Count == 0)
      {
       MessageBox.Show("No delinquent crew members found! Everyone is up to date.", 
     "Report", MessageBoxButton.OK, MessageBoxImage.Information);
     return;
      }

    // Create report content
    var reportContent = new System.Text.StringBuilder();
         reportContent.AppendLine("DELINQUENT CREW MEMBERS REPORT");
  reportContent.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
   reportContent.AppendLine(new string('=', 80));
      reportContent.AppendLine();

 foreach (var member in delinquentMembers)
{
     reportContent.AppendLine($"Crew Member: {member.CrewMemberName}");
 reportContent.AppendLine($"  Unread Files: {member.UnreadFileCount}");
  reportContent.AppendLine($"  Missing Quarterly Sign-Off: {(member.IsMissingQuarterlySignOff ? "YES" : "No")}");
  reportContent.AppendLine($"  Needs Academics: {(member.NeedsAcademics ? "YES" : "No")}");

  if (member.LastSignOffDate.HasValue)
      {
        reportContent.AppendLine($"  Last Quarterly Sign-Off Date: {member.LastSignOffDate:yyyy-MM-dd HH:mm:ss}");
      }
      else
      {
        reportContent.AppendLine("  Last Quarterly Sign-Off Date: Never");
      }

  reportContent.AppendLine($"  Last File Read: {member.LastFileName}");
  reportContent.AppendLine($"  Category: {member.Category}");

      if (member.LastReadDate.HasValue)
        {
      reportContent.AppendLine($"  Last Read Date: {member.LastReadDate:yyyy-MM-dd HH:mm:ss}");
    }
         else
{
   reportContent.AppendLine("  Last Read Date: Never");
     }

                reportContent.AppendLine();
       reportContent.AppendLine("  UNREAD FILES:");
  
   if (member.UnreadFiles.Count > 0)
        {
      // Group by category for better organization
         var groupedFiles = member.UnreadFiles.GroupBy(f => f.Category);
         
       foreach (var group in groupedFiles)
        {
   reportContent.AppendLine($"    [{group.Key}]");
     foreach (var file in group)
     {
reportContent.AppendLine($"      - {file.FileName}");
         }
          reportContent.AppendLine();
    }
     }
    else
    {
    reportContent.AppendLine("   (No unread files)");
  reportContent.AppendLine();
     }
      
            reportContent.AppendLine(new string('-', 80));
    }

   reportContent.AppendLine();
       reportContent.AppendLine($"Total Delinquent Crew Members: {delinquentMembers.Count}");
       reportContent.AppendLine($"Total Unread Files: {delinquentMembers.Sum(m => m.UnreadFileCount)}");

  // Save to file
    var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
    var fileName = $"Delinquent_Report_{timestamp}.txt";
    var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
 var filePath = Path.Combine(desktopPath, fileName);

 File.WriteAllText(filePath, reportContent.ToString());

     MessageBox.Show($"Report generated successfully!\n\nFile saved to:\n{filePath}\n\nDelinquent Crew Members: {delinquentMembers.Count}\nTotal Unread Files: {delinquentMembers.Sum(m => m.UnreadFileCount)}", 
   "Report Generated", MessageBoxButton.OK, MessageBoxImage.Information);

   // Open the file
 var result = MessageBox.Show("Would you like to open the report now?", 
"Open Report", MessageBoxButton.YesNo, MessageBoxImage.Question);

   if (result == MessageBoxResult.Yes)
      {
System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
       {
     FileName = filePath,
           UseShellExecute = true
  });
 }
  }
   catch (Exception ex)
  {
   MessageBox.Show($"Error generating report: {ex.Message}", "Error", 
  MessageBoxButton.OK, MessageBoxImage.Error);
   }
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

        private void PermanentInfoFilesListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {

        }

        private void AcademicsCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            var checkbox = sender as CheckBox;
            if (checkbox?.DataContext is CrewMember crewMember)
            {
                _databaseService.SetNeedsAcademics(crewMember.Id, true);
            }
        }

        private void AcademicsCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            var checkbox = sender as CheckBox;
            if (checkbox?.DataContext is CrewMember crewMember)
            {
                _databaseService.SetNeedsAcademics(crewMember.Id, false);
            }
        }
    }
}
