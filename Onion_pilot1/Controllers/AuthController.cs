using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Onion_pilot.Application.DTOs;
using Onion_pilot.Application.Interfaces;
using Onion_pilot.Domain.Entities;
using Onion_pilot.Infrastructure.Data;
using System.Security.Claims;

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

        [HttpGet("google-login")]
        public IActionResult GoogleLogin()
        {
            var redirectUrl = Url.Action("GoogleResponse", "Auth");
            var properties = new AuthenticationProperties
            {
                RedirectUri = redirectUrl
            };

            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet("google-response")]
        public async Task<IActionResult> GoogleResponse()
        {
            var result = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);

            if (!result.Succeeded) return BadRequest("Google Authentication Failed");

            var email = result.Principal.FindFirst(ClaimTypes.Email)?.Value;

            var user = _context.Users.FirstOrDefault(u => u.Username == email);

            if(user == null)
            {
                user = new User
                {
                    Username = email!,
                    Password = "",
                    Role = "User"
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }

            var token = _tokenService.CreateToken(user);

            return Ok(new { token });
        }
    }
}