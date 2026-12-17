using HospitalSystem.Application.Interfaces;
using HospitalSystem.Domain.Entities;
using HospitalSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalSystem.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class MedicalRecordsController : ControllerBase
{
    private readonly IMedicalRecordService _medicalRecordService;

    public MedicalRecordsController(IMedicalRecordService medicalRecordService)
    {
        _medicalRecordService = medicalRecordService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
    {
        var records = await _medicalRecordService.GetAllAsync();
        return Ok(records);
    }

    [HttpGet("patient/{patientId}")]
    public async Task<IActionResult> GetByPatient(int patientId)
    {
        // Běžný pacient smí zobrazit pouze svou vlastní zdravotní dokumentaci (patientId z tokenu)
        if (!User.IsInRole("Admin"))
        {
            var claim = User.FindFirst("patientId")?.Value;
            if (!int.TryParse(claim, out int currentPatientId) || currentPatientId != patientId)
                return Forbid();
        }

        var records = await _medicalRecordService.GetByPatientIdAsync(patientId);
        return Ok(records);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] MedicalRecord record)
    {
        var created = await _medicalRecordService.CreateAsync(record);
        return CreatedAtAction(nameof(GetByPatient), new { patientId = created.PatientId }, created);
    }
    
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] MedicalRecord record)
    {
        var updated = await _medicalRecordService.UpdateAsync(id, record);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _medicalRecordService.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = "Medical record not found." });

        return NoContent();
    }
}