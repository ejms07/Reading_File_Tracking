namespace Reading_File_Tracking.Models
{
    public class ReadingFile
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string Category { get; set; } = "NewInfo"; // NewInfo, QuarterlyInfo, PermanentInfo
    }
}
