using Microsoft.Data.Sqlite;
using Reading_File_Tracking.Models;
using System.IO;

namespace Reading_File_Tracking.Services
{
    public class DatabaseService
    {
  private readonly string _connectionString;
        private const string AdminPassword = "admin123"; // Default admin password

        public DatabaseService()
   {
            var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ReadingTracker.db");
            _connectionString = $"Data Source={dbPath}";
  InitializeDatabase();
        }

        private void InitializeDatabase()
   {
    using var connection = new SqliteConnection(_connectionString);
   connection.Open();

     var command = connection.CreateCommand();
    command.CommandText = @"
        CREATE TABLE IF NOT EXISTS CrewMembers (
Id INTEGER PRIMARY KEY AUTOINCREMENT,
   Name TEXT NOT NULL UNIQUE
        );

 CREATE TABLE IF NOT EXISTS ReadingFiles (
     Id INTEGER PRIMARY KEY AUTOINCREMENT,
  FileName TEXT NOT NULL
    );

   CREATE TABLE IF NOT EXISTS FileReadings (
       Id INTEGER PRIMARY KEY AUTOINCREMENT,
 CrewMemberId INTEGER NOT NULL,
      FileId INTEGER NOT NULL,
      IsRead INTEGER NOT NULL DEFAULT 0,
  ReadDate TEXT,
  FOREIGN KEY (CrewMemberId) REFERENCES CrewMembers(Id) ON DELETE CASCADE,
    FOREIGN KEY (FileId) REFERENCES ReadingFiles(Id) ON DELETE CASCADE,
  UNIQUE(CrewMemberId, FileId)
      );

     CREATE TABLE IF NOT EXISTS AdminSettings (
     Id INTEGER PRIMARY KEY CHECK (Id = 1),
   Password TEXT NOT NULL
           );
 
             CREATE TABLE IF NOT EXISTS QuarterlyResetLog (
                   Id INTEGER PRIMARY KEY AUTOINCREMENT,
               LastResetDate TEXT NOT NULL,
               Quarter TEXT NOT NULL
            );

         CREATE TABLE IF NOT EXISTS QuarterlyReviewSignOffs (
             Id INTEGER PRIMARY KEY AUTOINCREMENT,
           CrewMemberId INTEGER NOT NULL UNIQUE,
               Initials TEXT NOT NULL,
              SignOffDate TEXT NOT NULL,
          FOREIGN KEY (CrewMemberId) REFERENCES CrewMembers(Id) ON DELETE CASCADE
            );

               INSERT OR IGNORE INTO AdminSettings (Id, Password) VALUES (1, @password);
                ";
         command.Parameters.AddWithValue("@password", AdminPassword);
       command.ExecuteNonQuery();

            // Migration: Add FilePath column if it doesn't exist
  try
     {
  var checkColumnCommand = connection.CreateCommand();
 checkColumnCommand.CommandText = "PRAGMA table_info(ReadingFiles)";
           var hasFilePath = false;
     
    using (var reader = checkColumnCommand.ExecuteReader())
     {
   while (reader.Read())
   {
  var columnName = reader.GetString(1);
     if (columnName == "FilePath")
      {
     hasFilePath = true;
             break;
       }
         }
           }

    if (!hasFilePath)
              {
  var alterCommand = connection.CreateCommand();
  alterCommand.CommandText = "ALTER TABLE ReadingFiles ADD COLUMN FilePath TEXT NOT NULL DEFAULT ''";
    alterCommand.ExecuteNonQuery();

  // Update existing rows to use FileName as FilePath
   var updateCommand = connection.CreateCommand();
updateCommand.CommandText = "UPDATE ReadingFiles SET FilePath = FileName WHERE FilePath = ''";
   updateCommand.ExecuteNonQuery();

     // Add UNIQUE constraint by recreating the table
   var recreateCommand = connection.CreateCommand();
    recreateCommand.CommandText = @"
     CREATE TABLE ReadingFiles_new (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
 FileName TEXT NOT NULL,
   FilePath TEXT NOT NULL UNIQUE
       );
   INSERT INTO ReadingFiles_new (Id, FileName, FilePath)
   SELECT Id, FileName, FilePath FROM ReadingFiles;
          DROP TABLE ReadingFiles;
        ALTER TABLE ReadingFiles_new RENAME TO ReadingFiles;
         ";
    recreateCommand.ExecuteNonQuery();
   }
  }
            catch (SqliteException)
            {
    // If migration fails, the column might already exist or there's another issue
   // The app will continue and the error will be more apparent
 }
      
      // Migration: Add Category column if it doesn't exist
            try
            {
        var checkCategoryCommand = connection.CreateCommand();
    checkCategoryCommand.CommandText = "PRAGMA table_info(ReadingFiles)";
 var hasCategory = false;
          
      using (var reader = checkCategoryCommand.ExecuteReader())
          {
  while (reader.Read())
           {
            var columnName = reader.GetString(1);
       if (columnName == "Category")
            {
      hasCategory = true;
      break;
       }
        }
         }
  
   if (!hasCategory)
       {
  var alterCommand = connection.CreateCommand();
       alterCommand.CommandText = "ALTER TABLE ReadingFiles ADD COLUMN Category TEXT NOT NULL DEFAULT 'NewInfo'";
            alterCommand.ExecuteNonQuery();
    }
    }
            catch (SqliteException)
      {
   // Column might already exist
   }

      // Migration: Add NeedsAcademics column if it doesn't exist
      try
      {
          var checkAcademicsCommand = connection.CreateCommand();
          checkAcademicsCommand.CommandText = "PRAGMA table_info(CrewMembers)";
          var hasNeedsAcademics = false;

          using (var reader = checkAcademicsCommand.ExecuteReader())
          {
              while (reader.Read())
              {
                  var columnName = reader.GetString(1);
                  if (columnName == "NeedsAcademics")
                  {
                      hasNeedsAcademics = true;
                      break;
                  }
              }
          }

          if (!hasNeedsAcademics)
          {
              var alterCommand = connection.CreateCommand();
              alterCommand.CommandText = "ALTER TABLE CrewMembers ADD COLUMN NeedsAcademics INTEGER NOT NULL DEFAULT 0";
              alterCommand.ExecuteNonQuery();
          }
      }
      catch (SqliteException)
      {
          // Column might already exist
      }

   // Check and perform quarterly reset if needed
       CheckAndPerformQuarterlyReset();
        }

