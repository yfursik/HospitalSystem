using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalSystem.Domain.Entities;

[Table("Patients")]
public class Patient : BaseEntity
{
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [StringLength(11)]
    [RegularExpression(@"^\d{6}/?\d{3,4}$", ErrorMessage = "PersonalNumber must be in format YYMMDD/XXXX or YYMMDDXXXX.")]
    public string PersonalNumber { get; set; } = string.Empty; // Rodné číslo

    // Odkaz na Id uživatele z tabulky AspNetUsers (Identity)
    public string? UserId { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}