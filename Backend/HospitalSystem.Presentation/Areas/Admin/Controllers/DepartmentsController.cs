using HospitalSystem.Application.Interfaces;
using HospitalSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HospitalSystem.Presentation.Areas.Admin.Controllers;

// Atribut [Area("Admin")] určuje, že kontroler patří do složky Areas/Admin
// Přístup má pouze role Admin; autentizace probíhá přes cookie (Identity.Application),
// protože výchozí schéma aplikace je JWT pro REST API
[Area("Admin")]
[Authorize(Roles = "Admin", AuthenticationSchemes = "Identity.Application")]
public class DepartmentsController : Controller
{
    private readonly IDepartmentService _departmentService;

    public DepartmentsController(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    // GET: /Admin/Departments — zobrazí seznam všech oddělení
    public async Task<IActionResult> Index()
    {
        var departments = await _departmentService.GetAllDepartmentsAsync();
        return View(departments);
    }

    // GET: /Admin/Departments/Create — otevře formulář pro vytvoření
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Admin/Departments/Create — uloží nové oddělení
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Department department)
    {
        if (!ModelState.IsValid)
            return View(department);

        await _departmentService.CreateDepartmentAsync(department);
        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Departments/Edit/1 — otevře formulář pro úpravu
    public async Task<IActionResult> Edit(int id)
    {
        var all = await _departmentService.GetAllDepartmentsAsync();
        var department = all.FirstOrDefault(d => d.Id == id);
        if (department == null)
            return NotFound();

        return View(department);
    }

    // POST: /Admin/Departments/Edit/1 — uloží změny
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Department department)
    {
        if (!ModelState.IsValid)
            return View(department);

        await _departmentService.UpdateDepartmentAsync(id, department);
        return RedirectToAction(nameof(Index));
    }

    // POST: /Admin/Departments/Delete/1 — smaže oddělení
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _departmentService.DeleteDepartmentAsync(id);
        return RedirectToAction(nameof(Index));
    }
}