using AuthApi.Data;
using AuthApi.DTO;
using AuthApi.Interfaces;
using AuthApi.Models;
using Isopoh.Cryptography.Argon2;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace AuthApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly AuthDbContext _context;
        private readonly IEmailService _emailService;

        public AuthService(IUserRepository userRepository, AuthDbContext context, IEmailService emailService)
        {
            _userRepository = userRepository;
            _context = context;
            _emailService = emailService;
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

            await SendValidationEmailAsync(user);
        }

        public async Task ActivateAccountAsync(ActivateAccountRequestDto request)
        {
            var normalizedToken = request.Token.Trim();

            var savedToken = await _context.Tokens.Include(t => t.User).FirstOrDefaultAsync(t => t.TokenString == normalizedToken);

            if (savedToken is null)
            {
                throw new InvalidOperationException("Invalid activation token.");
            }

            if (savedToken.ValidatedAt is not null)
            {
                throw new InvalidOperationException("Token has already been used.");
            }

            if (savedToken.ExpiresAt.HasValue && savedToken.ExpiresAt.Value < DateTime.UtcNow)
            {
                await SendValidationEmailAsync(savedToken.User);
                throw new InvalidOperationException("Activation token has expired. A new code has been sent to your email.");
            }

            savedToken.User.Enabled = true;
            savedToken.ValidatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        public Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            throw new NotImplementedException();
        }

        private async Task SendValidationEmailAsync(User user)
        {
            var activationCode = await GenerateAndSaveActivationTokenAsync(user);
            var fullName = $"{user.FirstName} {user.LastName}".Trim();

            await _emailService.SendActivationEmailAsync(user.Email, fullName, activationCode);
        }

        private async Task<string> GenerateAndSaveActivationTokenAsync(User user)
        {
            var generatedToken = GenerateActivationCode(6);

            var Token = new Token
            {
                TokenString = generatedToken,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                ValidatedAt = null,
                UserId = user.Id,
                User = user
            };

            await _context.Tokens.AddAsync(Token);
            await _context.SaveChangesAsync();

            return generatedToken;
        }

        private static string GenerateActivationCode(int length)
        {
            const string characters = "0123456789";
            var codeBuilder = new StringBuilder(length);

            for (int i = 0; i < length; i++)
            {
                int randomIndex = RandomNumberGenerator.GetInt32(characters.Length);
                codeBuilder.Append(characters[randomIndex]);
            }

            return codeBuilder.ToString();
        }

        private static string HashPassword(string password)
        {
            return Argon2.Hash(password);
        }
    }
}
