using CommunityToolkit.Mvvm.ComponentModel;

namespace QuickLine.AdminFrontend;

public partial class User : ObservableObject
{
    [ObservableProperty] private string _email;

    [ObservableProperty] private string _password;
}