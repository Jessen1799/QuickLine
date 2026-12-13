using CommunityToolkit.Mvvm.ComponentModel;

namespace QuickLine.AdminFrontend.ViewModels;

/// <summary>
/// Shell view
/// </summary>
public partial class MainViewModel : ViewModelBase
{
    //Defines the currentPage
    [ObservableProperty] private ViewModelBase _currentPage;
}