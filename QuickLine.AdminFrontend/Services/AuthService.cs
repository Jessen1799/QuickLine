using System;
using System.Net.Http.Json;
using System.Threading.Tasks;
using QuickLine.AdminFrontend.Interfaces;
using QuickLine.AdminFrontend.Services.ServiceDTO;

namespace QuickLine.AdminFrontend.Services;

/// <summary>
/// Handles authorization and authentication calls to backend via cookies
/// </summary>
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
        
        //Sends credentials to login endpoint as Json
        using var response = await client.PostAsJsonAsync("/login", payload);
        
        
        //Used as a navigation check
        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine("Login failed, sending false");
            return false;
        }
        
        //verify that it is an admin that is login in
        using var adminResponse = await client.GetAsync("/verify/admin");
        
        //Used as a navigation check
        if (!adminResponse.IsSuccessStatusCode)
        {
            await client.PostAsync("/logout", null);
            
            return false;
        }

        return true;
    }
}