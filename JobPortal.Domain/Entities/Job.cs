namespace JobPortal.Domain.Entities
{
    public class Job : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Requirements { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string JobType { get; set; } = "FullTime";
        public string ExperienceLevel { get; set; } = "Entry";
        public string SalaryRange { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public int EmployerId { get; set; }
        public DateTime Deadline { get; set; }
        public bool IsApproved { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public int Views { get; set; } = 0;

        // Navigation properties
        public virtual Category? Category { get; set; }
        public virtual Employer? Employer { get; set; }
        public virtual ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
    }
}