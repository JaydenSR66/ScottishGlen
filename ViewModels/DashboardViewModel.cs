using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using ScottishGlen.Services;

namespace ScottishGlen.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    private readonly CurrentEmployeeService _currentEmployeeService;

    public DashboardViewModel(CurrentEmployeeService currentEmployeeService)
    {
        _currentEmployeeService = currentEmployeeService;
    }

    /// <summary>
    ///     Gets the current logged in employee's display name.
    /// </summary>
    public string WelcomeMessage
    {
        get
        {
            var employee = _currentEmployeeService.CurrentEmployee;
            if (employee != null) return $"Welcome, {employee.FirstName} {employee.LastName}!";
            return "Guest";
        }
    }

    /// <summary>
    ///     Changes the current view to the asset display view.
    /// </summary>
    [RelayCommand]
    public void NavigateToAsset()
    {
        var mainWindow = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();
        mainWindow?.NavigateToAssets();
    }

    /// <summary>
    ///     Change sthe current view to the employee display view.
    /// </summary>
    [RelayCommand]
    public void NavigateToEmployee()
    {
        var mainWindow = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();
        mainWindow?.NavigateToEmployees();
    }
}