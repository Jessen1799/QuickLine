using CommunityToolkit.Mvvm.ComponentModel;

namespace QuickLine.AdminFrontend;

/// <summary>
///Handles data transfer from AdminLoginViewModel to AdminViewModel
/// </summary>
public partial class User : ObservableObject
{
    [ObservableProperty] private string _email;

    [ObservableProperty] private string _password;
}