using HospitalSystem.Application.Interfaces;
using HospitalSystem.Domain.Entities;
using HospitalSystem.Domain.Interfaces;

namespace HospitalSystem.Application.Services;

public class PatientService : IPatientService
{
    private readonly IRepository<Patient> _repository;

    public PatientService(IRepository<Patient> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Patient>> GetAllPatientsAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Patient> CreatePatientAsync(Patient patient)
    {
        await _repository.AddAsync(patient);
        return patient;
    }

    public async Task<Patient> UpdatePatientAsync(int id, Patient patient)
    {
        patient.Id = id;
        await _repository.UpdateAsync(patient);
        return patient;
    }

    public async Task<bool> DeletePatientAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
            return false;

        await _repository.DeleteAsync(existing);
        return true;
    }
}