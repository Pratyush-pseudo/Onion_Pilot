using Onion_pilot.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Onion_pilot.Application.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}
