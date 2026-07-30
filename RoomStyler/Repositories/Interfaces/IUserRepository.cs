using RoomStyler.Models;

namespace RoomStyler.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task CreateUserAsync(User user);
        Task<User?> ValidateCredentialsAsync(string email, string password);
    }
}