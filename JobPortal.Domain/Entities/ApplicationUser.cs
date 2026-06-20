using Microsoft.AspNetCore.Identity;

namespace JobPortal.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? ProfilePicture { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        public string UserType { get; set; } = "Candidate"; // Admin, Employer, Candidate

        public string FullName => $"{FirstName} {LastName}";

        // Navigation properties
        public virtual Employer? Employer { get; set; }
        public virtual Candidate? Candidate { get; set; }
    }
}