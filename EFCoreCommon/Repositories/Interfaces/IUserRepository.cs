using EFCoreCommon.Model;

namespace EFCoreCommon.Repositories.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetByUsernameAsync(string username);
        Task<User> GetByEmailAsync(string email);
        Task<bool> ExistsByUsernameAsync(string username);
        Task<bool> ExistsByEmailAsync(string email);
        Task UpdateLastLoginTimeAsync(int userId, DateTime loginTime);
    }
}