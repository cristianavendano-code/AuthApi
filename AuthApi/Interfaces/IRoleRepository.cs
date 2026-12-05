using AuthApi.Models;

namespace AuthApi.Interfaces
{
    public interface IRoleRepository
    {
        ICollection<Role> GetAllRoles();
        Role GetRoleByName(string name);
    }
}
