using JobPortal.Application.DTOs.Application;
using JobPortal.Application.DTOs.Common;
using JobPortal.Application.Interfaces;
using JobPortal.Domain.Entities;
using JobPortal.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace JobPortal.Application.Services
{
    public class ApplicationService : IApplicationService
    {
        private readonly IGenericRepository<JobApplication> _applicationRepository;
        private readonly IGenericRepository<Job> _jobRepository;
        private readonly IGenericRepository<Candidate> _candidateRepository;
        private readonly IGenericRepository<Employer> _employerRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public ApplicationService(
            IGenericRepository<JobApplication> applicationRepository,
            IGenericRepository<Job> jobRepository,
            IGenericRepository<Candidate> candidateRepository,
            IGenericRepository<Employer> employerRepository,
            UserManager<ApplicationUser> userManager)
        {
            _applicationRepository = applicationRepository;
            _jobRepository = jobRepository;
            _candidateRepository = candidateRepository;
            _employerRepository = employerRepository;
            _userManager = userManager;
        }

        public async Task<ResponseDto<bool>> ApplyForJobAsync(ApplyJobDto model, int candidateId)
        {
            var job = await _jobRepository.GetByIdAsync(model.JobId);
            if (job == null)
                return ResponseDto<bool>.ErrorResponse("Job not found");

            if (!job.IsApproved)
                return ResponseDto<bool>.ErrorResponse("Job is not approved yet");

            if (job.Deadline < DateTime.UtcNow)
                return ResponseDto<bool>.ErrorResponse("Application deadline has passed");

            var existing = await _applicationRepository.FindAsync(a => a.JobId == model.JobId && a.CandidateId == candidateId);
            if (existing.Any())
                return ResponseDto<bool>.ErrorResponse("You have already applied for this job");

            var candidate = await _candidateRepository.GetByIdAsync(candidateId);
            if (candidate == null)
                return ResponseDto<bool>.ErrorResponse("Candidate profile not found");

            if (string.IsNullOrEmpty(candidate.ResumeUrl))
                return ResponseDto<bool>.ErrorResponse("Please upload your resume before applying");

            var application = new JobApplication
            {
                JobId = model.JobId,
                CandidateId = candidateId,
                CoverLetter = model.CoverLetter,
                ExpectedSalary = model.ExpectedSalary,
                Status = "Pending",
                AppliedDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            await _applicationRepository.AddAsync(application);
            return ResponseDto<bool>.SuccessResponse(true, "Application submitted successfully!");
        }

        public async Task<ResponseDto<bool>> WithdrawApplicationAsync(int applicationId, int candidateId)
        {
            var application = await _applicationRepository.GetByIdAsync(applicationId);
            if (application == null)
                return ResponseDto<bool>.ErrorResponse("Application not found");

            if (application.CandidateId != candidateId)
                return ResponseDto<bool>.ErrorResponse("You can only withdraw your own applications");

            if (application.Status != "Pending")
                return ResponseDto<bool>.ErrorResponse("Cannot withdraw after review");

            await _applicationRepository.DeleteAsync(application);
            return ResponseDto<bool>.SuccessResponse(true, "Application withdrawn successfully");
        }

        public async Task<ResponseDto<IEnumerable<ApplicationResponseDto>>> GetApplicationsByCandidateAsync(int candidateId)
        {
            var applications = await _applicationRepository.FindAsync(a => a.CandidateId == candidateId);
            var result = new List<ApplicationResponseDto>();

            foreach (var app in applications)
            {
                var job = await _jobRepository.GetByIdAsync(app.JobId);
                var candidate = await _candidateRepository.GetByIdAsync(app.CandidateId);

                if (job != null)
                {
                    var employer = await _employerRepository.GetByIdAsync(job.EmployerId);
                    result.Add(new ApplicationResponseDto
                    {
                        Id = app.Id,
                        JobId = app.JobId,
                        JobTitle = job?.Title ?? "Unknown",
                        CompanyName = employer?.CompanyName ?? "Unknown",
                        CandidateName = candidate?.User?.FullName ?? "Unknown",
                        CandidateEmail = candidate?.User?.Email ?? "Unknown",
                        CandidateResume = candidate?.ResumeUrl,
                        Status = app.Status,
                        CoverLetter = app.CoverLetter,
                        ExpectedSalary = app.ExpectedSalary,
                        AppliedDate = app.AppliedDate,
                        UpdatedAt = app.UpdatedAt
                    });
                }
            }

            return ResponseDto<IEnumerable<ApplicationResponseDto>>.SuccessResponse(result);
        }

        public async Task<ResponseDto<IEnumerable<ApplicationResponseDto>>> GetApplicationsByJobAsync(int jobId)
        {
            try
            {
                var applications = await _applicationRepository.FindAsync(a => a.JobId == jobId);
                var result = new List<ApplicationResponseDto>();

                foreach (var app in applications)
                {
                    var job = await _jobRepository.GetByIdAsync(app.JobId);
                    var candidate = await _candidateRepository.GetByIdAsync(app.CandidateId);
                    var user = candidate != null ? await _userManager.FindByIdAsync(candidate.UserId) : null;
                    var employer = job != null ? await _employerRepository.GetByIdAsync(job.EmployerId) : null;

                    result.Add(new ApplicationResponseDto
                    {
                        Id = app.Id,
                        JobId = app.JobId,
                        JobTitle = job?.Title ?? "Unknown",
                        CompanyName = employer?.CompanyName ?? "Unknown",

                        // ✅ CANDIDATE DETAILS
                        CandidateId = candidate?.UserId ?? string.Empty,
                        CandidateName = user?.FullName ?? "Unknown Candidate",
                        CandidateEmail = user?.Email ?? "No Email",
                        CandidatePhone = user?.PhoneNumber,
                        CandidateResume = candidate?.ResumeUrl,
                        CandidateSkills = candidate?.Skills,
                        CandidateExperience = candidate?.Experience,
                        CandidateEducation = candidate?.Education,
                        CandidateLocation = candidate?.CurrentLocation,

                        // ✅ APPLICATION DETAILS
                        Status = app.Status ?? "Pending",
                        CoverLetter = app.CoverLetter,
                        ExpectedSalary = app.ExpectedSalary,
                        AppliedDate = app.AppliedDate,
                        UpdatedAt = app.UpdatedAt
                    });
                }

                return ResponseDto<IEnumerable<ApplicationResponseDto>>.SuccessResponse(result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetApplicationsByJobAsync: {ex.Message}");
                return ResponseDto<IEnumerable<ApplicationResponseDto>>.ErrorResponse($"Error: {ex.Message}");
            }
        }

        public async Task<ResponseDto<bool>> HasUserAppliedAsync(int jobId, int candidateId)
        {
            var applications = await _applicationRepository.FindAsync(a => a.JobId == jobId && a.CandidateId == candidateId);
            return ResponseDto<bool>.SuccessResponse(applications.Any());
        }

        public async Task<ResponseDto<bool>> UpdateApplicationStatusAsync(int applicationId, string status)
        {
            var application = await _applicationRepository.GetByIdAsync(applicationId);
            if (application == null)
                return ResponseDto<bool>.ErrorResponse("Application not found");

            var validStatuses = new[] { "Pending", "Reviewed", "Shortlisted", "Rejected", "Hired" };
            if (!validStatuses.Contains(status))
                return ResponseDto<bool>.ErrorResponse("Invalid status");

            application.Status = status;
            application.UpdatedAt = DateTime.UtcNow;
            await _applicationRepository.UpdateAsync(application);
            return ResponseDto<bool>.SuccessResponse(true, $"Application status updated to {status}");
        }

        public async Task<ResponseDto<ApplicationResponseDto>> GetApplicationByIdAsync(int id)
        {
            var application = await _applicationRepository.GetByIdAsync(id);
            if (application == null)
                return ResponseDto<ApplicationResponseDto>.ErrorResponse("Application not found");

            var job = await _jobRepository.GetByIdAsync(application.JobId);
            var candidate = await _candidateRepository.GetByIdAsync(application.CandidateId);
            var user = candidate != null ? await _userManager.FindByIdAsync(candidate.UserId) : null;

            var result = new ApplicationResponseDto
            {
                Id = application.Id,
                JobId = application.JobId,
                JobTitle = job?.Title ?? "Unknown",
                CompanyName = job?.Employer?.CompanyName ?? "Unknown",
                CandidateId = candidate?.UserId ?? string.Empty,
                CandidateName = user?.FullName ?? "Unknown",
                CandidateEmail = user?.Email ?? "Unknown",
                CandidatePhone = user?.PhoneNumber,
                CandidateResume = candidate?.ResumeUrl,
                CandidateSkills = candidate?.Skills,
                CandidateExperience = candidate?.Experience,
                CandidateEducation = candidate?.Education,
                CandidateLocation = candidate?.CurrentLocation,
                Status = application.Status,
                CoverLetter = application.CoverLetter,
                ExpectedSalary = application.ExpectedSalary,
                AppliedDate = application.AppliedDate,
                UpdatedAt = application.UpdatedAt
            };

            return ResponseDto<ApplicationResponseDto>.SuccessResponse(result);
        }
    }
}