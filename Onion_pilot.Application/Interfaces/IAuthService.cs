using System;
using System.Collections.Generic;
using System.Text;

namespace Onion_pilot.Application.Interfaces
{
    public interface IAuthService
    {
        Task<string> LoginAsync(string username, string password);
        Task<string> GoogleLoginAsync(string email);
    }
}
