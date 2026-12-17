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
        // 1. Vytvoříme účet v ASP.NET Identity
        var user = new IdentityUser { UserName = dto.Email, Email = dto.Email };
        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        // 2. Přiřadíme roli Patient
        await _userManager.AddToRoleAsync(user, "Patient");

        // 3. Vytvoříme kartu pacienta v naší tabulce Patients a propojíme ji s user.Id
        var patient = new Patient
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            UserId = user.Id
        };
        await _patientRepository.AddAsync(patient);

        return Ok(new { message = "User registered successfully.", patientId = patient.Id });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return Unauthorized(new { message = "Invalid email or password." });

        var roles = await _userManager.GetRolesAsync(user);

        // Najdeme propojeného pacienta podle UserId (Admin ho mít nemusí, pak je hodnota null)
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
        // Claims jsou údaje, které vkládáme přímo do JWT tokenu
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        // Pokud jde o pacienta, přidáme do tokenu jeho PatientId, aby kontrolery věděly, kdo požadavek posílá
        if (patientId.HasValue)
            claims.Add(new Claim("patientId", patientId.Value.ToString()));

        // Role jako ClaimTypes.Role – díky tomu fungují User.IsInRole() i [Authorize(Roles = ...)]
        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        // Token podepisujeme symetrickým klíčem z konfigurace (HMAC-SHA256), platnost je 3 hodiny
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

// FirstName a LastName mají výchozí hodnoty, aby požadavek neselhal, pokud je frontend nepošle
public record RegisterDto(string Email, string Password, string FirstName = "Patient", string LastName = "");
public record LoginDto(string Email, string Password);