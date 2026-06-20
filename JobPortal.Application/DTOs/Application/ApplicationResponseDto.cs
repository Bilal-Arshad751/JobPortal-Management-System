namespace JobPortal.Application.DTOs.Application
{
    public class ApplicationResponseDto
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;

        // ✅ Candidate Details
        public string CandidateId { get; set; } = string.Empty;
        public string CandidateName { get; set; } = string.Empty;
        public string CandidateEmail { get; set; } = string.Empty;
        public string? CandidatePhone { get; set; }
        public string? CandidateResume { get; set; }
        public string? CandidateSkills { get; set; }
        public string? CandidateExperience { get; set; }
        public string? CandidateEducation { get; set; }
        public string? CandidateLocation { get; set; }

        public string Status { get; set; } = string.Empty;
        public string? CoverLetter { get; set; }
        public decimal ExpectedSalary { get; set; }
        public DateTime AppliedDate { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}