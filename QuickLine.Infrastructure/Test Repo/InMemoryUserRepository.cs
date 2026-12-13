using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;

namespace QuickLine.Infrastructure.Test_Repo;

/// <summary>
/// A mock repository class using a list as temporary storage
/// </summary>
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
        if (string.IsNullOrEmpty(userEmail))
        {
            return Task.FromResult<User?>(null);
        }

        // normalize mail
        var normMail = userEmail.ToLowerInvariant();
        
        var user = _users.FirstOrDefault(user => user.Email == normMail);
        
        return Task.FromResult(user);
    }

    public Task<List<User>> GetAllUsersAsync()
    {
        //Create a Copy of the list
        return Task.FromResult(_users.ToList());
    }
}