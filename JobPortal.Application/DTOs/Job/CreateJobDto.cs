using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.Job
{
    public class CreateJobDto
    {
        [Required(ErrorMessage = "Job title is required")]
        [StringLength(100, MinimumLength = 3)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [MinLength(50, ErrorMessage = "Description must be at least 50 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Requirements are required")]
        [MinLength(50, ErrorMessage = "Requirements must be at least 50 characters")]
        public string Requirements { get; set; } = string.Empty;

        [Required(ErrorMessage = "Location is required")]
        public string Location { get; set; } = string.Empty;

        [Required]
        public string JobType { get; set; } = "FullTime";

        [Required]
        public string ExperienceLevel { get; set; } = "Entry";

        public string? SalaryRange { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public DateTime Deadline { get; set; }
    }
}