using Microsoft.AspNetCore.Identity;
using JobPortal.Application.DTOs.Auth;
using JobPortal.Application.DTOs.Common;
using JobPortal.Application.Interfaces;
using JobPortal.Domain.Entities;
using JobPortal.Domain.Interfaces;

namespace JobPortal.Application.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IGenericRepository<Employer> _employerRepository;
        private readonly IGenericRepository<Candidate> _candidateRepository;

        public AccountService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IGenericRepository<Employer> employerRepository,
            IGenericRepository<Candidate> candidateRepository)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _employerRepository = employerRepository;
            _candidateRepository = candidateRepository;
        }

        public async Task<ResponseDto<object>> RegisterAsync(RegisterDto model)
        {
            // Check if email already exists
            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                return ResponseDto<object>.ErrorResponse("Email already registered");
            }

            // Create user
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                UserType = model.UserType,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return ResponseDto<object>.ErrorResponse("Registration failed", errors);
            }

            // Add to role
            await _userManager.AddToRoleAsync(user, model.UserType);

            // Create specific profile based on user type
            if (model.UserType == "Employer")
            {
                var employer = new Employer
                {
                    UserId = user.Id,
                    CompanyName = model.CompanyName ?? string.Empty,
                    Industry = model.Industry ?? string.Empty,
                    PhoneNumber = model.PhoneNumber ?? string.Empty,
                    IsVerified = false
                };
                await _employerRepository.AddAsync(employer);
            }
            else if (model.UserType == "Candidate")
            {
                var candidate = new Candidate
                {
                    UserId = user.Id
                };
                await _candidateRepository.AddAsync(candidate);
            }

            // Sign in the user
            await _signInManager.SignInAsync(user, isPersistent: false);

            return ResponseDto<object>.SuccessResponse(new { user.Id, user.Email }, "Registration successful");
        }

        public async Task<SignInResult> LoginAsync(LoginDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return SignInResult.Failed;

            if (!user.IsActive)
                return SignInResult.Failed;

            return await _signInManager.PasswordSignInAsync(
                user, model.Password, model.RememberMe, lockoutOnFailure: true);
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<ResponseDto<object>> ChangePasswordAsync(string userId, string currentPassword, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return ResponseDto<object>.ErrorResponse("User not found");

            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return ResponseDto<object>.ErrorResponse("Password change failed", errors);
            }

            return ResponseDto<object>.SuccessResponse(null, "Password changed successfully");
        }

        public async Task<bool> IsEmailTakenAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email) != null;
        }

        public async Task<ApplicationUser?> GetUserByEmailAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }
    }
}