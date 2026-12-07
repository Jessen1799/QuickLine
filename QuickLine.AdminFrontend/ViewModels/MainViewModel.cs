using CommunityToolkit.Mvvm.ComponentModel;

namespace QuickLine.AdminFrontend.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] private ViewModelBase _currentPage;
}