        // Fiscal Year Quarter Calculations (FY: Oct - Sep)
        /// <summary>
        /// Get current fiscal quarter (Q1=Oct-Dec, Q2=Jan-Mar, Q3=Apr-Jun, Q4=Jul-Sep)
        /// </summary>
        public int GetCurrentFiscalQuarter()
        {
            var month = DateTime.Now.Month;
            return month switch
            {
                10 or 11 or 12 => 1,  // Q1: Oct, Nov, Dec
                1 or 2 or 3 => 2,     // Q2: Jan, Feb, Mar
                4 or 5 or 6 => 3,     // Q3: Apr, May, Jun
                7 or 8 or 9 => 4,     // Q4: Jul, Aug, Sep
                _ => 1
            };
        }

        /// <summary>
        /// Get fiscal year for given date (Oct 1 starts new FY)
        /// </summary>
        public int GetFiscalYear(DateTime date)
        {
            // If month is Oct-Dec, it's the next fiscal year
            if (date.Month >= 10)
            {
                return date.Year + 1;
            }
            return date.Year;
        }

        /// <summary>
        /// Get current fiscal year
        /// </summary>
        public int GetCurrentFiscalYear()
        {
            return GetFiscalYear(DateTime.Now);
        }

        /// <summary>
        /// Get fiscal quarter start date
        /// </summary>
        public DateTime GetFiscalQuarterStartDate(int quarter, int fiscalYear)
        {
            return quarter switch
            {
                1 => new DateTime(fiscalYear - 1, 10, 1),  // Oct of previous calendar year
                2 => new DateTime(fiscalYear, 1, 1),       // Jan of fiscal year
                3 => new DateTime(fiscalYear, 4, 1),       // Apr of fiscal year
                4 => new DateTime(fiscalYear, 7, 1),       // Jul of fiscal year
                _ => DateTime.Now
            };
        }

