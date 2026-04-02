using Microsoft.EntityFrameworkCore;
using Onion_pilot.Domain.Entities;
using Onion_pilot.Domain.Interfaces;
using Onion_pilot.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Onion_pilot.Infrastructure.Repositories
{
    public class UserRepository: IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }
    }
}
