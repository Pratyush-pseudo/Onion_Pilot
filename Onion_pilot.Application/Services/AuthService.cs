using Onion_pilot.Application.Interfaces;
using Onion_pilot.Domain.Entities;
using Onion_pilot.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Onion_pilot.Application.Services
{
    public class AuthService: IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;

        public AuthService(IUserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }


        public async Task<string> LoginAsync(string username, string password)
        {
            var user = await _userRepository.GetByUsernameAsync(username);
            if (user == null || user.Password != password)
            {
                throw new Exception("Invalid Credentials");
            }

            return _tokenService.CreateToken(user);
        }

        public async Task<string> GoogleLoginAsync(string email)
        {
            var user = await _userRepository.GetByUsernameAsync(email);
            if(user == null)
            {
                user = new User
                {
                    Username = email,
                    Password = "",
                    Role = "User"
                };
                await _userRepository.AddAsync(user);
            }

            return _tokenService.CreateToken(user);
        }
    }
}
