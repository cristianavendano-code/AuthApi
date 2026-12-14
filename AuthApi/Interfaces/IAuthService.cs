using AuthApi.DTO;

namespace AuthApi.Interfaces
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterRequestDto request);
        Task ActivateAccountAsync(ActivateAccountRequestDto request);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
    }
}
