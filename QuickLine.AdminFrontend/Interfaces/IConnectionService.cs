using System.Net.Http;

namespace QuickLine.AdminFrontend.Interfaces;

public interface IConnectionService
{
    public HttpClient GetClient();
}