using System.Collections.Generic;
using System.Threading.Tasks;
using QuickLine.AdminFrontend.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace QuickLine.AdminFrontend.ViewModels;

/// <summary>
/// Defines the logic related to displaying queue and reservation numbers 
/// </summary>
public partial class AdminViewModel : ViewModelBase
{
    private readonly INavigationService _navigationService;
    private readonly IReservationInfoService _reservationInfoService;
    private readonly IQueueInfoService _queueInfoService;
    
    [ObservableProperty] private User _user;
    [ObservableProperty] private string _currentQueueNumber; 
    [ObservableProperty] private string _totalReservations;

    public AdminViewModel(INavigationService navigationService, IReservationInfoService reservationInfoService, IQueueInfoService queueInfoService)
    {
        _navigationService = navigationService;
        _reservationInfoService = reservationInfoService;
        _queueInfoService = queueInfoService;
        
        //Fetches current valid reservations inside the database on startup 
        AutoFetch();
    }

    //Logout navigation
    [RelayCommand]
    private void Logout()
    {
        //Navigates to AdminLoginView on inline button click
        _navigationService.Signout<AdminLoginViewModel>();
    }

    //Fetches next number in the queue from the backend
    [RelayCommand]
    private async Task NextNumber()
    {
        //String fetch from backend
        string queue = await _queueInfoService.FetchQueue();
        
        CurrentQueueNumber = queue;
    }

    private async Task DisplayReservations()
    {
        //Fetches the list from reservationInfoService
        List<string> reservationList = await _reservationInfoService.FetchReservation();

        //Sets the total number of reservations made today 
        TotalReservations = reservationList.Count.ToString();
        
    }

    //Fetches data from database continuously
    private async Task AutoFetch()
    {
        while (true)
        {
            await DisplayReservations();
            
            //Calls DisplayReservations() every 3 seconds
            await Task.Delay(3000);
        }
    }
}