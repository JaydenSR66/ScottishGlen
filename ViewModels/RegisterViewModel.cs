using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ScottishGlen.Models;
using ScottishGlen.Services;
using ScottishGlen.Views;

namespace ScottishGlen.ViewModels;

/// <summary>
/// Handles the registration functionality  for the system.
/// </summary>
public partial class RegisterViewModel : ViewModelBase
{
    private readonly EmployeeService _employeeService;
    private readonly AuthenticationService _authenticationService;
    private readonly CurrentEmployeeService _currentEmployeeService;

    private string _firstName;
    private string _lastName;
    private string _email;
    private string _password;
    private string _confirmPassword;
    private string _department;
    private string _message;
    
    public IEnumerable<string> Departments => Enum.GetNames(typeof(Department));

    public RegisterViewModel(EmployeeService employeeService, AuthenticationService authenticationService, CurrentEmployeeService currentEmployeeService)
    {
        _employeeService = employeeService;
        _authenticationService = authenticationService;
        _currentEmployeeService = currentEmployeeService;
    }
    
    /// <summary>
    /// Gets and sets the first name entered by the user.
    /// </summary>
    public string FirstName
    {
        get =>  _firstName;
        set
        {
            _firstName = value;
            OnPropertyChanged();
        }
    }
    
    /// <summary>
    /// Gets and sets the last name.
    /// </summary>
    public string LastName
    {
        get => _lastName;
        set
        {
            _lastName = value;
            OnPropertyChanged();
        }
    }
    
    /// <summary>
    /// Gets and sets the email address.
    /// </summary>
    public string Email
    {
        get => _email;
        set
        {
            _email = value;
            OnPropertyChanged();
        }
    }
    
    /// <summary>
    /// Gets and sets the password.
    /// </summary>
    public string Password
    {
        get => _password;
        set
        {
            _password = value;
            OnPropertyChanged();
        }
    }
    
    /// <summary>
    /// Gets and sets the password.
    /// </summary>
    public string ConfirmPassword
    {
        get => _confirmPassword;
        set
        {
            _confirmPassword = value;
            OnPropertyChanged();
        }
    }
    
    /// <summary>
    /// Gets and sets the department.
    /// </summary>
    public string Department
    {
        get => _department;
        set
        {
            _department = value;
            OnPropertyChanged();
        }
    }
    
    /// <summary>
    /// Displays the success or failure message.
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

    [RelayCommand]
    private async Task Register()
    {
        if (!await ValidateRegistration()) return;
        
        try
        {
            // Parse the department string to the department enum.
            if (!Enum.TryParse<Department>(Department, ignoreCase: true, out var departmentEnum))
            {
                Message = "Invalid department selected!";
                return;
            }
            
            var employee = new EmployeeModel(
                0,
                FirstName, 
                LastName,
                Email,
                Password,
                departmentEnum
            );
            
            var createdEmployee = await _employeeService.AddEmployee(employee);

            if (createdEmployee != null)
            {
                await AuthenticateEmployee();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            Message = "Could not register!";
            throw;
        }
    }
    
    /// <summary>
    /// Automatically attempts to authenticate and login the newly created employee.
    /// </summary>
    /// <param name="createdEmployee">The newly created employee.</param>
    private async Task AuthenticateEmployee()
    {
        try
        {
            var employee = await _authenticationService.LoginAsync(Email, Password);

            if (employee != null)
            {
                _currentEmployeeService.Login(employee);
                NavigateToMainWindow();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            Message = "Could not authenticate!";
            throw;
        }
    }
    
    /// <summary>
    ///     Validates that all input fields are not empty and format is correct.
    /// </summary>
    /// <returns>True or false based on the validation check result.</returns>
    private async Task<bool> ValidateRegistration()
    {
        if (string.IsNullOrWhiteSpace(FirstName))
        {
            Message = "First name cannot be empty!";
            return false;
        }

        if (string.IsNullOrWhiteSpace(LastName))
        {
            Message = "Last name cannot be empty!";
            return false;
        }

        if (string.IsNullOrWhiteSpace(Email))
        {
            Message = "Email cannot be empty!";
            return false;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            Message = "Password cannot be empty!";
            return false;
        }

        if (string.IsNullOrWhiteSpace(Department))
        {
            Message = "Department cannot be empty!";
            return false;
        }
        
        if (!Email.Contains("@") || !Email.Contains("."))
        {
            Message = "Invalid email format!";
            return false;
        }

        if (await _employeeService.EmailExistsAsync(Email))
        {
            Message = "Email already exists!";
            return false;
        }

        if ((string.IsNullOrEmpty(Password) && string.IsNullOrEmpty(ConfirmPassword)) || Password != ConfirmPassword)
        {
            Message = "Password must match and cannot be empty!";
            return false;
        }

        return true; // If all validation passed return true.
    }
    
    /// <summary>
    /// Navigates to the login window.
    /// </summary>
    [RelayCommand]
    private void NavigateToLogin()
    {
        // Store the reference to the current register window.
        var registerWindow = Program.Desktop?.MainWindow;

        // Navigate to the Login Window.
        var loginView = Program.ServiceProvider?.GetRequiredService<LoginViewModel>();
        Program.Desktop!.MainWindow = new LoginWindow { DataContext = loginView };
        Program.Desktop.MainWindow.Show();

        registerWindow?.Close();
    }
    
    /// <summary>
    /// Navigates to the main window.
    /// </summary>
    [RelayCommand]
    private void NavigateToMainWindow()
    {
        // Store the reference to the current register window.
        var registerWindow = Program.Desktop?.MainWindow;

        // Navigate to the Main Window.
        var mainView = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();
        Program.Desktop!.MainWindow = new MainWindow { DataContext = mainView };
        Program.Desktop.MainWindow.Show();

        registerWindow?.Close(); // Close the login window after navigation.
    }
}