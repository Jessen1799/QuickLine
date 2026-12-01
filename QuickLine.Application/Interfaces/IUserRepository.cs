using QuickLine.Domain.Models;

namespace QuickLine.Application.Interfaces;

public interface IUserRepository
{
    public Task<bool> CreateUserAsync(User user);
    public Task<bool> ReadUserAsync(User user);
}