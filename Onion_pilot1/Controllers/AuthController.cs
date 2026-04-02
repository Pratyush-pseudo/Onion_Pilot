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

        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {

            var token = await _authService.LoginAsync(dto.Username, dto.Password);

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

            var token = await _authService.GoogleLoginAsync(email!);

            return Ok(new { token });
        }
    }
}