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
        public required string Email { get; set; }
        public required string Password { get; set; }
        }

    public class AuthResponseDto {
        public required string Token { get; set; }
        public required string Email { get; set; }
        public required string FullName { get; set; }
        };
}
