using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using QuickLine.AdminFrontend.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace QuickLine.AdminFrontend.ViewModels;

public partial class AdminViewModel : ViewModelBase
{
    private readonly INavigationService _navigationService;
    private readonly IReservationInfoService _reservationInfoService;
    private readonly IQueueInfoService _queueInfoService;
    
    [ObservableProperty] private User _user;
    [ObservableProperty] private string _currentQueueNumber; //placeholder datatype - not yet sure how to handle this 
    [ObservableProperty] private string _totalReservations;
    
    
    //needs notifyPropertyChanged to notify that queueStopped should update with queueRunning updates 
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(QueueStopped))]
    
    private bool _queueRunning;
    
    //sets queueStopped to be the opposite of queueRunning
    public bool QueueStopped => !QueueRunning; 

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

    //Fetches next number in the queue from the backend   <--
    [RelayCommand]
    private async void NextNumber()
    {
        //String fetch from backend
        string queue = await _queueInfoService.FetchServedQueueNumberAsync();
        
        CurrentQueueNumber = queue;
    }

    //Defines when the queue system needs to be started
    [RelayCommand]
    private void StartQueue()
    {
        //Used as an IsVisible bool - should make Stop queue button visible when Start queue is clicked
        QueueRunning = true;
    }
    
    //Defines when the queue system needs to be stopped
    [RelayCommand]
    private void StopQueue()
    {
        //Used as an IsVisible bool - should make Start queue button visible when Stop queue is clicked
        QueueRunning = false;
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