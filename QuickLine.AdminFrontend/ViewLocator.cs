using System;
using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using QuickLine.AdminFrontend.ViewModels;
using QuickLine.AdminFrontend.Views;
using QuickLine.AdminFrontend.ViewModels;
using QuickLine.AdminFrontend.Views;

namespace QuickLine.AdminFrontend;

/// <summary>
/// Given a view model, returns the corresponding view if possible.
/// </summary>
[RequiresUnreferencedCode(
    "Default implementation of ViewLocator involves reflection which may be trimmed away.",
    Url = "https://docs.avaloniaui.net/docs/concepts/view-locator")]
public class ViewLocator : IDataTemplate
{

    private readonly IServiceProvider _serviceProvider;

    public ViewLocator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
    
    
    public Control? Build(object? param)
    {
        //Pattern matching switch - checks which ViewModel is being passed to build
        //Creates the corresponding view
        return param switch
        {
            AdminLoginViewModel => new AdminLoginView(),
            AdminViewModel => new AdminView(),
            _ => new TextBlock { Text = $"No view for {param.GetType().Name}" }
        };
    }

    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}