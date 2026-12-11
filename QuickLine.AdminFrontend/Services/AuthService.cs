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

    //Sends cookie to backend with credentials as payload - return value used to decide whether to navigate to the admin view or not
    public async Task<bool> LoginAsync(string email, string password)
    {
        var payload = new LoginDTO(email, password);
        
        //Gets the shared http client
        var client = _connectionService.GetClient();
        
        //Sends credentials to login endpoint as cookie
        using var response = await client.PostAsJsonAsync("/login", payload);
        
        //Calls dispose on the variable after usage
        client.Dispose();
        
        //Used as a navigation check
        if (!response.IsSuccessStatusCode)
        {
            return false;
        }

        return true;
    }
}