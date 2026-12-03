using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;

namespace QuickLine.Infrastructure.Repositories;

public class MongoUserRepository : IUserRepository
{
    public Task<bool> CreateUserAsync(User user)
    {
        throw new NotImplementedException();
    }

    public Task<User?> ReadUserByEmailAsync(string userEmail)
    {
        throw new NotImplementedException();
    }

    public Task<List<User>> GetAllUsersAsync()
    {
        throw new NotImplementedException();
    }
}