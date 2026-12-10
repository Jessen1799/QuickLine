using System.Threading.Tasks;

namespace QuickLine.AdminFrontend.Interfaces;

public interface IAuthService
{
    public Task<bool> LoginAsync(string email, string password);
    
    
}