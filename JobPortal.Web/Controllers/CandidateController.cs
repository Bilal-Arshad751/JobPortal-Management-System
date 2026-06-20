using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using JobPortal.Application.Interfaces;
using JobPortal.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using JobPortal.Domain.Interfaces;
using JobPortal.Application.DTOs.Application;

namespace JobPortal.Web.Controllers
{
    [Authorize(Roles = "Candidate")]
    public class CandidateController : Controller
    {
        private readonly IApplicationService _applicationService;
        private readonly IGenericRepository<Candidate> _candidateRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public CandidateController(
            IApplicationService applicationService,
            IGenericRepository<Candidate> candidateRepository,
            UserManager<ApplicationUser> userManager)
        {
            _applicationService = applicationService;
            _candidateRepository = candidateRepository;
            _userManager = userManager;
        }

        private async Task<int?> GetCurrentCandidateId()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return null;

            var candidates = await _candidateRepository.FindAsync(c => c.UserId == user.Id);
            return candidates.FirstOrDefault()?.Id;
        }

        // ==========================================
        // ✅ MY APPLICATIONS
        // ==========================================
        public async Task<IActionResult> MyApplications()
        {
            try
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
                    TempData["Error"] = "Candidate profile not found. Please complete your profile.";
                    return RedirectToAction("Profile");
                }

                var result = await _applicationService.GetApplicationsByCandidateAsync(candidate.Id);

                // ✅ Debug
                System.Diagnostics.Debug.WriteLine($"MyApplications - CandidateId: {candidate.Id}, Applications: {result.Data?.Count() ?? 0}");

                return View(result.Data ?? new List<ApplicationResponseDto>());
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading applications: {ex.Message}";
                return View(new List<ApplicationResponseDto>());
            }
        }

        // ==========================================
        // ✅ PROFILE - GET
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Profile(bool showEdit = false)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    TempData["Error"] = "User not found";
                    return RedirectToAction("Index", "Home");
                }

                var candidates = await _candidateRepository.FindAsync(c => c.UserId == user.Id);
                var candidate = candidates.FirstOrDefault();

                if (candidate == null)
                {
                    candidate = new Candidate
                    {
                        UserId = user.Id,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _candidateRepository.AddAsync(candidate);
                }

                ViewBag.User = user;
                ViewBag.ShowEditForm = showEdit;

                return View(candidate);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading profile: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

        // ==========================================
        // ✅ UPDATE PROFILE - POST
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(Candidate model)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    TempData["Error"] = "User not found";
                    return RedirectToAction("Profile");
                }

                var candidates = await _candidateRepository.FindAsync(c => c.UserId == user.Id);
                var candidate = candidates.FirstOrDefault();

                if (candidate == null)
                {
                    TempData["Error"] = "Candidate profile not found";
                    return RedirectToAction("Profile");
                }

                // ✅ UPDATE FIELDS
                candidate.Skills = model.Skills ?? candidate.Skills;
                candidate.Experience = model.Experience ?? candidate.Experience;
                candidate.Education = model.Education ?? candidate.Education;
                candidate.CurrentLocation = model.CurrentLocation ?? candidate.CurrentLocation;
                candidate.DateOfBirth = model.DateOfBirth ?? candidate.DateOfBirth;
                candidate.LinkedInProfile = model.LinkedInProfile ?? candidate.LinkedInProfile;
                candidate.GitHubProfile = model.GitHubProfile ?? candidate.GitHubProfile;
                candidate.UpdatedAt = DateTime.UtcNow;

                await _candidateRepository.UpdateAsync(candidate);

                TempData["Success"] = "Profile updated successfully!";
                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating profile: {ex.Message}";
                return RedirectToAction("Profile");
            }
        }

        // ==========================================
        // ✅ UPLOAD RESUME
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadResume(IFormFile resumeFile)
        {
            try
            {
                if (resumeFile == null || resumeFile.Length == 0)
                {
                    TempData["Error"] = "Please select a file to upload.";
                    return RedirectToAction("Profile");
                }

                if (resumeFile.Length > 5 * 1024 * 1024)
                {
                    TempData["Error"] = "File size exceeds 5MB limit.";
                    return RedirectToAction("Profile");
                }

                var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
                var extension = Path.GetExtension(resumeFile.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(extension))
                {
                    TempData["Error"] = "Only PDF, DOC, and DOCX files are allowed.";
                    return RedirectToAction("Profile");
                }

                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    TempData["Error"] = "User not found";
                    return RedirectToAction("Profile");
                }

                var candidates = await _candidateRepository.FindAsync(c => c.UserId == user.Id);
                var candidate = candidates.FirstOrDefault();

                if (candidate == null)
                {
                    candidate = new Candidate
                    {
                        UserId = user.Id,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _candidateRepository.AddAsync(candidate);
                }

                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "resumes");
                Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{user.Id}_{DateTime.UtcNow.Ticks}{extension}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await resumeFile.CopyToAsync(stream);
                }

                candidate.ResumeUrl = $"/uploads/resumes/{fileName}";
                candidate.UpdatedAt = DateTime.UtcNow;
                await _candidateRepository.UpdateAsync(candidate);

                TempData["Success"] = "Resume uploaded successfully!";
                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to upload resume: {ex.Message}";
                return RedirectToAction("Profile");
            }
        }
    }
}