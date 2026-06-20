namespace JobPortal.Domain.Entities
{
    public class JobApplication : BaseEntity
    {
        public int JobId { get; set; }
        public int CandidateId { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Reviewed, Shortlisted, Rejected, Hired
        public string? CoverLetter { get; set; }
        public decimal ExpectedSalary { get; set; }
        public DateTime AppliedDate { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual Job? Job { get; set; }
        public virtual Candidate? Candidate { get; set; }
    }
}