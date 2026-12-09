namespace AuthApi.DTO
{
    public record RegisterRequestDto(
        string FirstName,
        string LastName,
        DateOnly DateOfBirth,
        string Email,
        string Password
        );

    public record LoginRequestDto(
        string Email,
        string Password
        );

    public record AuthResponseDto(
        string Token,
        string Email,
        string FullName
        );
}
