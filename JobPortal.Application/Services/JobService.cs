using JobPortal.Application.DTOs.Application;
using JobPortal.Application.DTOs.Common;
using JobPortal.Application.DTOs.Job;
using JobPortal.Application.Interfaces;
using JobPortal.Domain.Entities;
using JobPortal.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace JobPortal.Application.Services
{
    public class JobService : IJobService
    {
        private readonly IJobRepository _jobRepository;
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly IGenericRepository<Employer> _employerRepository;
        private readonly IGenericRepository<JobApplication> _applicationRepository;
        private readonly IGenericRepository<Candidate> _candidateRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public JobService(
            IJobRepository jobRepository,
            IGenericRepository<Category> categoryRepository,
            IGenericRepository<Employer> employerRepository,
            IGenericRepository<JobApplication> applicationRepository,
            IGenericRepository<Candidate> candidateRepository,
            UserManager<ApplicationUser> userManager)
        {
            _jobRepository = jobRepository ?? throw new ArgumentNullException(nameof(jobRepository));
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
            _employerRepository = employerRepository ?? throw new ArgumentNullException(nameof(employerRepository));
            _applicationRepository = applicationRepository ?? throw new ArgumentNullException(nameof(applicationRepository));
            _candidateRepository = candidateRepository ?? throw new ArgumentNullException(nameof(candidateRepository));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
        }

        public async Task<ResponseDto<IEnumerable<JobResponseDto>>> GetAllJobsAsync()
        {
            var jobs = await _jobRepository.GetApprovedJobsAsync();
            var jobDtos = await MapToResponseDto(jobs);
            return ResponseDto<IEnumerable<JobResponseDto>>.SuccessResponse(jobDtos);
        }

        public async Task<ResponseDto<JobResponseDto>> GetJobByIdAsync(int id)
        {
            var job = await _jobRepository.GetByIdAsync(id);
            if (job == null)
                return ResponseDto<JobResponseDto>.ErrorResponse("Job not found");

            await _jobRepository.IncrementViewCountAsync(id);
            var jobDto = await MapSingleToResponseDto(job);
            return ResponseDto<JobResponseDto>.SuccessResponse(jobDto);
        }

        public async Task<ResponseDto<JobResponseDto>> CreateJobAsync(CreateJobDto model, int employerId)
        {
            var job = new Job
            {
                Title = model.Title,
                Description = model.Description,
                Requirements = model.Requirements,
                Location = model.Location,
                JobType = model.JobType,
                ExperienceLevel = model.ExperienceLevel,
                SalaryRange = model.SalaryRange ?? string.Empty,
                CategoryId = model.CategoryId,
                EmployerId = employerId,
                Deadline = model.Deadline,
                IsApproved = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var createdJob = await _jobRepository.AddAsync(job);
            var jobDto = await MapSingleToResponseDto(createdJob);
            return ResponseDto<JobResponseDto>.SuccessResponse(jobDto, "Job created successfully");
        }

        public async Task<ResponseDto<JobResponseDto>> UpdateJobAsync(int id, CreateJobDto model, int employerId)
        {
            var job = await _jobRepository.GetByIdAsync(id);
            if (job == null)
                return ResponseDto<JobResponseDto>.ErrorResponse("Job not found");

            if (job.EmployerId != employerId)
                return ResponseDto<JobResponseDto>.ErrorResponse("You can only edit your own jobs");

            job.Title = model.Title;
            job.Description = model.Description;
            job.Requirements = model.Requirements;
            job.Location = model.Location;
            job.JobType = model.JobType;
            job.ExperienceLevel = model.ExperienceLevel;
            job.SalaryRange = model.SalaryRange ?? string.Empty;
            job.CategoryId = model.CategoryId;
            job.Deadline = model.Deadline;
            job.UpdatedAt = DateTime.UtcNow;

            await _jobRepository.UpdateAsync(job);
            var jobDto = await MapSingleToResponseDto(job);
            return ResponseDto<JobResponseDto>.SuccessResponse(jobDto, "Job updated successfully");
        }

        public async Task<ResponseDto<bool>> DeleteJobAsync(int id, int employerId)
        {
            var job = await _jobRepository.GetByIdAsync(id);
            if (job == null)
                return ResponseDto<bool>.ErrorResponse("Job not found");

            if (job.EmployerId != employerId)
                return ResponseDto<bool>.ErrorResponse("You can only delete your own jobs");

            await _jobRepository.DeleteAsync(job);
            return ResponseDto<bool>.SuccessResponse(true, "Job deleted successfully");
        }

        public async Task<ResponseDto<bool>> ApproveJobAsync(int id)
        {
            var result = await _jobRepository.ApproveJobAsync(id);
            if (!result)
                return ResponseDto<bool>.ErrorResponse("Job not found");

            return ResponseDto<bool>.SuccessResponse(true, "Job approved successfully");
        }

        public async Task<ResponseDto<bool>> RejectJobAsync(int id)
        {
            var result = await _jobRepository.RejectJobAsync(id);
            if (!result)
                return ResponseDto<bool>.ErrorResponse("Job not found");

            return ResponseDto<bool>.SuccessResponse(true, "Job rejected");
        }

        public async Task<ResponseDto<IEnumerable<JobResponseDto>>> GetJobsByEmployerAsync(int employerId)
        {
            var jobs = await _jobRepository.GetJobsByEmployerAsync(employerId);
            var jobDtos = await MapToResponseDto(jobs);
            return ResponseDto<IEnumerable<JobResponseDto>>.SuccessResponse(jobDtos);
        }

        public async Task<ResponseDto<IEnumerable<JobResponseDto>>> GetPendingJobsAsync()
        {
            var jobs = await _jobRepository.GetPendingJobsAsync();
            var jobDtos = await MapToResponseDto(jobs);
            return ResponseDto<IEnumerable<JobResponseDto>>.SuccessResponse(jobDtos);
        }

        public async Task<ResponseDto<IEnumerable<JobResponseDto>>> SearchJobsAsync(string searchTerm, int? categoryId, string? location, string? jobType)
        {
            var jobs = await _jobRepository.SearchJobsAsync(searchTerm, categoryId, location, jobType);
            var jobDtos = await MapToResponseDto(jobs);
            return ResponseDto<IEnumerable<JobResponseDto>>.SuccessResponse(jobDtos);
        }

        // ==========================================
        // HELPER METHODS
        // ==========================================

        private async Task<IEnumerable<JobResponseDto>> MapToResponseDto(IEnumerable<Job> jobs)
        {
            var jobDtos = new List<JobResponseDto>();
            foreach (var job in jobs)
            {
                jobDtos.Add(await MapSingleToResponseDto(job));
            }
            return jobDtos;
        }

        private async Task<JobResponseDto> MapSingleToResponseDto(Job job)
        {
            try
            {
                var category = await _categoryRepository.GetByIdAsync(job.CategoryId);
                var employer = await _employerRepository.GetByIdAsync(job.EmployerId);
                var applicationsCount = await _applicationRepository.CountAsync(a => a.JobId == job.Id);

                var applications = new List<ApplicationResponseDto>();
                var jobApplications = await _applicationRepository.FindAsync(a => a.JobId == job.Id);

                foreach (var app in jobApplications)
                {
                    var candidate = await _candidateRepository.GetByIdAsync(app.CandidateId);
                    ApplicationUser? user = null;
                    if (candidate != null)
                    {
                        user = await _userManager.FindByIdAsync(candidate.UserId);
                    }

                    applications.Add(new ApplicationResponseDto
                    {
                        Id = app.Id,
                        JobId = app.JobId,
                        CandidateName = user?.FullName ?? "Unknown",
                        CandidateEmail = user?.Email ?? "No Email",
                        CandidateResume = candidate?.ResumeUrl,
                        Status = app.Status ?? "Pending",
                        CoverLetter = app.CoverLetter,
                        ExpectedSalary = app.ExpectedSalary,
                        AppliedDate = app.AppliedDate,
                        UpdatedAt = app.UpdatedAt
                    });
                }

                return new JobResponseDto
                {
                    Id = job.Id,
                    Title = job.Title,
                    Description = job.Description,
                    Requirements = job.Requirements,
                    Location = job.Location,
                    JobType = job.JobType,
                    ExperienceLevel = job.ExperienceLevel,
                    SalaryRange = job.SalaryRange,
                    CategoryName = category?.Name ?? string.Empty,
                    CategoryId = job.CategoryId,
                    CompanyName = employer?.CompanyName ?? string.Empty,
                    CompanyLogo = employer?.CompanyLogo ?? string.Empty,
                    Deadline = job.Deadline,
                    IsApproved = job.IsApproved,
                    Views = job.Views,
                    ApplicationsCount = applicationsCount,
                    CreatedAt = job.CreatedAt,
                    Applications = applications
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error mapping job {job.Id}: {ex.Message}");
                return new JobResponseDto
                {
                    Id = job.Id,
                    Title = job.Title,
                    ApplicationsCount = 0,
                    Applications = new List<ApplicationResponseDto>()
                };
            }
        }
    }
}