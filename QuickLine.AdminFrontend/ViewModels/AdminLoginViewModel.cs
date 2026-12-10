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
    private async Task Login()
    {
        var success = false;
        
        if (!string.IsNullOrEmpty(_user.Email) && !string.IsNullOrEmpty(_user.Password))
        {
            success = await _authService.LoginAsync(_user.Email, _user.Password);
        }

        if (success)
        {
            //Passes user to navigationService so data can be displayed in next vi
            _navigationService.NavigateTo<AdminViewModel>(_user);
        }
    }
    
    [RelayCommand]
    private void CreateAdmin()
    {
        
    } 
}