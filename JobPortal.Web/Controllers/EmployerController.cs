using JobPortal.Application.DTOs.Job;
using JobPortal.Application.Interfaces;
using JobPortal.Domain.Entities;
using JobPortal.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.Web.Controllers
{
    [Authorize(Roles = "Employer")]
    public class EmployerController : Controller
    {
        private readonly IJobService _jobService;
        private readonly IGenericRepository<Employer> _employerRepository;
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IApplicationService _applicationService;

        public EmployerController(
            IJobService jobService,
            IGenericRepository<Employer> employerRepository,
            IGenericRepository<Category> categoryRepository,
            UserManager<ApplicationUser> userManager,
            IApplicationService applicationService)
        {
            _jobService = jobService;
            _employerRepository = employerRepository;
            _categoryRepository = categoryRepository;
            _userManager = userManager;
            _applicationService = applicationService;
        }

        private async Task<int> GetCurrentEmployerId()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return 0;

            var employer = await _employerRepository.FindAsync(e => e.UserId == user.Id);
            return employer.FirstOrDefault()?.Id ?? 0;
        }

        public async Task<IActionResult> Dashboard()
        {
            var employerId = await GetCurrentEmployerId();
            var jobsResult = await _jobService.GetJobsByEmployerAsync(employerId);
            var jobs = jobsResult.Data?.ToList() ?? new List<JobResponseDto>();

            ViewBag.TotalJobs = jobs.Count;
            ViewBag.ActiveJobs = jobs.Count(j => j.IsApproved && j.Deadline > DateTime.UtcNow);
            ViewBag.PendingJobs = jobs.Count(j => !j.IsApproved);
            ViewBag.TotalApplications = jobs.Sum(j => j.ApplicationsCount);

            return View(jobs);
        }

        [HttpGet]
        public async Task<IActionResult> CreateJob()
        {
            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateJob(CreateJobDto model)
        {
            if (ModelState.IsValid)
            {
                var employerId = await GetCurrentEmployerId();
                var result = await _jobService.CreateJobAsync(model, employerId);

                if (result.Success)
                {
                    TempData["Success"] = result.Message;
                    return RedirectToAction("Dashboard");
                }

                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error);
            }

            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditJob(int id)
        {
            var employerId = await GetCurrentEmployerId();
            var result = await _jobService.GetJobByIdAsync(id);

            if (!result.Success || result.Data == null)
            {
                TempData["Error"] = "Job not found";
                return RedirectToAction("Dashboard");
            }

            var jobsResult = await _jobService.GetJobsByEmployerAsync(employerId);
            if (!jobsResult.Data.Any(j => j.Id == id))
            {
                TempData["Error"] = "You can only edit your own jobs";
                return RedirectToAction("Dashboard");
            }

            var editModel = new CreateJobDto
            {
                Title = result.Data.Title,
                Description = result.Data.Description,
                Requirements = result.Data.Requirements,
                Location = result.Data.Location,
                JobType = result.Data.JobType,
                ExperienceLevel = result.Data.ExperienceLevel,
                SalaryRange = result.Data.SalaryRange,
                CategoryId = result.Data.CategoryId,
                Deadline = result.Data.Deadline
            };

            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            return View(editModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditJob(int id, CreateJobDto model)
        {
            if (ModelState.IsValid)
            {
                var employerId = await GetCurrentEmployerId();
                var result = await _jobService.UpdateJobAsync(id, model, employerId);

                if (result.Success)
                {
                    TempData["Success"] = result.Message;
                    return RedirectToAction("Dashboard");
                }

                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error);
            }

            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteJob(int id)
        {
            var employerId = await GetCurrentEmployerId();
            var result = await _jobService.DeleteJobAsync(id, employerId);
            return Json(new { success = result.Success, message = result.Message });
        }

        public async Task<IActionResult> Applications()
        {
            var employerId = await GetCurrentEmployerId();
            var jobsResult = await _jobService.GetJobsByEmployerAsync(employerId);
            var jobs = jobsResult.Data?.ToList() ?? new List<JobResponseDto>();

            ViewBag.TotalApplications = jobs.Sum(j => j.ApplicationsCount);
            return View(jobs);
        }

        public async Task<IActionResult> ApplicationDetails(int id)
        {
            var result = await _applicationService.GetApplicationByIdAsync(id);
            if (!result.Success || result.Data == null)
            {
                TempData["Error"] = "Application not found";
                return RedirectToAction("Applications");
            }
            return View(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateApplicationStatus(int applicationId, string status)
        {
            var result = await _applicationService.UpdateApplicationStatusAsync(applicationId, status);
            TempData[result.Success ? "Success" : "Error"] = result.Message;
            return RedirectToAction("ApplicationDetails", new { id = applicationId });
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["Error"] = "User not found!";
                return RedirectToAction("Dashboard");
            }

            var employer = (await _employerRepository.FindAsync(e => e.UserId == user.Id)).FirstOrDefault();

            if (employer == null)
            {
                TempData["Error"] = "Employer profile not found!";
                return RedirectToAction("Dashboard");
            }

            return View(employer);
        }
    }
}