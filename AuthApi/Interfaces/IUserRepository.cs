using AuthApi.Models;

namespace AuthApi.Interfaces
{
    public interface IUserRepository
    {
        User GetUserByEmail(string email);
    }
}
