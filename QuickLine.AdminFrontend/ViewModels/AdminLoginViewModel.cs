using System.Threading.Tasks;
using QuickLine.AdminFrontend.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace QuickLine.AdminFrontend.ViewModels;

/// <summary>
/// Defines the logic related to the admin logic screen
/// </summary>
public partial class AdminLoginViewModel : ViewModelBase
{
    [ObservableProperty] private User _user = new();

    private readonly INavigationService _navigationService;
    private readonly IAuthService _authService;

    public AdminLoginViewModel(INavigationService navigationService, IAuthService authService)
    {
        _navigationService = navigationService;
        _authService = authService;
    }

    //Handles login functionality by passing properties to service layer for validation
    [RelayCommand]
    private async Task Login()
    {
        var success = false;
        
        //Checks whether the properties are empty or null and if both are filled in
        if (!string.IsNullOrEmpty(User.Email) && !string.IsNullOrEmpty(User.Password))
        {
            success = await _authService.LoginAsync(User.Email, User.Password);
        }

        if (success)
        {
            //Passes user to navigationService so data can be displayed in next vi
            _navigationService.NavigateTo<AdminViewModel>(User);
        }
    }
}