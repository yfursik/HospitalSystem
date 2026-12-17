using HospitalSystem.Application.Interfaces;
using HospitalSystem.Domain.Entities;
using HospitalSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalSystem.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    // Вспомогательный метод: достаем patientId из JWT-токена текущего пользователя
    private int? GetCurrentPatientId()
    {
        var claim = User.FindFirst("patientId")?.Value;
        return int.TryParse(claim, out int id) ? id : null;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var appointments = await _appointmentService.GetAllAppointmentsAsync();

        // Админ видит все записи, а пациент — только свои
        if (!User.IsInRole("Admin"))
        {
            var patientId = GetCurrentPatientId();
            appointments = appointments.Where(a => a.PatientId == patientId);
        }

        return Ok(appointments);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Appointment appointment)
    {
        // Обычному пациенту принудительно подставляем его PatientId из токена
        if (!User.IsInRole("Admin"))
        {
            var patientId = GetCurrentPatientId();
            if (patientId == null)
                return Forbid();

            appointment.PatientId = patientId.Value;
        }

        try
        {
            var created = await _appointmentService.CreateAppointmentAsync(appointment);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Appointment appointment)
    {
        var all = await _appointmentService.GetAllAppointmentsAsync();
        var existing = all.FirstOrDefault(a => a.Id == id);
        if (existing == null)
            return NotFound(new { message = "Appointment not found." });

        // Проверяем, что пациент редактирует именно свою запись
        if (!User.IsInRole("Admin"))
        {
            var patientId = GetCurrentPatientId();
            if (existing.PatientId != patientId)
                return Forbid();

            appointment.PatientId = patientId.Value;
        }

        try
        {
            var updated = await _appointmentService.UpdateAppointmentAsync(id, appointment);
            return Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var all = await _appointmentService.GetAllAppointmentsAsync();
        var existing = all.FirstOrDefault(a => a.Id == id);
        if (existing == null)
            return NotFound(new { message = "Appointment not found." });

        // Проверяем, что пациент удаляет именно свою запись
        if (!User.IsInRole("Admin") && existing.PatientId != GetCurrentPatientId())
            return Forbid();

        await _appointmentService.DeleteAppointmentAsync(id);
        return NoContent();
    }
}