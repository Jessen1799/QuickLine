using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using QuickLine.AdminFrontend.Interfaces;

namespace QuickLine.AdminFrontend.Services;

/// <summary>
/// Handles reservation fetches from backend
/// </summary>
public class ReservationInfoService : IReservationInfoService
    
{
    private IConnectionService _connectionService; 
    
    public ReservationInfoService(IConnectionService connectionService)
    {
        _connectionService = connectionService;
    }


    //Manages reservation fetching
    public async Task<List<string>> FetchReservation()
    {
        //List of elements used to define number of reservations to be displayed in AdminViewModel 
        var reservationsList = new List<string>();
        
        //Fetches the HTTPClient exposed in ConnectionService
        var client = _connectionService.GetClient();
        
        //Fetches all reservations as JsonElement via the backend API
        var reservationsFromBackend = await client.GetFromJsonAsync<List<JsonElement>>("/get/reservation");

        //Checks if list of JsonElements from backend is null
        if (reservationsFromBackend == null)
        {
            return reservationsList;
        }

        //Converts JsonElements to string from JsonElement list and adds them to the list to be exposed to AdminViewModel 
        foreach (var reservation in reservationsFromBackend)
        {
            reservationsList.Add(reservation.ToString());
        }

        return reservationsList;
    }
    
}