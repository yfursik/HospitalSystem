using System.ComponentModel.DataAnnotations;

namespace HospitalSystem.Application.DTOs;

public class RegisterDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;

    // Výchozí hodnoty zabrání chybě, pokud frontend pošle jen e-mail a heslo
    [StringLength(100)]
    public string FirstName { get; set; } = "Patient";

    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;
}

public class LoginDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public record AuthError(string Code, string Description);

public record RegisterResult(bool Succeeded, int? PatientId = null, IEnumerable<AuthError>? Errors = null);

public record LoginResult(
    bool Succeeded,
    string? Token = null,
    string? Email = null,
    IList<string>? Roles = null,
    int? PatientId = null,
    string? ErrorMessage = null);

public record AdminLoginResult(bool Succeeded, string? ErrorMessage = null);