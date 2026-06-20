using JobPortal.Application.DTOs.Job;
using JobPortal.Application.Interfaces;
using JobPortal.Domain.Entities;
using JobPortal.Domain.Interfaces;
using JobPortal.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IJobService _jobService;
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly IGenericRepository<Candidate> _candidateRepository;
        private readonly IApplicationService _applicationService;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(
            IJobService jobService,
            IGenericRepository<Category> categoryRepository,
            IGenericRepository<Candidate> candidateRepository,
            IApplicationService applicationService,
            UserManager<ApplicationUser> userManager)
        {
            _jobService = jobService;
            _categoryRepository = categoryRepository;
            _candidateRepository = candidateRepository;
            _applicationService = applicationService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var jobsResult = await _jobService.GetAllJobsAsync();
            var categories = await _categoryRepository.GetAllAsync() ?? new List<Category>();

            ViewBag.Categories = categories.Take(6);
            ViewBag.RecentJobs = jobsResult.Data?.Take(10) ?? new List<JobResponseDto>();

            return View();
        }

        public async Task<IActionResult> Jobs(string? searchTerm, int? categoryId, string? location, string? jobType)
        {
            var result = await _jobService.SearchJobsAsync(
                searchTerm ?? "",
                categoryId,
                location ?? "",
                jobType ?? ""
            );

            var categories = await _categoryRepository.GetAllAsync() ?? new List<Category>();

            ViewBag.Categories = categories;
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SelectedCategory = categoryId;
            ViewBag.Location = location;

            return View(result.Data ?? new List<JobResponseDto>());
        }

        public async Task<IActionResult> JobDetails(int id)
        {
            try
            {
                var result = await _jobService.GetJobByIdAsync(id);

                if (!result.Success || result.Data == null)
                {
                    TempData["Error"] = "Job not found";
                    return RedirectToAction("Jobs");
                }

                // ✅ Candidate check
                if (User.Identity?.IsAuthenticated == true && User.IsInRole("Candidate"))
                {
                    var user = await _userManager.GetUserAsync(User);
                    if (user != null)
                    {
                        var candidates = await _candidateRepository.FindAsync(c => c.UserId == user.Id);
                        var candidate = candidates.FirstOrDefault();

                        if (candidate != null)
                        {
                            var hasAppliedResult = await _applicationService.HasUserAppliedAsync(id, candidate.Id);
                            ViewBag.HasApplied = hasAppliedResult.Data;
                            ViewBag.HasResume = !string.IsNullOrEmpty(candidate.ResumeUrl);
                        }
                        else
                        {
                            ViewBag.HasApplied = false;
                            ViewBag.HasResume = false;
                        }
                    }
                }
                else
                {
                    ViewBag.HasApplied = false;
                    ViewBag.HasResume = false;
                }

                return View(result.Data);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading job details: {ex.Message}";
                return RedirectToAction("Jobs");
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}