namespace Assignment.Models
{
    public class Application
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public int ApplicantId { get; set; }
        public DateTime AppliedOn { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual Job Job { get; set; }
        public virtual User Applicant { get; set; }
    }
}
