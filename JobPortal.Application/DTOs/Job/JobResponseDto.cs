using JobPortal.Application.DTOs.Application;

namespace JobPortal.Application.DTOs.Job
{
    public class JobResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Requirements { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string JobType { get; set; } = string.Empty;
        public string ExperienceLevel { get; set; } = string.Empty;
        public string? SalaryRange { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string CompanyLogo { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public DateTime Deadline { get; set; }
        public bool IsApproved { get; set; }
        public int Views { get; set; }
        public int ApplicationsCount { get; set; }
        public DateTime CreatedAt { get; set; }

        // ✅ YEH IMPORTANT HAI - Applications list
        public List<ApplicationResponseDto> Applications { get; set; } = new List<ApplicationResponseDto>();
    }
}