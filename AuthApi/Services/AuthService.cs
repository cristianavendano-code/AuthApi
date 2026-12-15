using AuthApi.Data;
using AuthApi.DTO;
using AuthApi.Interfaces;
using AuthApi.Models;
using Isopoh.Cryptography.Argon2;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AuthApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly AuthDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public AuthService(IUserRepository userRepository, AuthDbContext context, IEmailService emailService, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _context = context;
            _configuration = configuration;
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

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == normalizedEmail);

            if (user == null || !Argon2.Verify(user.PasswordHash, request.Password))
            {
                throw new InvalidOperationException("Incorrect credentials.");
            }

            if (!user.Enabled)
            {
                throw new InvalidOperationException("Account is not activated. Please check your email.");
            }

            if (user.AccountLocked)
            {
                throw new InvalidOperationException("Account is locked.");
            }

            var jwt = GenerateJwtToken(user);
            var fullName = $"{user.FirstName} {user.LastName}".Trim();

            return new AuthResponseDto
            {
                Token = jwt,
                Email = user.Email,
                FullName = fullName,
                Role = user.Role?.Name ?? "USER"
            };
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

        private string GenerateJwtToken(User user)
        {
            var jwtSection = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSection["SecretKey"]
                ?? throw new InvalidOperationException("JWT SecretKey is not configured.");
            var issuer = jwtSection["Issuer"];
            var audience = jwtSection["Audience"];
            var expirationMinutes = int.TryParse(jwtSection["ExpirationMinutes"], out var mins) ? mins : 60;

            var roleName = user.Role?.Name ?? "USER";
            var fullName = $"{user.FirstName} {user.LastName}".Trim();

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new("fullName", fullName),
                new(ClaimTypes.Role, roleName),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
                signingCredentials: credentials
                );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }
    }
}
