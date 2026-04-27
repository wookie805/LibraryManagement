using LibraryManagement.Features.Data;
using LibraryManagement.Features.Data.Models;
using LibraryManagement.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Features.Repositories.Implementations
{
    public class UserRepository : IUserRepository

    {
        private readonly AppDbContext _context; 

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddUserAsync(User user)
        {
           _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(int id) 
            {
            var user = await _context.Users.FindAsync(id);
        }

        public Task<List<Data.Models.User>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<Data.Models.User>> GetAllUserAsync()
        {
            throw new NotImplementedException();
        }

        public object? GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task GetByUsernameAsync(string username, string Users)
        {
            throw new NotImplementedException();
        }

        public Task<Data.Models.User?> GetByUsernameAsync(string Users)
        {
            throw new NotImplementedException();
        }

        public Task<Data.Models.User?> GetUserByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Data.Models.User?> GetUserByUsernameAsync(string username)
        {
            throw new NotImplementedException();
        }

        public Task UpdateUserAsync(Data.Models.User user)
        {
            throw new NotImplementedException();
        }

        public Task UpdateUserAsync(Intercom.Data.User user)
        {
            throw new NotImplementedException();
        }
    }
}
