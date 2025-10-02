namespace Assignment.Models
{
    public enum UserType { Applicant, Admin }
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public UserType UserType { get; set; }
        public string PasswordHash { get; set; }
        public string ProfileHeadline { get; set; }

        // Navigation properties
        public virtual Profile Profile { get; set; }
        public virtual ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}
