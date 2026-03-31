using Onion_pilot.Application.DTOs;
using Onion_pilot.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Onion_pilot.Application.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
        Task AddAsync(EmployeeDTO dto);
        Task UpdateAsync(int id, EmployeeDTO dto);
        Task DeleteAsync(int id);
    }
}
