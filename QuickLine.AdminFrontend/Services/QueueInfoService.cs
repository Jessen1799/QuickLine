using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using QuickLine.AdminFrontend.Interfaces;

namespace QuickLine.AdminFrontend.Services;

public class QueueInfoService : IQueueInfoService
{

    private IConnectionService _connectionService;
    
    public QueueInfoService(IConnectionService connectionService)
    {
        _connectionService = connectionService;
    }

    //Fetches queue number
    public async Task<string> FetchServedQueueNumberAsync()
    {
        //Fetches the HTTPClient exposed in ConnectionService
        var client = _connectionService.GetClient();
        int queueNumber = 0;
        
        await client.GetAsync("/changeServedNumber/admin");
        
        //Fetches response from API 
        var response = await client.GetAsync("/currentServedNumber");
        
        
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