using AuthApi.Data;
using AuthApi.DTO;
using AuthApi.Interfaces;
using AuthApi.Models;
using Isopoh.Cryptography.Argon2;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Runtime.ExceptionServices;

namespace AuthApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly AuthDbContext _context;

        public AuthService(IUserRepository userRepository, AuthDbContext context)
        {
            _userRepository = userRepository;
            _context = context;
        }

        public async Task RegisterAsync(RegisterRequestDto request)
        {
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            if (await _userRepository.ExistsUserByEmailAsync(normalizedEmail))
            {
                throw new InvalidOperationException("Email is already registered.");
            }

            var defaultRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "USER") ?? throw new InvalidOperationException("Default role 'USER' not found.");

            var user = new User
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                DateOfBirth = request.DateOfBirth,
                Email = normalizedEmail,
                PasswordHash = HashPassword(request.Password),
                Enabled = false,
                AccountLocked = false,
                RoleId = defaultRole.Id,
            };

            await _userRepository.AddUserAsync(user);
            await _context.SaveChangesAsync();
        }

        public Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            throw new NotImplementedException();
        }

        private static string HashPassword(string password)
        {
            return Argon2.Hash(password);
        }
    }
}
