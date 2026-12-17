using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HospitalSystem.Application.DTOs;
using HospitalSystem.Application.Interfaces;
using HospitalSystem.Domain.Entities;
using HospitalSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace HospitalSystem.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly IConfiguration _configuration;
    private readonly IRepository<Patient> _patientRepository;

    public AuthService(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        IConfiguration configuration,
        IRepository<Patient> patientRepository)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
        _patientRepository = patientRepository;
    }

    public async Task<RegisterResult> RegisterAsync(RegisterDto dto)
    {
        // 1. Vytvoříme účet v ASP.NET Identity
        var user = new IdentityUser { UserName = dto.Email, Email = dto.Email };
        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => new AuthError(e.Code, e.Description));
            return new RegisterResult(false, Errors: errors);
        }

        // 2. Přiřadíme roli Patient
        await _userManager.AddToRoleAsync(user, "Patient");

        // 3. Vytvoříme kartu pacienta v tabulce Patients a propojíme ji s user.Id
        var patient = new Patient
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            UserId = user.Id
        };
        await _patientRepository.AddAsync(patient);

        return new RegisterResult(true, PatientId: patient.Id);
    }

    public async Task<LoginResult> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return new LoginResult(false, ErrorMessage: "Invalid email or password.");

        var roles = await _userManager.GetRolesAsync(user);

        // Najdeme propojeného pacienta podle UserId (Admin ho mít nemusí, pak je null)
        var allPatients = await _patientRepository.GetAllAsync();
        var patient = allPatients.FirstOrDefault(p => p.UserId == user.Id);

        var token = GenerateJwtToken(user, roles, patient?.Id);

        return new LoginResult(true, token, user.Email, roles, patient?.Id);
    }

    public async Task<AdminLoginResult> AdminLoginAsync(string email, string password)
    {
        // Do administrace se smí přihlásit pouze uživatel s rolí Admin
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null || !await _userManager.IsInRoleAsync(user, "Admin"))
            return new AdminLoginResult(false, "Invalid credentials or insufficient permissions (Admin role required).");

        // SignInManager vytvoří autentizační cookie (schéma Identity.Application), nikoliv JWT token
        var result = await _signInManager.PasswordSignInAsync(
            user, password, isPersistent: false, lockoutOnFailure: false);

        if (!result.Succeeded)
            return new AdminLoginResult(false, "Invalid email or password.");

        return new AdminLoginResult(true);
    }

    public async Task AdminLogoutAsync()
    {
        await _signInManager.SignOutAsync();
    }

    private string GenerateJwtToken(IdentityUser user, IList<string> roles, int? patientId)
    {
        // Claims jsou údaje vložené přímo do JWT tokenu
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        
        if (patientId.HasValue)
            claims.Add(new Claim("patientId", patientId.Value.ToString()));
        
        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(3),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}