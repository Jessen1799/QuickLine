using System.Threading.Tasks;
using QuickLine.AdminFrontend.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuickLine.AdminFrontend.Services.ServiceDTO;


namespace QuickLine.AdminFrontend.ViewModels;

public partial class AdminLoginViewModel : ViewModelBase
{
    [ObservableProperty] private User _user = new();

    private readonly INavigationService _navigationService;
    private readonly IAuthService _authService;

    public AdminLoginViewModel(INavigationService navigationService, IAuthService authService)
    {
        _navigationService = navigationService;
        _authService = authService;

        //User.PropertyChanged += (sender, args) => LoginCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        var success = false;
        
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
    
    [RelayCommand]
    private void CreateAdmin()
    {
        
    } 
}