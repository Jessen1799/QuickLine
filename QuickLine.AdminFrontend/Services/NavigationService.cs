using System;
using QuickLine.AdminFrontend;
using QuickLine.AdminFrontend;
using QuickLine.AdminFrontend.Interfaces;
using QuickLine.AdminFrontend.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using QuickLine.AdminFrontend.ViewModels;

namespace QuickLine.AdminFrontend.Services;

public class NavigationService : INavigationService
{

    private readonly MainViewModel _mainViewModel;

    private readonly IServiceProvider _serviceProvider;

    public NavigationService(MainViewModel mainViewModel, IServiceProvider serviceProvider)
    {
        _mainViewModel = mainViewModel;
        _serviceProvider = serviceProvider;
    }

    public void NavigateTo<TViewModel>(User user) where TViewModel : ViewModelBase
    {
        var viewModel = _serviceProvider.GetService<TViewModel>();

        if (viewModel is AdminViewModel adminViewModel)
        {
            adminViewModel.User = user;
        }
        
        _mainViewModel.CurrentPage = viewModel;
    }

    public void Signout<TViewModel>() where TViewModel : ViewModelBase
    {
        var viewModel = _serviceProvider.GetService<TViewModel>();
        _mainViewModel.CurrentPage = viewModel;
    }
}