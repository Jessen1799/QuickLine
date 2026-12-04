using QuickLine.Domain.Models;

namespace QuickLine.Application.Interfaces;

public interface IUserService
{
    Task<bool> RegisterUserAsync(string email, string password);
    Task<bool> RegisterAdminAsync(string email, string password);
    Task<(User? User, bool Success)> ValidateUserAsync(string email, string password);
    Task<List<User>> GetAllUsersAsync();
    
}