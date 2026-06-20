using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using JobPortal.Domain.Entities;

namespace JobPortal.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employer> Employers { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<JobApplication> Applications { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ✅ Employer Configuration
            builder.Entity<Employer>(e =>
            {
                e.HasOne(e => e.User)
                    .WithOne(u => u.Employer)
                    .HasForeignKey<Employer>(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasIndex(e => e.UserId).IsUnique();
            });

            // ✅ Candidate Configuration
            builder.Entity<Candidate>(c =>
            {
                c.HasOne(c => c.User)
                    .WithOne(u => u.Candidate)
                    .HasForeignKey<Candidate>(c => c.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                c.HasIndex(c => c.UserId).IsUnique();
                // ✅ Social links configuration (optional)
                c.Property(c => c.LinkedInProfile).HasMaxLength(200);
                c.Property(c => c.GitHubProfile).HasMaxLength(200);
            });

            // ✅ Category Configuration
            builder.Entity<Category>(c =>
            {
                c.HasIndex(c => c.Name).IsUnique();
            });

            // ✅ Job Configuration
            builder.Entity<Job>(j =>
            {
                j.HasOne(j => j.Category)
                    .WithMany(c => c.Jobs)
                    .HasForeignKey(j => j.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                j.HasOne(j => j.Employer)
                    .WithMany(e => e.Jobs)
                    .HasForeignKey(j => j.EmployerId)
                    .OnDelete(DeleteBehavior.Restrict); // ✅ CHANGE: Cascade se Restrict karo
            });

            // ✅ Application Configuration
            builder.Entity<JobApplication>(a =>
            {
                a.HasOne(a => a.Job)
                    .WithMany(j => j.Applications)
                    .HasForeignKey(a => a.JobId)
                    .OnDelete(DeleteBehavior.Restrict); // ✅ CHANGE: Cascade se Restrict karo

                a.HasOne(a => a.Candidate)
                    .WithMany(c => c.Applications)
                    .HasForeignKey(a => a.CandidateId)
                    .OnDelete(DeleteBehavior.Restrict); // ✅ CHANGE: Cascade se Restrict karo

                a.HasIndex(a => a.Status);
                a.HasIndex(a => a.AppliedDate);
            });

            // ✅ Seed Categories
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Information Technology", Description = "Software development, IT support, etc.", Icon = "bi bi-code-slash", CreatedAt = DateTime.UtcNow },
                new Category { Id = 2, Name = "Marketing", Description = "Digital marketing, SEO, Social media", Icon = "bi bi-megaphone", CreatedAt = DateTime.UtcNow },
                new Category { Id = 3, Name = "Sales", Description = "Sales representatives, Business development", Icon = "bi bi-graph-up", CreatedAt = DateTime.UtcNow },
                new Category { Id = 4, Name = "Human Resources", Description = "Recruitment, HR management", Icon = "bi bi-people", CreatedAt = DateTime.UtcNow },
                new Category { Id = 5, Name = "Finance", Description = "Accounting, Financial analysis", Icon = "bi bi-calculator", CreatedAt = DateTime.UtcNow },
                new Category { Id = 6, Name = "Design", Description = "Graphic design, UI/UX", Icon = "bi bi-brush", CreatedAt = DateTime.UtcNow }
            );
        }
    }
}