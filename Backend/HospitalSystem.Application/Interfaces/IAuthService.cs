using HospitalSystem.Application.DTOs;

namespace HospitalSystem.Application.Interfaces;

public interface IAuthService
{
    Task<RegisterResult> RegisterAsync(RegisterDto dto);
    Task<LoginResult> LoginAsync(LoginDto dto);
    Task<AdminLoginResult> AdminLoginAsync(string email, string password);
    Task AdminLogoutAsync();
}