using Microsoft.EntityFrameworkCore;
using JobPortal.Domain.Entities;
using JobPortal.Domain.Interfaces;
using JobPortal.Infrastructure.Data;

namespace JobPortal.Infrastructure.Repositories
{
    public class JobRepository : GenericRepository<Job>, IJobRepository
    {
        public JobRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Job>> GetJobsByEmployerAsync(int employerId)
        {
            return await _dbSet
                .Include(j => j.Category)
                .Include(j => j.Employer)
                .Include(j => j.Applications)  // ✅ YEH ADD KARO
                .Where(j => j.EmployerId == employerId && !j.IsDeleted)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Job>> GetPendingJobsAsync()
        {
            return await _dbSet
                .Include(j => j.Category)
                .Include(j => j.Employer)
                .Where(j => !j.IsApproved && j.IsActive && !j.IsDeleted && j.Deadline > DateTime.UtcNow)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Job>> GetApprovedJobsAsync()
        {
            return await _dbSet
                .Include(j => j.Category)
                .Include(j => j.Employer)
                .Where(j => j.IsApproved && j.IsActive && !j.IsDeleted && j.Deadline > DateTime.UtcNow)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Job>> GetActiveJobsAsync()
        {
            return await _dbSet
                .Include(j => j.Category)
                .Include(j => j.Employer)
                .Where(j => j.IsApproved && j.IsActive && !j.IsDeleted && j.Deadline > DateTime.UtcNow)
                .OrderByDescending(j => j.CreatedAt)
                .Take(20)
                .ToListAsync();
        }

        public async Task<IEnumerable<Job>> SearchJobsAsync(string searchTerm, int? categoryId, string? location, string? jobType)
        {
            var query = _dbSet
                .Include(j => j.Category)
                .Include(j => j.Employer)
                .Where(j => j.IsApproved && j.IsActive && !j.IsDeleted && j.Deadline > DateTime.UtcNow);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(j =>
                    j.Title.Contains(searchTerm) ||
                    j.Description.Contains(searchTerm) ||
                    j.Requirements.Contains(searchTerm));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(j => j.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(location))
            {
                query = query.Where(j => j.Location.Contains(location));
            }

            if (!string.IsNullOrWhiteSpace(jobType))
            {
                query = query.Where(j => j.JobType == jobType);
            }

            return await query.OrderByDescending(j => j.CreatedAt).ToListAsync();
        }

        public async Task<IEnumerable<Job>> GetExpiredJobsAsync()
        {
            return await _dbSet
                .Where(j => j.Deadline < DateTime.UtcNow && j.IsActive)
                .ToListAsync();
        }

        public async Task<bool> ApproveJobAsync(int jobId)
        {
            var job = await _dbSet.FindAsync(jobId);
            if (job == null) return false;

            job.IsApproved = true;
            job.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RejectJobAsync(int jobId)
        {
            var job = await _dbSet.FindAsync(jobId);
            if (job == null) return false;

            job.IsApproved = false;
            job.IsActive = false;
            job.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task IncrementViewCountAsync(int jobId)
        {
            var job = await _dbSet.FindAsync(jobId);
            if (job != null)
            {
                job.Views++;
                await _context.SaveChangesAsync();
            }
        }
    }
}