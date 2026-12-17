using HospitalSystem.Application.Interfaces;
using HospitalSystem.Domain.Entities;
using HospitalSystem.Domain.Interfaces;

namespace HospitalSystem.Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IRepository<Appointment> _repository;

    public AppointmentService(IRepository<Appointment> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Appointment>> GetAllAppointmentsAsync()
    {
        return await _repository.GetAllAsync(a => a.Doctor!, a => a.Patient!);
    }

    public async Task<Appointment> CreateAppointmentAsync(Appointment appointment)
    {
        ValidateAppointmentDate(appointment.AppointmentDate);

        var existingAppointments = await _repository.GetAllAsync();
        bool isDoctorBusy = existingAppointments.Any(a =>
            a.DoctorId == appointment.DoctorId &&
            a.AppointmentDate == appointment.AppointmentDate);

        if (isDoctorBusy)
            throw new InvalidOperationException("This doctor is already booked for the selected time.");

        await _repository.AddAsync(appointment);
        return appointment;
    }

    public async Task<Appointment?> UpdateAppointmentAsync(int id, Appointment updatedAppointment)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
            return null;

        ValidateAppointmentDate(updatedAppointment.AppointmentDate);

        var allAppointments = await _repository.GetAllAsync();
        bool isDoctorBusy = allAppointments.Any(a =>
            a.Id != id &&
            a.DoctorId == updatedAppointment.DoctorId &&
            a.AppointmentDate == updatedAppointment.AppointmentDate);

        if (isDoctorBusy)
            throw new InvalidOperationException("This doctor is already booked for the selected time.");

        existing.AppointmentDate = updatedAppointment.AppointmentDate;
        existing.Reason = updatedAppointment.Reason;
        existing.DoctorId = updatedAppointment.DoctorId;
        existing.PatientId = updatedAppointment.PatientId;

        await _repository.UpdateAsync(existing);
        return existing;
    }

    public async Task<bool> DeleteAppointmentAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
            return false;

        await _repository.DeleteAsync(existing);
        return true;
    }

    // Общая проверка даты и рабочих часов (Пн-Пт, с 09:00 до 16:00, ровно в начале часа)
    private static void ValidateAppointmentDate(DateTime date)
    {
        if (date < DateTime.Now)
            throw new InvalidOperationException("Cannot book an appointment in the past.");

        if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
            throw new InvalidOperationException("Appointments are available only from Monday to Friday.");

        if (date.Hour < 9 || date.Hour > 16 || date.Minute != 0)
            throw new InvalidOperationException("Appointments are available only between 09:00 and 16:00 on the hour.");
    }
}