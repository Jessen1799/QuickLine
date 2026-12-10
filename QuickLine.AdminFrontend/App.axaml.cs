using System;
using System.Net.Http;
using QuickLine.AdminFrontend.Interfaces;
using QuickLine.AdminFrontend.Services;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using QuickLine.AdminFrontend.ViewModels;
using QuickLine.AdminFrontend.Views;
using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;
using QuickLine.AdminFrontend.Interfaces;
using QuickLine.AdminFrontend.Services;
using QuickLine.AdminFrontend.ViewModels;
using QuickLine.AdminFrontend.Views;

namespace QuickLine.AdminFrontend;

public partial class App : Application
{
    public IServiceProvider ServiceProvider { get; set; }
    
    public override void Initialize()
    {
        ServiceProvider = ConfigureServices();
        
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            
            var mainViewModel = ServiceProvider.GetRequiredService<MainViewModel>();

            //Setting the start page to LoginView
            mainViewModel.CurrentPage = ServiceProvider.GetRequiredService<AdminLoginViewModel>();
            
            //Creating MainWindow and sets mainViewModel as its datacontext
            desktop.MainWindow = new MainView
            {
                DataContext = mainViewModel
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static IServiceProvider ConfigureServices()
    {
        var servies = new ServiceCollection();

        servies.AddSingleton<INavigationService, NavigationService>();
        servies.AddSingleton<IConnectionService, ConnectionService>();
        servies.AddSingleton<HttpClient>();
        servies.AddSingleton<IReservationInfoService, ReservationInfoService>();
        servies.AddSingleton<IQueueInfoService, QueueInfoService>();
        servies.AddSingleton<AdminViewModel>();
        servies.AddSingleton<MainViewModel>();
        
        servies.AddTransient<AdminLoginViewModel>();

        return servies.BuildServiceProvider();
    }
}