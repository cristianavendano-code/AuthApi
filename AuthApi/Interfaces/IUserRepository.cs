using AuthApi.Models;

namespace AuthApi.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByIdAsync(int id);
        Task<bool> ExistsUserByEmailAsync(string email);
        Task AddUserAsync(User user);
        void UpdateUserAsync(User user);
        void DeleteUserAsync(User user);
    }
}
