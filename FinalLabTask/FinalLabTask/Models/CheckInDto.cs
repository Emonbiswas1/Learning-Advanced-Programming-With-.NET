namespace FinalLabTask.Models
{
    public class CheckInDto
    {
        

        public string Member { get; set; } = null!;

        public string MembershipType { get; set; } = null!;

        public int DurationMinutes { get; set; }

        

        public string VisitedOn { get; set; } = null!;
    }
}
