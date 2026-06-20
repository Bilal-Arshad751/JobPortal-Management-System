using JobPortal.Application.DTOs.Common;
using JobPortal.Application.DTOs.Application;

namespace JobPortal.Application.Interfaces
{
    public interface IApplicationService
    {
        /// <summary>
        /// Candidate applies for a job
        /// </summary>
        Task<ResponseDto<bool>> ApplyForJobAsync(ApplyJobDto model, int candidateId);

        /// <summary>
        /// Candidate withdraws their application
        /// </summary>
        Task<ResponseDto<bool>> WithdrawApplicationAsync(int applicationId, int candidateId);

        /// <summary>
        /// Get all applications for a candidate
        /// </summary>
        Task<ResponseDto<IEnumerable<ApplicationResponseDto>>> GetApplicationsByCandidateAsync(int candidateId);

        /// <summary>
        /// Get all applications for a job (Employer view)
        /// </summary>
        Task<ResponseDto<IEnumerable<ApplicationResponseDto>>> GetApplicationsByJobAsync(int jobId);

        /// <summary>
        /// Check if a candidate has already applied for a job
        /// </summary>
        Task<ResponseDto<bool>> HasUserAppliedAsync(int jobId, int candidateId);

        /// <summary>
        /// Update application status (Employer/Admin)
        /// </summary>
        Task<ResponseDto<bool>> UpdateApplicationStatusAsync(int applicationId, string status);

        /// <summary>
        /// Get single application by ID
        /// </summary>
        Task<ResponseDto<ApplicationResponseDto>> GetApplicationByIdAsync(int id);
    }
}