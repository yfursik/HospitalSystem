using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HospitalSystem.Domain.Validation;

namespace HospitalSystem.Domain.Entities;

[Table("Appointments")]
public class Appointment : BaseEntity
{
    [Required]
    [FutureDate]
    public DateTime AppointmentDate { get; set; }

    [Required]
    [StringLength(255)]
    public string Reason { get; set; } = string.Empty;

    [ForeignKey("Doctor")]
    [Range(1, int.MaxValue, ErrorMessage = "DoctorId must be greater than 0.")]
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    [ForeignKey("Patient")]
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }
} 