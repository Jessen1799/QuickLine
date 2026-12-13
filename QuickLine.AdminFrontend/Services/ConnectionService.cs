using System;
using System.IO;
using System.Net;
using System.Net.Http;
using QuickLine.AdminFrontend.Interfaces;

namespace QuickLine.AdminFrontend.Services;

/// <summary>
/// Defines http connection and client
/// Exposes the client to other services
/// </summary>
public class ConnectionService : IConnectionService
{
    private HttpClient _client;
   
    public ConnectionService(HttpClient client)
    {
        _client = client;
        _client.BaseAddress = new Uri("http://localhost:5082");
    }
    public HttpClient GetClient()
    {
        return _client;
    }
    
}