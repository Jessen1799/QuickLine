using QuickLine.Domain.Models;

namespace QuickLine.Application.Interfaces;

public interface IUserRepository
{
    public Task CreateUserAsync(User user);
    public Task<User?> ReadUserByEmailAsync(String userEmail);
    public Task<List<User>> GetAllUsersAsync();
}