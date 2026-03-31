using Microsoft.AspNetCore.Mvc;
using Onion_pilot.Application.DTOs;
using Onion_pilot.Application.Interfaces;

namespace Onion_pilot.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _service.GetAllAsync();
            return View(employees);
        }

        public IActionResult Create() 
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmployeeDTO dto)
        {
            if(!ModelState.IsValid) return View(dto);

            await _service.AddAsync(dto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var emp = await _service.GetByIdAsync(id);
            if (emp == null) return NotFound();

            return View(emp);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, EmployeeDTO dto)
        {
            await _service.UpdateAsync(id, dto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
