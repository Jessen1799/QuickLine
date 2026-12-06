using QuickLine.Domain.Constants;
using QuickLine.Domain.Models;

namespace QuickLine.Application.Interfaces;

public interface IUserService
{
    Task<bool> RegisterUserAsync(string email, string password, string role);
    Task<(User? User, bool Success)> ValidateUserAsync(string email, string password);
    Task<List<User>> GetAllUsersAsync();
    
}