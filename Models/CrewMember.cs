namespace Reading_File_Tracking.Models
{
    public class CrewMember
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsComplete { get; set; }
        public bool NeedsAcademics { get; set; }
        public QuarterlyReviewSignOff? QuarterlyReviewSignOff { get; set; }
    }
}
