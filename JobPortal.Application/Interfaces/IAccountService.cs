using JobPortal.Application.DTOs.Auth;
using JobPortal.Application.DTOs.Common;
using JobPortal.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace JobPortal.Application.Interfaces
{
    public interface IAccountService
    {
        Task<ResponseDto<object>> RegisterAsync(RegisterDto model);
        Task<SignInResult> LoginAsync(LoginDto model);
        Task LogoutAsync();
        Task<ResponseDto<object>> ChangePasswordAsync(string userId, string currentPassword, string newPassword);
        Task<bool> IsEmailTakenAsync(string email);
        Task<ApplicationUser?> GetUserByEmailAsync(string email);
    }
}