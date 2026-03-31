using Onion_pilot.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Onion_pilot.Domain.Interfaces
{
    public interface IRepository<T>
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T employee);
        Task UpdateAsync(T employee);
        Task DeleteAsync(int id);
    }
}
