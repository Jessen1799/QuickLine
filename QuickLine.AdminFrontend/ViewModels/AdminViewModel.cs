using System.Text;
using QuickLine.AdminFrontend;
using QuickLine.AdminFrontend;
using QuickLine.AdminFrontend.ViewModels;
using QuickLine.AdminFrontend.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace QuickLine.AdminFrontend.ViewModels;

public partial class AdminViewModel : ViewModelBase
{
    private readonly INavigationService _navigationService;
    
    [ObservableProperty] private User _user;
    [ObservableProperty] private int _currentQueueNumber; //placeholder datatype - not yet sure how to handle this 
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(QueueStopped))] //needs notifyPropertyChanged to notify that queueStopped should update with queueRunning updates 
    private bool _queueRunning;
    public bool QueueStopped => !QueueRunning;

    public AdminViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
    }

    [RelayCommand]
    private void Logout()
    {
        _navigationService.Signout<AdminLoginViewModel>();
    }

    [RelayCommand]
    private void StartQueue()
    {
        QueueRunning = true;
    }
    
    [RelayCommand]
    private void StopQueue()
    {
        QueueRunning = false;
    }
}