using System.Net.Http.Json;
using System.Threading.Tasks;
using QuickLine.AdminFrontend.Interfaces;

namespace QuickLine.AdminFrontend.Services;

/// <summary>
/// Handles queue fetching from backend
/// </summary>
public class QueueInfoService : IQueueInfoService
{

    private IConnectionService _connectionService;
    
    public QueueInfoService(IConnectionService connectionService)
    {
        _connectionService = connectionService;
    }

    //Fetches queue number
    public async Task<string> FetchQueue()
    {
        //Fetches the HTTPClient exposed in ConnectionService
        var client = _connectionService.GetClient();
        int queueNumber = 0;
        
        //Fetches response from API 
        var response = await client.GetAsync("/admin/currentnumber");

        //Status code used to display queue number in AdminViewModel or return empty queue upon error
        if (response.IsSuccessStatusCode)
        {
            //Fetches queue number via the backend API
            queueNumber = await response.Content.ReadFromJsonAsync<int>();
        }
        else
        {
            return "Queue is empty";
        }

        return queueNumber.ToString();
    }
}