namespace JobPortal.Domain.Entities
{
    public class Employer : BaseEntity
    {
        public string UserId { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string CompanyLogo { get; set; } = string.Empty;
        public string CompanyDescription { get; set; } = string.Empty;
        public string Industry { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public bool IsVerified { get; set; } = false;

        // ✅ NEW PROPERTIES (nullable)
        public string? CompanyWebsite { get; set; }
        public string? Headquarters { get; set; }
        public string? CompanySize { get; set; }

        public virtual ApplicationUser? User { get; set; }
        public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();
    }
}