using AuthApi.Models;

namespace AuthApi.Interfaces
{
    public interface ITokenRepository
    {
        Token GetTokenByString(string tokenString);
    }
}
