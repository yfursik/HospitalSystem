using HospitalSystem.Application.Interfaces;
using HospitalSystem.Domain.Entities;
using HospitalSystem.Domain.Interfaces;

namespace HospitalSystem.Application.Services;

public class MedicalRecordService : IMedicalRecordService
{
    private readonly IRepository<MedicalRecord> _repository;

    public MedicalRecordService(IRepository<MedicalRecord> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<MedicalRecord>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<IEnumerable<MedicalRecord>> GetByPatientIdAsync(int patientId)
    {
        var all = await _repository.GetAllAsync();
        return all.Where(r => r.PatientId == patientId);
    }

    public async Task<MedicalRecord> CreateAsync(MedicalRecord record)
    {
        await _repository.AddAsync(record);
        return record;
    }

    public async Task<MedicalRecord> UpdateAsync(int id, MedicalRecord record)
    {
        record.Id = id;
        await _repository.UpdateAsync(record);
        return record;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
            return false;

        await _repository.DeleteAsync(existing);
        return true;
    }
}