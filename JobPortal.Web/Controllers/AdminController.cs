using JobPortal.Application.DTOs.Job;
using JobPortal.Application.Interfaces;
using JobPortal.Domain.Entities;
using JobPortal.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IJobService _jobService;
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly IGenericRepository<Employer> _employerRepository;
        private readonly IGenericRepository<Candidate> _candidateRepository;
        private readonly IGenericRepository<JobApplication> _applicationRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(
            IJobService jobService,
            IGenericRepository<Category> categoryRepository,
            IGenericRepository<Employer> employerRepository,
            IGenericRepository<Candidate> candidateRepository,
            IGenericRepository<JobApplication> applicationRepository,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _jobService = jobService;
            _categoryRepository = categoryRepository;
            _employerRepository = employerRepository;
            _candidateRepository = candidateRepository;
            _applicationRepository = applicationRepository;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var totalUsers = await _userManager.Users.CountAsync();
            var totalEmployers = await _employerRepository.CountAsync();
            var totalCandidates = await _candidateRepository.CountAsync();
            var totalJobs = await _jobService.GetAllJobsAsync();
            var pendingJobs = await _jobService.GetPendingJobsAsync();
            var totalCategories = await _categoryRepository.CountAsync();
            var totalApplications = await _applicationRepository.CountAsync();

            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalEmployers = totalEmployers;
            ViewBag.TotalCandidates = totalCandidates;
            ViewBag.TotalJobs = totalJobs.Data?.Count() ?? 0;
            ViewBag.PendingJobs = pendingJobs.Data?.Count() ?? 0;
            ViewBag.TotalCategories = totalCategories;
            ViewBag.TotalApplications = totalApplications;

            return View();
        }

        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users.ToListAsync();
            var userRoles = new Dictionary<string, IList<string>>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userRoles[user.Id] = roles;
            }

            ViewBag.UserRoles = userRoles;
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.IsActive = !user.IsActive;
                await _userManager.UpdateAsync(user);
                TempData["Success"] = $"User {user.Email} status updated";
            }

            return RedirectToAction("Users");
        }

        public async Task<IActionResult> PendingJobs()
        {
            var result = await _jobService.GetPendingJobsAsync();
            return View(result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveJob(int id)
        {
            var result = await _jobService.ApproveJobAsync(id);
            if (result.Success)
                TempData["Success"] = result.Message;
            else
                TempData["Error"] = result.Message;

            return RedirectToAction("PendingJobs");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectJob(int id)
        {
            var result = await _jobService.RejectJobAsync(id);
            if (result.Success)
                TempData["Success"] = result.Message;
            else
                TempData["Error"] = result.Message;

            return RedirectToAction("PendingJobs");
        }

        public async Task<IActionResult> Categories()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return View(categories);
        }

        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(Category model)
        {
            if (ModelState.IsValid)
            {
                model.CreatedAt = DateTime.UtcNow;
                await _categoryRepository.AddAsync(model);
                TempData["Success"] = "Category created successfully";
                return RedirectToAction("Categories");
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditCategory(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                TempData["Error"] = "Category not found";
                return RedirectToAction("Categories");
            }

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(int id, Category model)
        {
            if (id != model.Id)
            {
                TempData["Error"] = "Category mismatch";
                return RedirectToAction("Categories");
            }

            if (ModelState.IsValid)
            {
                model.UpdatedAt = DateTime.UtcNow;
                await _categoryRepository.UpdateAsync(model);
                TempData["Success"] = "Category updated successfully";
                return RedirectToAction("Categories");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category != null)
            {
                await _categoryRepository.DeleteAsync(category);
                TempData["Success"] = "Category deleted successfully";
            }

            return RedirectToAction("Categories");
        }

        public async Task<IActionResult> Reports()
        {
            var totalJobs = await _jobService.GetAllJobsAsync();
            var jobsData = totalJobs.Data ?? new List<JobResponseDto>();

            var approvedJobs = jobsData.Count(j => j.IsApproved);
            var pendingJobs = jobsData.Count(j => !j.IsApproved);
            var expiredJobs = jobsData.Count(j => j.Deadline < DateTime.UtcNow);

            var categories = await _categoryRepository.GetAllAsync() ?? new List<Category>();
            var jobsByCategory = new Dictionary<string, int>();

            foreach (var category in categories)
            {
                jobsByCategory[category.Name] = jobsData.Count(j => j.CategoryName == category.Name);
            }

            ViewBag.TotalJobs = jobsData.Count();
            ViewBag.ApprovedJobs = approvedJobs;
            ViewBag.PendingJobs = pendingJobs;
            ViewBag.ExpiredJobs = expiredJobs;
            ViewBag.JobsByCategory = jobsByCategory;

            return View();
        }
    }
}