using static System.Net.Mime.MediaTypeNames;

namespace Assignment.Models
{
    public class Job
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime PostedOn { get; set; } = DateTime.UtcNow;
        public int TotalApplications { get; set; } = 0;
        public string CompanyName { get; set; }
        public int PostedById { get; set; }

        public virtual User PostedBy { get; set; }
        public virtual ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}

