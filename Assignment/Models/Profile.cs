using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment.Models
{
    public class Profile
    {
        [Key, ForeignKey("Applicant")]
        public int ApplicantId { get; set; }

        public string ResumeFileAddress { get; set; }
        public string ExtractedDataJson { get; set; }

        public virtual User Applicant { get; set; }
    }
}
