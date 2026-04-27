
using LibraryManagement.Features.Data.Models;
using LibraryManagement.Features.Repositories.Interfaces;
using LibraryManagement.Features.Services.Interfaces;
using LibraryManagement.Features.Services.Implementations;
using System.Text;
using System.Security.Cryptography;
namespace LibraryManagement.Features.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {

        }
        public Task DeleteUser(int id) => _repo.DeleteUserAsync(id);


        public async Task<User?> Login(string username, string password)
        {
            var user = await _repo.GetUserByUsernameAsync(username);

            if (user == null) { return null; }

            if (user.PasswordHash != Hash(password)) { return null; }
            return user;
        }

        public async Task Register(User user)
        {
            var existingUsert = await _repo.GetUserByUsernameAsync(user.Username);
            if (existingUsert != null)
            {
                throw new Exception("Username already exists.");
            }
           user.PasswordHash = Hash(user.PasswordHash);
            await _repo.AddAsync(user);
        }

        public Task UpdateUser(User user) => _repo.UpdateUserAsync(user);
        private string Hash(string password)
        {
            using var sha256 = SHA256.Create();
            return Convert.ToHexString(
                sha256.ComputeHash(Encoding.UTF8.GetBytes(password)));
        }
    }
}
       