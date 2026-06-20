using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.Application
{
    public class ApplyJobDto
    {
        [Required]
        public int JobId { get; set; }

        public string? CoverLetter { get; set; }

        [Range(0, 10000000)]
        public decimal ExpectedSalary { get; set; }
    }
}