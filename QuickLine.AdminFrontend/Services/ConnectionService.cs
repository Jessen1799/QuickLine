using System;
using System.IO;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using QuickLine.AdminFrontend.Interfaces;

namespace QuickLine.AdminFrontend.Services;

/**
 * Defines http connection and client
 * Exposes the client to other services
 */
public class ConnectionService : IConnectionService
{
    private HttpClient _client;
   
    public ConnectionService(HttpClient client)
    {
        _client = client;
        
        //Defines the address to access
        _client.BaseAddress = new Uri("http://localhost:5082");
    }
    
    public HttpClient GetClient()
    {
        return _client;
    }
    
}