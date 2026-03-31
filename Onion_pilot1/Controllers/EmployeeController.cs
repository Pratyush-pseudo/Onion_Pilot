using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Onion_pilot.Application.DTOs;
using Onion_pilot.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Onion_pilot1.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;
        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        [Authorize(Roles ="User, Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var emp = await _service.GetByIdAsync(id);
            return emp==null ? NotFound() : Ok(emp);
        }

        [Authorize(Roles ="Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(EmployeeDTO dto)
        {
            await _service.AddAsync(dto);
            return Ok("Employee created");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, EmployeeDTO dto) 
        {
            await _service.UpdateAsync(id, dto);
            return Ok("Employee updated");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok("Employee Deleted");
        }
    }
}
