using QuickLine.AdminFrontend;
using QuickLine.AdminFrontend;
using QuickLine.AdminFrontend.ViewModels;
using QuickLine.AdminFrontend.ViewModels;

namespace QuickLine.AdminFrontend.Interfaces;

public interface INavigationService
{
    void NavigateTo<TViewModel>(User user) where TViewModel : ViewModelBase;
    public void Signout<TViewModel>() where TViewModel : ViewModelBase;
}