using System;
using System.Collections.Generic;
using System.Text;

namespace Onion_pilot.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;

        public string Role { get; set; } = null!;

    }
}
