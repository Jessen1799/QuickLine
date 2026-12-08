using CommunityToolkit.Mvvm.ComponentModel;

namespace QuickLine.AdminFrontend.ViewModels;

/**
 * Shell view
 */
public partial class MainViewModel : ViewModelBase
{
    //Defines the currentPage
    [ObservableProperty] private ViewModelBase _currentPage;
}