        // Admin Authentication
      public bool ValidateAdminPassword(string password)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
    command.CommandText = "SELECT Password FROM AdminSettings WHERE Id = 1";
   var storedPassword = command.ExecuteScalar()?.ToString();
            return storedPassword == password;
        }

        public void UpdateAdminPassword(string newPassword)
        {
          using var connection = new SqliteConnection(_connectionString);
       connection.Open();

    var command = connection.CreateCommand();
   command.CommandText = "UPDATE AdminSettings SET Password = @password WHERE Id = 1";
       command.Parameters.AddWithValue("@password", newPassword);
     command.ExecuteNonQuery();
        }

        /// <summary>
        /// Resets the admin password to the default value (admin123)
        /// </summary>
        public void ResetAdminPasswordToDefault()
        {
            UpdateAdminPassword(AdminPassword);
        }

 // Crew Member Operations
     public List<CrewMember> GetAllCrewMembers()
     {
   var crewMembers = new List<CrewMember>();
       using var connection = new SqliteConnection(_connectionString);
 connection.Open();

    var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, COALESCE(NeedsAcademics, 0) FROM CrewMembers ORDER BY Name";
            using var reader = command.ExecuteReader();
   while (reader.Read())
  {
     crewMembers.Add(new CrewMember
     {
       Id = reader.GetInt32(0),
             Name = reader.GetString(1),
             NeedsAcademics = reader.GetInt32(2) == 1
     });
}

  return crewMembers;
        }

    public void AddCrewMember(string name)
    {
      using var connection = new SqliteConnection(_connectionString);
   connection.Open();

  var command = connection.CreateCommand();
  command.CommandText = "INSERT INTO CrewMembers (Name) VALUES (@name); SELECT last_insert_rowid();";
        command.Parameters.AddWithValue("@name", name);
   var crewMemberId = (long)command.ExecuteScalar()!;

     // Create file reading records for all existing files
            var files = GetAllFiles();
   foreach (var file in files)
         {
         CreateFileReading(crewMemberId, file.Id);
  }
  }

        public void RemoveCrewMember(int crewMemberId)
        {
   using var connection = new SqliteConnection(_connectionString);
          connection.Open();

            var command = connection.CreateCommand();
       command.CommandText = "DELETE FROM CrewMembers WHERE Id = @id";
       command.Parameters.AddWithValue("@id", crewMemberId);
            command.ExecuteNonQuery();
        }

