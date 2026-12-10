using AuthApi.DTO;

namespace AuthApi.Interfaces
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterRequestDto request);
        Task ActivateAccountAsync(string token);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
    }
}
