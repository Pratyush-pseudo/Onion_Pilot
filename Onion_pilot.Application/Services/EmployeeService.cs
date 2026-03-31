using Onion_pilot.Application.DTOs;
using Onion_pilot.Application.Interfaces;
using Onion_pilot.Domain.Entities;
using Onion_pilot.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Onion_pilot.Application.Services
{
    public class EmployeeService: IEmployeeService
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public async Task AddAsync(EmployeeDTO dto)
        {
            var Employee = new Employee()
            {
                Name = dto.Name,
                Email = dto.Email,
                Department = dto.Department,
                Salary = dto.Salary
            };
            await _repo.AddAsync(Employee);
        }

        public async Task DeleteAsync(int id) => await _repo.DeleteAsync(id);

        public async Task<IEnumerable<Employee>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<Employee?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);

        public async Task UpdateAsync(int id, EmployeeDTO dto)
        {
            var emp = await _repo.GetByIdAsync(id);
            if (emp == null) throw new Exception("Employee Not Found");

            emp.Name = dto.Name;
            emp.Email = dto.Email;
            emp.Department = dto.Department;
            emp.Salary = dto.Salary;

            await _repo.UpdateAsync(emp);

        }
    }
}
