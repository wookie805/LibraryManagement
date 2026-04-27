using LibraryManagement.Features.Data.Models;

namespace LibraryManagement.Features.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task<User?> GetUserByUsernameAsync(string username);
        Task AddAsync(User user);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(int id);
        Task GetByUsernameAsync(string username, string Users);
        object? GetByIdAsync(int id);
        Task<User?> GetByUsernameAsync(string Users);
        Task<List<User>> GetAllUserAsync();
        Task UpdateUserAsync(Intercom.Data.User user);
        Task GetByUsernameAsync(object users);
    }
}
