using HospitalSystem.Domain.Entities;

namespace HospitalSystem.Application.Interfaces;

public interface IMedicalRecordService
{
    Task<IEnumerable<MedicalRecord>> GetAllAsync();
    Task<IEnumerable<MedicalRecord>> GetByPatientIdAsync(int patientId);
    Task<MedicalRecord> CreateAsync(MedicalRecord record);
    Task<MedicalRecord> UpdateAsync(int id, MedicalRecord record);
    Task<bool> DeleteAsync(int id);
}