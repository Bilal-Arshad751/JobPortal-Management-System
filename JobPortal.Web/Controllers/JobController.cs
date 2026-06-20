using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using JobPortal.Application.DTOs.Application;
using JobPortal.Application.Interfaces;
using JobPortal.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using JobPortal.Domain.Interfaces;

namespace JobPortal.Web.Controllers
{
    public class JobController : Controller
    {
        private readonly IApplicationService _applicationService;
        private readonly IGenericRepository<Candidate> _candidateRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public JobController(
            IApplicationService applicationService,
            IGenericRepository<Candidate> candidateRepository,
            UserManager<ApplicationUser> userManager)
        {
            _applicationService = applicationService;
            _candidateRepository = candidateRepository;
            _userManager = userManager;
        }

        // ✅ POST: Submit Application (Modal se aayega)
        [Authorize(Roles = "Candidate")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(ApplyJobDto model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["Error"] = "Please login first";
                return RedirectToAction("Login", "Account");
            }

            var candidates = await _candidateRepository.FindAsync(c => c.UserId == user.Id);
            var candidate = candidates.FirstOrDefault();

            if (candidate == null)
            {
                TempData["Error"] = "Candidate profile not found";
                return RedirectToAction("Profile", "Candidate");
            }

            // ✅ DEBUG LOG
            System.Diagnostics.Debug.WriteLine($"=== APPLY ACTION ===");
            System.Diagnostics.Debug.WriteLine($"JobId: {model.JobId}");
            System.Diagnostics.Debug.WriteLine($"CandidateId: {candidate.Id}");

            var result = await _applicationService.ApplyForJobAsync(model, candidate.Id);

            // ✅ Check result
            System.Diagnostics.Debug.WriteLine($"Apply Result - Success: {result.Success}, Message: {result.Message}");

            if (result.Success)
                TempData["Success"] = result.Message;
            else
                TempData["Error"] = result.Message;

            return RedirectToAction("JobDetails", "Home", new { id = model.JobId });
        }

        // ✅ Withdraw Application
        [Authorize(Roles = "Candidate")]
        [HttpPost]
        public async Task<IActionResult> Withdraw(int applicationId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Json(new { success = false, message = "User not found" });
            }

            var candidates = await _candidateRepository.FindAsync(c => c.UserId == user.Id);
            var candidate = candidates.FirstOrDefault();

            if (candidate == null)
            {
                return Json(new { success = false, message = "Candidate not found" });
            }

            var result = await _applicationService.WithdrawApplicationAsync(applicationId, candidate.Id);
            return Json(new { success = result.Success, message = result.Message });
        }
    }
}