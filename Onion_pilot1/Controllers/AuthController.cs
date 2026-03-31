using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Onion_pilot.Application.DTOs;
using Onion_pilot.Application.Interfaces;
using Onion_pilot.Infrastructure.Data;

namespace Onion_pilot1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ITokenService _tokenService;

        public AuthController(AppDbContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _context.Users.FirstOrDefault(u =>
                u.Username == dto.Username && u.Password == dto.Password
            );

            if (user == null) { 
                return Unauthorized("Invalid Credentials");            
            }

            var token = _tokenService.CreateToken(user);

            return Ok(new { token });
        }
    }
}