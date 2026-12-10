using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using QuickLine.AdminFrontend.Interfaces;
using QuickLine.AdminFrontend.Services.ServiceDTO;

namespace QuickLine.AdminFrontend.Services;

public class AuthService : IAuthService
{
    private IConnectionService _connectionService;
    
    public AuthService(IConnectionService connectionService)
    {
        _connectionService = connectionService;
    }

    public async Task<bool> LoginAsync(string email, string password)
    {
        var payload = new LoginDTO(email, password);
        
        //Calls dispose on the variable after usage
        var client = _connectionService.GetClient();
        using var response = await client.PostAsJsonAsync("/login", payload);

        Console.WriteLine(response.StatusCode);
        if (!response.IsSuccessStatusCode)
        {
            return false;
        }

        return true;
    }
}