using Onion_pilot.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Onion_pilot.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task AddAsync(User user);
    }
}
