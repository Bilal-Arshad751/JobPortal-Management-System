using System;
using System.Collections.Generic;

namespace JobPortal.Domain.Entities  // ✅ Namespace yeh hona chahiye
{
    public class Candidate : BaseEntity
    {
        public string UserId { get; set; } = string.Empty;
        public string? ResumeUrl { get; set; }
        public string? Skills { get; set; }
        public string? Experience { get; set; }
        public string? Education { get; set; }
        public string? CurrentLocation { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? LinkedInProfile { get; set; }
        public string? GitHubProfile { get; set; }

        public virtual ApplicationUser? User { get; set; }
        public virtual ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
    }
}