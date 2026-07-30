using MongoDB.Driver;
using RoomStyler.Data;
using RoomStyler.Models;
using RoomStyler.Repositories.Interfaces;

namespace RoomStyler.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly IMongoCollection<User> _users;

        public UserRepository(MongoDbContext context)
        {
            _users = context.Users;
        }

        public async Task<User?> GetByIdAsync(string id)
        {
            return await _users
                .Find(u => u.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _users
                .Find(u => u.Email.ToLower() == email.ToLower())
                .FirstOrDefaultAsync();
        }

        public async Task CreateUserAsync(User user)
        {
            await _users.InsertOneAsync(user);
        }

        public async Task<User?> ValidateCredentialsAsync(string email, string password)
        {
            // Note: In production, password hashing (e.g., BCrypt or ASP.NET Core PasswordHasher) should be used.
            return await _users
                .Find(u => u.Email.ToLower() == email.ToLower() && u.Password == password)
                .FirstOrDefaultAsync();
        }
    }
}