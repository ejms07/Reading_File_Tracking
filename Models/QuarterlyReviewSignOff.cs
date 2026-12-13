namespace Reading_File_Tracking.Models
{
    public class QuarterlyReviewSignOff
    {
        public int Id { get; set; }
        public int CrewMemberId { get; set; }
        public string Initials { get; set; } = string.Empty;
        public DateTime SignOffDate { get; set; }
    }
}
