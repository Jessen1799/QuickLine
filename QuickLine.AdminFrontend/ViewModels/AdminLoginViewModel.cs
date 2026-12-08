using QuickLine.AdminFrontend.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;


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
        //Passes user to navigationService so data can be displayed in next view
        _navigationService.NavigateTo<AdminViewModel>(_user); 
    }
    
    [RelayCommand]
    private void CreateAdmin()
    {
        
    } 
}