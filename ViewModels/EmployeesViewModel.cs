using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using ScottishGlen.Models;
using ScottishGlen.Services;

namespace ScottishGlen.ViewModels;

public partial class EmployeesViewModel : ViewModelBase
{
    private readonly CurrentEmployeeService _currentEmployeeService;
    private readonly EmployeeService _employeeService;
    private readonly IServiceProvider _serviceProvider;

    private int _currentEmployeeId;
    private ObservableCollection<EmployeeModel> _employees;
    private ObservableCollection<EmployeeModel> _filteredEmployees;
    private bool _isItDepartment;
    private string _message;
    private string _searchText;
    private EmployeeModel _selectedEmployeeModel;
    private int _totalEmployeeCount;

    public EmployeesViewModel(EmployeeService employeeService, CurrentEmployeeService currentEmployeeService,
        IServiceProvider serviceProvider)
    {
        _employeeService = employeeService;
        _currentEmployeeService = currentEmployeeService;
        _serviceProvider = serviceProvider;

        // Automatically set the employee ID of the currently logged in employee.
        CurrentEmployeeId = _currentEmployeeService.CurrentEmployee?.EmployeeId ?? 0;

        // Check if the current logged in employee is in the IT department.
        IsItDepartment = _currentEmployeeService.CurrentEmployee?.Department == Department.InformationTechnology;

        Employees = new ObservableCollection<EmployeeModel>();
        FilteredEmployees = new ObservableCollection<EmployeeModel>();

        _ = LoadEmployees();
    }

    /// <summary>
    ///     Gets whether the current employee is in the IT department.
    /// </summary>
    public bool IsItDepartment
    {
        get => _isItDepartment;
        private set
        {
            _isItDepartment = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets the current logged in employee's id.
    /// </summary>
    public int CurrentEmployeeId
    {
        get => _currentEmployeeId;
        private set
        {
            _currentEmployeeId = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets the collection of all employees for display.
    /// </summary>
    public ObservableCollection<EmployeeModel> Employees
    {
        get => _employees;
        private set
        {
            _employees = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets the collection of filtered assets for display.
    /// </summary>
    public ObservableCollection<EmployeeModel> FilteredEmployees
    {
        get => _filteredEmployees;
        private set
        {
            _filteredEmployees = value;
            OnPropertyChanged();
        }
    }

    public EmployeeModel SelectedEmployeeModel
    {
        get => _selectedEmployeeModel;
        private set
        {
            _selectedEmployeeModel = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Displays the success or failure message to the user.
    /// </summary>
    public string Message
    {
        get => _message;
        set
        {
            _message = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the search text for filtering employees.
    /// </summary>
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (_searchText != value)
            {
                _searchText = value;
                OnPropertyChanged();
                FilterEmployees();
            }
        }
    }

    /// <summary>
    ///     Gets the total amount of employees.
    /// </summary>
    public int TotalEmployeeCount
    {
        get => _totalEmployeeCount;
        private set
        {
            _totalEmployeeCount = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Loads all the employees in the database if the current logged in employee is in the IT department.
    ///     Otherwise only load the current logged in employee's details.
    /// </summary>
    private async Task LoadEmployees()
    {
        try
        {
            Employees.Clear();
            FilteredEmployees.Clear();

            // Get all employees if current employee is in the IT department, otherwise only get the logged in employee's details.
            if (IsItDepartment)
            {
                var employees = await _employeeService.GetAllEmployeesAsync();

                foreach (var employee in employees) Employees.Add(employee);
            }
            else
            {
                var employee = await _employeeService.GetEmployeeByIdAsync(CurrentEmployeeId);

                if (employee != null) Employees.Add(employee);
            }

            foreach (var employee in Employees) FilteredEmployees.Add(employee);

            // Get the total employee count for status card.
            TotalEmployeeCount = Employees.Count;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    /// <summary>
    ///     Filters the employee collection from the SearchText.
    ///     Updates the FilterEmployee collection.
    /// </summary>
    private void FilterEmployees()
    {
        FilteredEmployees.Clear();

        if (string.IsNullOrEmpty(SearchText))
        {
            foreach (var employee in Employees) FilteredEmployees.Add(employee);
        }
        else
        {
            // Convert search text to lowercase.    
            var searchLower = SearchText.ToLower();

            var filtered = Employees.Where(e =>
                (e.FirstName?.ToLower().Contains(searchLower) ?? false) ||
                (e.LastName?.ToLower().Contains(searchLower) ?? false) ||
                (e.Email?.ToLower().Contains(searchLower) ?? false) ||
                e.Department.ToString().ToLower().Contains(searchLower)
            );

            foreach (var employee in filtered) FilteredEmployees.Add(employee);
        }
    }

    /// <summary>
    ///     Deletes an employee from the database.
    /// </summary>
    /// <param name="employeeModel">Employee to be deleted.</param>
    [RelayCommand]
    private async Task DeleteEmployee(EmployeeModel employeeModel)
    {
        try
        {
            if (employeeModel == null) return;

            // Stop non IT department employee deleting another employee.
            if (!IsItDepartment && employeeModel.EmployeeId != CurrentEmployeeId)
            {
                Message = "Cannot delete employee that doesn't belong to this employee.";
                return;
            }

            await _employeeService.DeleteEmployeeAsync(employeeModel.EmployeeId);

            Employees.Remove(employeeModel);
            FilteredEmployees.Remove(employeeModel);

            // If employee deletes themselves from the system, logout.
            if (employeeModel.EmployeeId == CurrentEmployeeId)
            {
                var mainWindow = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();
                mainWindow?.Logout();
            }

            Message = $"{employeeModel.FirstName} {employeeModel.LastName} has been deleted!";

            TotalEmployeeCount = Employees.Count;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            Message = $"Could not delete {employeeModel.FirstName} {employeeModel.LastName}!";
            throw;
        }
    }

    /// <summary>
    ///     Navigates to the add employee view.
    /// </summary>
    [RelayCommand]
    public void NavigateToAddEmployee()
    {
        var mainWindow = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();
        mainWindow?.NavigateToAddEmployee();
    }

    /// <summary>
    ///     Navigates to the edit employee view.
    /// </summary>
    /// <param name="employeeModel">Employee to edit</param>
    [RelayCommand]
    public void EditEmployee(EmployeeModel employeeModel)
    {
        var mainWindow = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();
        mainWindow?.NavigateToEditEmployee(employeeModel);
    }

    /// <summary>
    ///     Navigates back to the dashboard.
    /// </summary>
    [RelayCommand]
    private void Dashboard()
    {
        var mainWindow = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();
        mainWindow?.NavigateToDashboard();
    }
}