        // Academics Operations
        public void SetNeedsAcademics(int crewMemberId, bool needsAcademics)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "UPDATE CrewMembers SET NeedsAcademics = @needsAcademics WHERE Id = @id";
            command.Parameters.AddWithValue("@needsAcademics", needsAcademics ? 1 : 0);
            command.Parameters.AddWithValue("@id", crewMemberId);
            command.ExecuteNonQuery();
        }

        public bool GetNeedsAcademics(int crewMemberId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT NeedsAcademics FROM CrewMembers WHERE Id = @id";
            command.Parameters.AddWithValue("@id", crewMemberId);
            var result = command.ExecuteScalar();

            return result != null && (long)result == 1;
        }

        // File Operations
        public List<ReadingFile> GetAllFiles()
   {
 var files = new List<ReadingFile>();
       using var connection = new SqliteConnection(_connectionString);
  connection.Open();

        var command = connection.CreateCommand();
 command.CommandText = "SELECT Id, FileName, FilePath, Category FROM ReadingFiles ORDER BY Category, FileName";
      using var reader = command.ExecuteReader();
    while (reader.Read())
         {
     files.Add(new ReadingFile
      {
       Id = reader.GetInt32(0),
       FileName = reader.GetString(1),
     FilePath = reader.GetString(2),
   Category = reader.IsDBNull(3) ? "NewInfo" : reader.GetString(3)
     });
    }

            return files;
    }

      public void AddFile(string fileName, string filePath, string category = "NewInfo")
 {
        using var connection = new SqliteConnection(_connectionString);
      connection.Open();

      var command = connection.CreateCommand();
  command.CommandText = "INSERT INTO ReadingFiles (FileName, FilePath, Category) VALUES (@fileName, @filePath, @category); SELECT last_insert_rowid();";
  command.Parameters.AddWithValue("@fileName", fileName);
  command.Parameters.AddWithValue("@filePath", filePath);
    command.Parameters.AddWithValue("@category", category);
 var fileId = (long)command.ExecuteScalar()!;

   // Create file reading records for all existing crew members
 var crewMembers = GetAllCrewMembers();
 foreach (var crewMember in crewMembers)
    {
    CreateFileReading(crewMember.Id, (int)fileId);
       }
        }

    public List<ReadingFile> GetFilesByCategory(string category)
    {
     var files = new List<ReadingFile>();
     using var connection = new SqliteConnection(_connectionString);
     connection.Open();

        var command = connection.CreateCommand();
     command.CommandText = "SELECT Id, FileName, FilePath, Category FROM ReadingFiles WHERE Category = @category ORDER BY FileName";
       command.Parameters.AddWithValue("@category", category);
          using var reader = command.ExecuteReader();
      while (reader.Read())
        {
     files.Add(new ReadingFile
     {
     Id = reader.GetInt32(0),
         FileName = reader.GetString(1),
  FilePath = reader.GetString(2),
          Category = reader.GetString(3)
     });
     }

       return files;
    }

        public void RemoveFile(int fileId)
        {
        using var connection = new SqliteConnection(_connectionString);
       connection.Open();

   var command = connection.CreateCommand();
    command.CommandText = "DELETE FROM ReadingFiles WHERE Id = @id";
       command.Parameters.AddWithValue("@id", fileId);
          command.ExecuteNonQuery();
        }

   // File Reading Operations
