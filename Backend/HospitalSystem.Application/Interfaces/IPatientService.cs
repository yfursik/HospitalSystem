using HospitalSystem.Domain.Entities;

namespace HospitalSystem.Application.Interfaces;

public interface IPatientService
{
    Task<IEnumerable<Patient>> GetAllPatientsAsync();
    Task<Patient> CreatePatientAsync(Patient patient);
}