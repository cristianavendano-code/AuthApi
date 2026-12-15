using System.ComponentModel.DataAnnotations;

namespace AuthApi.DTO
{
    public class RegisterRequestDto {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required DateOnly DateOfBirth {  get; set; }
        public required string Email { get; set; }
        public required string Password {  get; set; }
        }

    public class LoginRequestDto {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress (ErrorMessage = "Invalid email format.")]
        public required string Email { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        public required string Password { get; set; }
        }

    public class AuthResponseDto {
        public required string Token { get; set; }
        public required string Email { get; set; }
        public required string FullName { get; set; }
        public required string Role { get; set; }
    };
}
