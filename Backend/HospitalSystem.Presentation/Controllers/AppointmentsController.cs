using HospitalSystem.Application.Interfaces;
using HospitalSystem.Domain.Entities;
using HospitalSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalSystem.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
// Všechny endpointy vyžadují přihlášení (platný JWT token)
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    // Pomocná metoda: získá patientId z claimu v JWT tokenu aktuálního uživatele
    private int? GetCurrentPatientId()
    {
        var claim = User.FindFirst("patientId")?.Value;
        return int.TryParse(claim, out int id) ? id : null;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var appointments = await _appointmentService.GetAllAppointmentsAsync();

        // Admin vidí všechny návštěvy, pacient pouze své vlastní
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
        // Běžnému pacientovi vždy dosadíme PatientId z tokenu, nemůže tedy vytvořit návštěvu za jiného pacienta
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
            // Porušení obchodních pravidel ze služby vracíme jako 400 Bad Request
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

        // Ověříme, že pacient upravuje právě svou vlastní návštěvu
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

        // Ověříme, že pacient maže právě svou vlastní návštěvu
        if (!User.IsInRole("Admin") && existing.PatientId != GetCurrentPatientId())
            return Forbid();

        await _appointmentService.DeleteAppointmentAsync(id);
        return NoContent();
    }
}