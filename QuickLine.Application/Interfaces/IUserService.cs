namespace QuickLine.Application.Interfaces;

public interface IUserService
{
    Task<bool> RegisterUserAsync(string email, string password);
    Task<bool> ValidateUserAsync(string email, string password);
    
}