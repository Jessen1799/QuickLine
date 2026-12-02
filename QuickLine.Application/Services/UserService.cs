using QuickLine.Application.Interfaces;
using QuickLine.Domain.Models;

namespace QuickLine.Application.Services;

public class UserService : IUserService
{
    public Task<bool> RegisterUserAsync(string email, string password)
    {
        throw new NotImplementedException();
    }

    public Task<(User User, bool Success)> ValidateUserAsync(string email, string password)
    {
        throw new NotImplementedException();
    }
}