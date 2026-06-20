using JobPortal.Application.DTOs.Common;
using JobPortal.Application.DTOs.Job;

namespace JobPortal.Application.Interfaces
{
    public interface IJobService
    {
        Task<ResponseDto<IEnumerable<JobResponseDto>>> GetAllJobsAsync();
        Task<ResponseDto<JobResponseDto>> GetJobByIdAsync(int id);
        Task<ResponseDto<JobResponseDto>> CreateJobAsync(CreateJobDto model, int employerId);
        Task<ResponseDto<JobResponseDto>> UpdateJobAsync(int id, CreateJobDto model, int employerId);
        Task<ResponseDto<bool>> DeleteJobAsync(int id, int employerId);
        Task<ResponseDto<bool>> ApproveJobAsync(int id);
        Task<ResponseDto<bool>> RejectJobAsync(int id);
        Task<ResponseDto<IEnumerable<JobResponseDto>>> GetJobsByEmployerAsync(int employerId);
        Task<ResponseDto<IEnumerable<JobResponseDto>>> GetPendingJobsAsync();
        Task<ResponseDto<IEnumerable<JobResponseDto>>> SearchJobsAsync(string searchTerm, int? categoryId, string? location, string? jobType);
    }
}