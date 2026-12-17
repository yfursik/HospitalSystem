using HospitalSystem.Application.Interfaces;
using HospitalSystem.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalSystem.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
// Správa pacientů je dostupná pouze pro roli Admin
[Authorize(Roles = "Admin")]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;

    public PatientsController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Patient>>> GetAllPatients()
    {
        var patients = await _patientService.GetAllPatientsAsync();
        return Ok(patients);
    }

    [HttpPost]
    public async Task<ActionResult<Patient>> CreatePatient([FromBody] Patient patient)
    {
        var createdPatient = await _patientService.CreatePatientAsync(patient);
        return Ok(createdPatient);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePatient(int id, [FromBody] Patient patient)
    {
        var updated = await _patientService.UpdatePatientAsync(id, patient);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePatient(int id)
    {
        var deleted = await _patientService.DeletePatientAsync(id);
        if (!deleted)
            return NotFound(new { message = "Patient not found." });

        return NoContent();
    }
}