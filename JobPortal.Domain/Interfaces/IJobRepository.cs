using JobPortal.Domain.Entities;

namespace JobPortal.Domain.Interfaces
{
    public interface IJobRepository : IGenericRepository<Job>
    {
        Task<IEnumerable<Job>> GetJobsByEmployerAsync(int employerId);
        Task<IEnumerable<Job>> GetPendingJobsAsync();
        Task<IEnumerable<Job>> GetApprovedJobsAsync();
        Task<IEnumerable<Job>> GetActiveJobsAsync();
        Task<IEnumerable<Job>> SearchJobsAsync(string searchTerm, int? categoryId, string? location, string? jobType);
        Task<bool> ApproveJobAsync(int jobId);
        Task<bool> RejectJobAsync(int jobId);
        Task IncrementViewCountAsync(int jobId);
    }
}