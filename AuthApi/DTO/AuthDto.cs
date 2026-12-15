using System.ComponentModel.DataAnnotations;

namespace AuthApi.DTO
{
    public class RegisterRequestDto {
        [Required(ErrorMessage = "First name is required.")]
        public required string FirstName { get; set; }
        [Required(ErrorMessage = "Last name is required.")]
        public required string LastName { get; set; }
        [Required(ErrorMessage = "Date of birth is required.")]
        public required DateOnly DateOfBirth {  get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public required string Email { get; set; }
        [Required(ErrorMessage = "Password is required.")]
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

    public class ActivateAccountRequestDto {
        [Required(ErrorMessage = "Activation token is required.")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Activation token must be 6 digits.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Activation token must contain only digits.")]
        public required string Token { get; set; }
    }
}
