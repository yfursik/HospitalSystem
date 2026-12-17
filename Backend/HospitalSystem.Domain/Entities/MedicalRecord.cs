using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalSystem.Domain.Entities;

[Table("MedicalRecords")]
public class MedicalRecord : BaseEntity
{
    [Required]
    public DateTime DateCreated { get; set; }

    [Required]
    [MinLength(3, ErrorMessage = "Description must be at least 3 characters long.")]
    public string Description { get; set; } = string.Empty;

    [ForeignKey("Patient")]
    [Range(1, int.MaxValue, ErrorMessage = "PatientId must be greater than 0.")]
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    [ForeignKey("Doctor")]
    [Range(1, int.MaxValue, ErrorMessage = "DoctorId must be greater than 0.")]
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
}