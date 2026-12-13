using System;
using QuickLine.AdminFrontend.Interfaces;
using QuickLine.AdminFrontend.ViewModels;
using Microsoft.Extensions.DependencyInjection;


namespace QuickLine.AdminFrontend.Services;

/// <summary>
/// Navigation service for the admin frontend
/// </summary>
public class NavigationService : INavigationService
{

    private readonly MainViewModel _mainViewModel;

    private readonly IServiceProvider _serviceProvider;

    //Injects IServiceProvider and the mainViewModel to the class constructor to follow DI
    public NavigationService(MainViewModel mainViewModel, IServiceProvider serviceProvider)
    {
        _mainViewModel = mainViewModel;
        _serviceProvider = serviceProvider;
    }

    //Handles navigation between views - made generic so decisions on navigation are made ad-hoc
    public void NavigateTo<TViewModel>(User user) where TViewModel : ViewModelBase
    {
        //Returns the registered viewModel
        var viewModel = _serviceProvider.GetService<TViewModel>();

        //Type pattern matching to find the desired viewModel
        if (viewModel is AdminViewModel adminViewModel) 
        {
            //Passes user to adminViewModel so user email can be carried over as an observableProperty for display
            adminViewModel.User = user; 
        }
        
        //Sets the active page in MainViewModel which acts as the shell for all views
        _mainViewModel.CurrentPage = viewModel; 
    }

    
    //Handles return to login page - made generic so decisions on navigation are made ad-hoc
    public void Signout<TViewModel>() where TViewModel : ViewModelBase
    {
        //Returns the registered viewModel
        var viewModel = _serviceProvider.GetService<TViewModel>(); 
        
        //Sets the active page in MainViewModel which acts as the shell for all views
        _mainViewModel.CurrentPage = viewModel;
    }
}