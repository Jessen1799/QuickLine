using QuickLine.AdminFrontend;
using QuickLine.AdminFrontend;
using QuickLine.AdminFrontend.Interfaces;
using QuickLine.AdminFrontend.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuickLine.AdminFrontend.ViewModels;

namespace QuickLine.AdminFrontend.ViewModels;

public partial class AdminLoginViewModel : ViewModelBase
{
    [ObservableProperty] private User _user = new();

    private readonly INavigationService _navigationService;

    public AdminLoginViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;

        //User.PropertyChanged += (sender, args) => LoginCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    private void Login()
    {
        _navigationService.NavigateTo<AdminViewModel>(_user); //injects user to navigationService so data can be passed to next view
    }
    
    [RelayCommand]
    private void CreateAdmin()
    {
        
    } 
}