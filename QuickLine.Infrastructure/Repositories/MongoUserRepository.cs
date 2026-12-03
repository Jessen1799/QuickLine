using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;

namespace QuickLine.Infrastructure.Repositories;

public class MongoUserRepository : IUserRepository
{
    public Task<bool> CreateUserAsync(User user)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ReadUserAsync(User user)
    {
        throw new NotImplementedException();
    }
}