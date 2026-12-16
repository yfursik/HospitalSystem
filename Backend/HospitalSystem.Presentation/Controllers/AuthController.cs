using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HospitalSystem.Domain.Entities;
using HospitalSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace HospitalSystem.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IConfiguration _configuration;
    private readonly IRepository<Patient> _patientRepository;

    public AuthController(
        UserManager<IdentityUser> userManager,
        IConfiguration configuration,
        IRepository<Patient> patientRepository)
    {
        _userManager = userManager;
        _configuration = configuration;
        _patientRepository = patientRepository;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        // 1. Создаем аккаунт в ASP.NET Identity
        var user = new IdentityUser { UserName = dto.Email, Email = dto.Email };
        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        // 2. Выдаем роль Patient
        await _userManager.AddToRoleAsync(user, "Patient");

        // 3. Создаем карточку пациента в нашей таблице Patients и связываем с user.Id
        var patient = new Patient
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            UserId = user.Id
        };
        await _patientRepository.AddAsync(patient);

        return Ok(new { message = "Пользователь успешно зарегистрирован", patientId = patient.Id });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return Unauthorized(new { message = "Неверный email или пароль" });

        var roles = await _userManager.GetRolesAsync(user);

        // Ищем связанного пациента по UserId (у Админа его может не быть, тогда будет null)
        var allPatients = await _patientRepository.GetAllAsync();
        var patient = allPatients.FirstOrDefault(p => p.UserId == user.Id);

        var token = GenerateJwtToken(user, roles, patient?.Id);

        return Ok(new
        {
            token,
            email = user.Email,
            roles,
            patientId = patient?.Id
        });
    }

    private string GenerateJwtToken(IdentityUser user, IList<string> roles, int? patientId)
    {
        // Claims — это данные, которые мы зашиваем внутрь JWT-токена
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        // Если это пациент, добавляем его PatientId в токен, чтобы контроллеры знали, кто делает запрос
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

// FirstName и LastName имеют значения по умолчанию, чтобы запрос не падал, если фронт их не передаст
public record RegisterDto(string Email, string Password, string FirstName = "Patient", string LastName = "");
public record LoginDto(string Email, string Password);