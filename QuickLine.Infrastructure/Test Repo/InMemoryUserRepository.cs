using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;

namespace QuickLine.Infrastructure.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    private readonly List<User> _users = new();
    public Task<bool> CreateUserAsync(User user)
    {
        _users.Add(user);
        
        return Task.FromResult(true);
    }

    public Task<User?> ReadUserByEmailAsync(string userEmail)
    {
        var user = _users.FirstOrDefault(user => user.Email == userEmail);
        
        return Task.FromResult(user);
    }

    public Task<List<User>> GetAllUsersAsync()
    {
        return Task.FromResult(_users);
    }
}