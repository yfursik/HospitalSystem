using HospitalSystem.Application.Interfaces;
using HospitalSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HospitalSystem.Presentation.Areas.Admin.Controllers;

// Атрибут [Area("Admin")] указывает, что этот контроллер относится к папке Areas/Admin
[Area("Admin")]
[Authorize(Roles = "Admin", AuthenticationSchemes = "Identity.Application")]
public class DepartmentsController : Controller
{
    private readonly IDepartmentService _departmentService;

    public DepartmentsController(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    // GET: /Admin/Departments — показать список всех отделений
    public async Task<IActionResult> Index()
    {
        var departments = await _departmentService.GetAllDepartmentsAsync();
        return View(departments);
    }

    // GET: /Admin/Departments/Create — открыть форму создания
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Admin/Departments/Create — сохранить новое отделение
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Department department)
    {
        if (!ModelState.IsValid)
            return View(department);

        await _departmentService.CreateDepartmentAsync(department);
        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Departments/Edit/1 — открыть форму редактирования
    public async Task<IActionResult> Edit(int id)
    {
        var all = await _departmentService.GetAllDepartmentsAsync();
        var department = all.FirstOrDefault(d => d.Id == id);
        if (department == null)
            return NotFound();

        return View(department);
    }

    // POST: /Admin/Departments/Edit/1 — сохранить изменения
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Department department)
    {
        if (!ModelState.IsValid)
            return View(department);

        await _departmentService.UpdateDepartmentAsync(id, department);
        return RedirectToAction(nameof(Index));
    }

    // POST: /Admin/Departments/Delete/1 — удалить отделение
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _departmentService.DeleteDepartmentAsync(id);
        return RedirectToAction(nameof(Index));
    }
}