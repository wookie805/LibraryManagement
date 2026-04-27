using LibraryManagement.Features.Data;

namespace LibraryManagement.Features.Services.Interfaces
{
    public interface IUserService
    {
        Task Register(User user);
        Task<User?> Login(string email, string password);
        Task<List<User>> GetAllUsers();
        Task<User?> GetUserById(int id);
        Task UpdateUser(User user);
        Task DeleteUser(int id);
    }
}