private void CreateFileReading(long crewMemberId, int fileId)
        {
       using var connection = new SqliteConnection(_connectionString);
     connection.Open();

         var command = connection.CreateCommand();
       command.CommandText = @"
             INSERT OR IGNORE INTO FileReadings (CrewMemberId, FileId, IsRead) 
      VALUES (@crewMemberId, @fileId, 0)";
            command.Parameters.AddWithValue("@crewMemberId", crewMemberId);
            command.Parameters.AddWithValue("@fileId", fileId);
            command.ExecuteNonQuery();
      }

      public List<FileReading> GetFileReadingsForCrew(int crewMemberId)
        {
  var readings = new List<FileReading>();
      using var connection = new SqliteConnection(_connectionString);
    connection.Open();

            var command = connection.CreateCommand();
  command.CommandText = @"
   SELECT Id, CrewMemberId, FileId, IsRead, ReadDate 
            FROM FileReadings 
WHERE CrewMemberId = @crewMemberId";
            command.Parameters.AddWithValue("@crewMemberId", crewMemberId);

            using var reader = command.ExecuteReader();
            while (reader.Read())
        {
   readings.Add(new FileReading
                {
  Id = reader.GetInt32(0),
      CrewMemberId = reader.GetInt32(1),
        FileId = reader.GetInt32(2),
    IsRead = reader.GetInt32(3) == 1,
         ReadDate = reader.IsDBNull(4) ? null : DateTime.Parse(reader.GetString(4))
   });
         }

     return readings;
        }

        public void MarkFileAsRead(int crewMemberId, int fileId)
      {
   using var connection = new SqliteConnection(_connectionString);
     connection.Open();

            var command = connection.CreateCommand();
      command.CommandText = @"
     UPDATE FileReadings 
        SET IsRead = 1, ReadDate = @readDate 
           WHERE CrewMemberId = @crewMemberId AND FileId = @fileId";
            command.Parameters.AddWithValue("@crewMemberId", crewMemberId);
            command.Parameters.AddWithValue("@fileId", fileId);
          command.Parameters.AddWithValue("@readDate", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
 command.ExecuteNonQuery();
        }

        public bool IsCrewMemberComplete(int crewMemberId)
        {
          using var connection = new SqliteConnection(_connectionString);
        connection.Open();

   var command = connection.CreateCommand();
     command.CommandText = @"
 SELECT COUNT(*) 
       FROM FileReadings 
 WHERE CrewMemberId = @crewMemberId AND IsRead = 0";
   command.Parameters.AddWithValue("@crewMemberId", crewMemberId);
    var unreadCount = (long)(command.ExecuteScalar() ?? 0);
    return unreadCount == 0;
        }

        public bool HasUnreadQuarterlyFiles(int crewMemberId)
  {
    using var connection = new SqliteConnection(_connectionString);
 connection.Open();

    var command = connection.CreateCommand();
  command.CommandText = @"
    SELECT COUNT(*) 
         FROM FileReadings 
     WHERE CrewMemberId = @crewMemberId 
   AND IsRead = 0
  AND FileId IN (SELECT Id FROM ReadingFiles WHERE Category = 'QuarterlyInfo')";
command.Parameters.AddWithValue("@crewMemberId", crewMemberId);
    var unreadCount = (long)(command.ExecuteScalar() ?? 0);
 return unreadCount > 0;
    }

        public Dictionary<int, Dictionary<int, FileReading>> GetAllFileReadings()
  {
        var readings = new Dictionary<int, Dictionary<int, FileReading>>();
 using var connection = new SqliteConnection(_connectionString);
         connection.Open();

var command = connection.CreateCommand();
command.CommandText = "SELECT Id, CrewMemberId, FileId, IsRead, ReadDate FROM FileReadings";
   using var reader = command.ExecuteReader();
      while (reader.Read())
       {
     var reading = new FileReading
  {
    Id = reader.GetInt32(0),
     CrewMemberId = reader.GetInt32(1),
  FileId = reader.GetInt32(2),
           IsRead = reader.GetInt32(3) == 1,
 ReadDate = reader.IsDBNull(4) ? null : DateTime.Parse(reader.GetString(4))
  };

   if (!readings.ContainsKey(reading.CrewMemberId))
       {
    readings[reading.CrewMemberId] = new Dictionary<int, FileReading>();
    }
     readings[reading.CrewMemberId][reading.FileId] = reading;
       }

      return readings;
        }

      // Quarterly Reset Methods
        private void CheckAndPerformQuarterlyReset()
        {
   var currentQuarter = GetCurrentQuarter();
    var lastResetQuarter = GetLastResetQuarter();

if (currentQuarter != lastResetQuarter)
     {
       PerformQuarterlyReset(currentQuarter);
        }
        }

        private string GetCurrentQuarter()
{
       var now = DateTime.Now;
  var year = now.Year;
       var month = now.Month;

   var quarter = month switch
        {
  1 or 2 or 3 => "Q1",
    4 or 5 or 6 => "Q2",
        7 or 8 or 9 => "Q3",
     _ => "Q4"
     };

     return $"{year}-{quarter}";
     }

        private string? GetLastResetQuarter()
 {
 using var connection = new SqliteConnection(_connectionString);
          connection.Open();

   var command = connection.CreateCommand();
  command.CommandText = "SELECT Quarter FROM QuarterlyResetLog ORDER BY Id DESC LIMIT 1";
   return command.ExecuteScalar()?.ToString();
      }

      private void PerformQuarterlyReset(string currentQuarter)
     {
            using var connection = new SqliteConnection(_connectionString);
         connection.Open();

 // Reset all Quarterly Info files to unread
var command = connection.CreateCommand();
command.CommandText = @"
           UPDATE FileReadings 
  SET IsRead = 0, ReadDate = NULL 
        WHERE FileId IN (
    SELECT Id FROM ReadingFiles WHERE Category = 'QuarterlyInfo'
 )";
            command.ExecuteNonQuery();

   // Log the reset
   var logCommand = connection.CreateCommand();
 logCommand.CommandText = @"
      INSERT INTO QuarterlyResetLog (LastResetDate, Quarter) 
  VALUES (@date, @quarter)";
logCommand.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
       logCommand.Parameters.AddWithValue("@quarter", currentQuarter);
       logCommand.ExecuteNonQuery();
        }

 public bool IsQuarterlyResetNeeded()
   {
         var currentQuarter = GetCurrentQuarter();
            var lastResetQuarter = GetLastResetQuarter();
     return currentQuarter != lastResetQuarter;
        }

        public void ForceQuarterlyReset()
 {
  var currentQuarter = GetCurrentQuarter();
       PerformQuarterlyReset(currentQuarter);
        }

    // Delinquent Report Methods
        public class DelinquentCrewMember
        {
            public string CrewMemberName { get; set; } = string.Empty;
  public int UnreadFileCount { get; set; }
   public string? LastFileName { get; set; }
          public DateTime? LastReadDate { get; set; }
       public string Category { get; set; } = string.Empty;
     public List<UnreadFileInfo> UnreadFiles { get; set; } = new();
     public bool IsMissingQuarterlySignOff { get; set; }
     public DateTime? LastSignOffDate { get; set; }
     public bool NeedsAcademics { get; set; }
  }

      public class UnreadFileInfo
     {
          public string FileName { get; set; } = string.Empty;
            public string Category { get; set; } = string.Empty;
     public string FilePath { get; set; } = string.Empty;
      }

        public List<DelinquentCrewMember> GetDelinquentCrewMembers()
     {
   var delinquentList = new List<DelinquentCrewMember>();
     using var connection = new SqliteConnection(_connectionString);
       connection.Open();

            var crewMembers = GetAllCrewMembers();

            foreach (var crew in crewMembers)
          {
   // Check if crew member has unread files
      var unreadCountCommand = connection.CreateCommand();
            unreadCountCommand.CommandText = @"
           SELECT COUNT(*) 
        FROM FileReadings 
        WHERE CrewMemberId = @crewId AND IsRead = 0";
        unreadCountCommand.Parameters.AddWithValue("@crewId", crew.Id);
  var unreadCount = (long)(unreadCountCommand.ExecuteScalar() ?? 0);

      // Check if crew member is missing quarterly sign-off for current quarter
      var currentQuarter = GetCurrentFiscalQuarter();
      var currentFY = GetCurrentFiscalYear();
      var quarterStartDate = GetFiscalQuarterStartDate(currentQuarter, currentFY);
      var isMissingSignOff = !HasQuarterlyReviewSignOff(crew.Id);

      // Check if crew member needs academics
      var needsAcademics = crew.NeedsAcademics;

      if (unreadCount > 0 || isMissingSignOff || needsAcademics)
       {
         var delinquent = new DelinquentCrewMember
           {
       CrewMemberName = crew.Name,
   UnreadFileCount = (int)unreadCount,
         IsMissingQuarterlySignOff = isMissingSignOff,
         NeedsAcademics = needsAcademics
    };

       // Get the last file they read
     var lastReadCommand = connection.CreateCommand();
               lastReadCommand.CommandText = @"
  SELECT rf.FileName, rf.Category, fr.ReadDate
 FROM FileReadings fr
      INNER JOIN ReadingFiles rf ON fr.FileId = rf.Id
  WHERE fr.CrewMemberId = @crewId AND fr.IsRead = 1
      ORDER BY fr.ReadDate DESC
    LIMIT 1";
         lastReadCommand.Parameters.AddWithValue("@crewId", crew.Id);

     using var reader = lastReadCommand.ExecuteReader();
    if (reader.Read())
       {
         delinquent.LastFileName = reader.GetString(0);
          delinquent.Category = reader.GetString(1);
           delinquent.LastReadDate = DateTime.Parse(reader.GetString(2));
           }
        else
       {
            delinquent.LastFileName = "No files read yet";
    delinquent.Category = "N/A";
delinquent.LastReadDate = null;
      }

      // Get last quarterly sign-off date (if any)
      var lastSignOffCommand = connection.CreateCommand();
      lastSignOffCommand.CommandText = @"
   SELECT SignOffDate FROM QuarterlyReviewSignOffs 
   WHERE CrewMemberId = @crewId
   ORDER BY SignOffDate DESC
   LIMIT 1";
      lastSignOffCommand.Parameters.AddWithValue("@crewId", crew.Id);
      var lastSignOff = lastSignOffCommand.ExecuteScalar();
      if (lastSignOff != null)
      {
        delinquent.LastSignOffDate = DateTime.Parse(lastSignOff.ToString()!);
      }

          // Get list of unread files (only if they have unread files)
        if (unreadCount > 0)
        {
          var unreadFilesCommand = connection.CreateCommand();
       unreadFilesCommand.CommandText = @"
  SELECT rf.FileName, rf.Category, rf.FilePath
      FROM FileReadings fr
     INNER JOIN ReadingFiles rf ON fr.FileId = rf.Id
             WHERE fr.CrewMemberId = @crewId AND fr.IsRead = 0
             ORDER BY rf.Category, rf.FileName";
             unreadFilesCommand.Parameters.AddWithValue("@crewId", crew.Id);

          using var unreadReader = unreadFilesCommand.ExecuteReader();
             while (unreadReader.Read())
    {
       delinquent.UnreadFiles.Add(new UnreadFileInfo
      {
    FileName = unreadReader.GetString(0),
           Category = unreadReader.GetString(1),
      FilePath = unreadReader.GetString(2)
            });
           }
        }

  delinquentList.Add(delinquent);
        }
      }

       return delinquentList.OrderByDescending(d => d.UnreadFileCount)
      .ThenBy(d => d.CrewMemberName)
 .ToList();
    }

        public QuarterlyReviewSignOff? GetQuarterlyReviewSignOff(int crewMemberId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, CrewMemberId, Initials, SignOffDate
                FROM QuarterlyReviewSignOffs
                WHERE CrewMemberId = @crewMemberId";
            command.Parameters.AddWithValue("@crewMemberId", crewMemberId);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new QuarterlyReviewSignOff
                {
                    Id = reader.GetInt32(0),
                    CrewMemberId = reader.GetInt32(1),
                    Initials = reader.GetString(2),
                    SignOffDate = DateTime.Parse(reader.GetString(3))
                };
            }
            return null;
        }

        public void SaveQuarterlyReviewSignOff(int crewMemberId, string initials, DateTime signOffDate)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT OR REPLACE INTO QuarterlyReviewSignOffs (CrewMemberId, Initials, SignOffDate)
                VALUES (@crewMemberId, @initials, @signOffDate)";
            command.Parameters.AddWithValue("@crewMemberId", crewMemberId);
            command.Parameters.AddWithValue("@initials", initials);
            command.Parameters.AddWithValue("@signOffDate", signOffDate.ToString("o"));

            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Check if sign-off is valid for current fiscal quarter
        /// </summary>
        public bool IsSignOffValidForCurrentQuarter(QuarterlyReviewSignOff signOff)
        {
            if (signOff == null)
                return false;

            var currentQuarter = GetCurrentFiscalQuarter();
            var currentFY = GetCurrentFiscalYear();
            var quarterStartDate = GetFiscalQuarterStartDate(currentQuarter, currentFY);

            // Sign-off must be from current quarter or later
            return signOff.SignOffDate >= quarterStartDate;
        }

        public bool HasQuarterlyReviewSignOff(int crewMemberId)
        {
            var signOff = GetQuarterlyReviewSignOff(crewMemberId);
            if (signOff == null)
                return false;

            // Check if sign-off is valid for current quarter
            return IsSignOffValidForCurrentQuarter(signOff);
        }
    }
}
