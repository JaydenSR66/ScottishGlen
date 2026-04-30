using System;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using ScottishGlen.Models;
using ScottishGlen.Services;
using ScottishGlen.Views;

namespace ScottishGlen.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly CurrentEmployeeService _currentEmployeeService;
    private readonly IServiceProvider _serviceProvider;
    private ViewModelBase _currentView;

    /// <summary>
    ///     Initialises a new instance of the MainWindowViewModel class.
    /// </summary>
    /// <param name="serviceProvider">Dependency injection service provider used to navigate to new view models.</param>
    /// <param name="currentEmployeeService">Server that provides info on the current logged in employee.</param>
    public MainWindowViewModel(IServiceProvider serviceProvider, CurrentEmployeeService currentEmployeeService)
    {
        _serviceProvider = serviceProvider;
        _currentEmployeeService = currentEmployeeService;

        // Open the dashboard view.
        CurrentView = _serviceProvider.GetRequiredService<DashboardViewModel>();
    }

    public ViewModelBase CurrentView
    {
        get => _currentView;
        set
        {
            _currentView = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets the current logged in employee's display name.
    /// </summary>
    public string CurrentEmployeeName
    {
        get
        {
            var employee = _currentEmployeeService.CurrentEmployee;
            if (employee != null) return $"{employee.FirstName} {employee.LastName}";
            return "Guest";
        }
    }

    /// <summary>
    ///     Get the current employee's department.
    /// </summary>
    public string CurrentEmployeeDepartment
    {
        get
        {
            var employee = _currentEmployeeService.CurrentEmployee;
            if (employee != null)
                return employee.Department switch
                {
                    Department.Finance => "Finance Department",
                    Department.InformationTechnology => "IT Department",
                    Department.HumanResources => "Human Resources",
                    Department.Operations => "Operations",
                    Department.Sales => "Sales Department",
                    _ => "Employee"
                };
            return "Unknown";
        }
    }

    /// <summary>
    ///     Changes the current view to the dashboard view.
    /// </summary>
    public void NavigateToDashboard()
    {
        CurrentView = _serviceProvider.GetRequiredService<DashboardViewModel>();
    }

    /// <summary>
    ///     Changes the current view to the add hardware view.
    /// </summary>
    public void NavigateToAddHardware()
    {
        CurrentView = _serviceProvider.GetRequiredService<AddHardwareViewModel>();
    }

    /// <summary>
    ///     Changes the current view to the add software view.
    /// </summary>
    public void NavigateToAddSoftware()
    {
        CurrentView = _serviceProvider.GetRequiredService<AddSoftwareViewModel>();
    }

    /// <summary>
    ///     Changes the current view to the assets display view.
    /// </summary>
    public void NavigateToAssets()
    {
        CurrentView = _serviceProvider.GetRequiredService<AssetsViewModel>();
    }

    /// <summary>
    ///     Changes the current view to the employees display view.
    /// </summary>
    public void NavigateToEmployees()
    {
        CurrentView = _serviceProvider.GetRequiredService<EmployeesViewModel>();
    }

    public void NavigateToAddEmployee()
    {
        CurrentView = _serviceProvider.GetRequiredService<AddEmployeeViewModel>();
    }

    public void NavigateToEditEmployee(EmployeeModel employeeModel)
    {
        var editEmployeeViewModel = _serviceProvider.GetRequiredService<EditEmployeeViewModel>();

        // Preload the employee data to populate input fields.
        editEmployeeViewModel.LoadEmploye(employeeModel);
        CurrentView = editEmployeeViewModel;
    }

    /// <summary>
    ///     Changes the current view to the edit asset view.
    /// </summary>
    public void NavigateToEditAsset(AssetDisplayModel asset)
    {
        var editAssetViewModel = _serviceProvider.GetRequiredService<EditAssetViewModel>();

        // Preload the asset data to populate input fields.
        editAssetViewModel.LoadAsset(asset);
        CurrentView = editAssetViewModel;
    }

    /// <summary>
    ///     Changes the current view to the vulnerabililty display.
    /// </summary>
    /// <param name="asset"></param>
    public void NavigateToVulnerability(AssetDisplayModel asset)
    {
        var vulnerabilityViewModel = _serviceProvider.GetRequiredService<VulnerabilityCheckViewModel>();

        // Preload the asset data to populate input fields.
        vulnerabilityViewModel.LoadAsset(asset);
        CurrentView = vulnerabilityViewModel;
    }

    /// <summary>
    ///     Logouts the employee from the system.
    /// </summary>
    [RelayCommand]
    public void Logout()
    {
        _currentEmployeeService.Logout();

        CurrentView = _serviceProvider.GetRequiredService<DashboardViewModel>();

        var mainWindow = Program.Desktop?.MainWindow;

        var loginViewModel = _serviceProvider.GetRequiredService<LoginViewModel>();
        Program.Desktop!.MainWindow = new LoginWindow { DataContext = loginViewModel };
        Program.Desktop.MainWindow.Show();

        mainWindow?.Close();
    }
}