namespace Reading_File_Tracking.Models
{
    public class FileReading
    {
        public int Id { get; set; }
        public int CrewMemberId { get; set; }
        public int FileId { get; set; }
      public bool IsRead { get; set; }
        public DateTime? ReadDate { get; set; }
    }
}
