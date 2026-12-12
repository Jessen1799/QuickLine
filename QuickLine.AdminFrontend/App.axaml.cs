using System;
using System.Net;
using System.Net.Http;
using QuickLine.AdminFrontend.Interfaces;
using QuickLine.AdminFrontend.Services;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using QuickLine.AdminFrontend.ViewModels;
using QuickLine.AdminFrontend.Views;
using Microsoft.Extensions.DependencyInjection;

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
        var services = new ServiceCollection();
        
        //Container containing all cookies used
        var cookieContainer = new CookieContainer();
        
        //Configures the Http Client and the container's usage of cookies
        services.AddSingleton<HttpClient>(sp =>
        {
            var handler = new HttpClientHandler()
            {
                CookieContainer = cookieContainer,
                UseCookies = true,
            };
            return new HttpClient(handler);
        });

        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IConnectionService, ConnectionService>();
        services.AddSingleton<IReservationInfoService, ReservationInfoService>();
        services.AddSingleton<IQueueInfoService, QueueInfoService>();
        services.AddSingleton<IAuthService, AuthService>();
        services.AddSingleton<AdminViewModel>();
        services.AddSingleton<MainViewModel>();
        
        services.AddTransient<AdminLoginViewModel>();

        return services.BuildServiceProvider();
    }
}