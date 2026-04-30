using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using ScottishGlen.Models;
using ScottishGlen.Services;

namespace ScottishGlen.ViewModels;

/// <summary>
///     Handles the creation of an employee.
/// </summary>
public partial class AddEmployeeViewModel : ViewModelBase
{
    private readonly CurrentEmployeeService _currentEmployeeService;
    private readonly EmployeeService _employeeService;
    private string _confirmPassword = string.Empty;
    private string _department = string.Empty;
    private string _email = string.Empty;

    // Employee Properties.
    private string _firstName = string.Empty;
    private bool _isItDepartment;
    private string _lastName = string.Empty;

    private string _message = string.Empty;
    private string _password = string.Empty;

    public AddEmployeeViewModel(CurrentEmployeeService currentEmployeeService, EmployeeService employeeService)
    {
        _currentEmployeeService = currentEmployeeService;
        _employeeService = employeeService;

        // Checks if current employee is in the IT department.
        IsItDepartment = _currentEmployeeService.CurrentEmployee?.Department == Models.Department.InformationTechnology;

        // If employee is not in the IT department, back to employee display.
        if (!IsItDepartment) NavigateToEmployees();
    }

    public IEnumerable<string> Departments => Enum.GetNames(typeof(Department));

    /// <summary>
    ///     Gets whether the current employee is in the IT Department.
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
    ///     Display success or failure messages.
    /// </summary>
    public string Message
    {
        get => _message;
        private set
        {
            _message = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the employee's first name.
    /// </summary>
    public string FirstName
    {
        get => _firstName;
        set
        {
            _firstName = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets employee's last name.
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
    ///     Gets and sets the employee's email address.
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
    ///     Gets and sets the employee's password.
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
    ///     Gets and sets the cofirm password.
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
    ///     Gets and sets the employee's department.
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
    ///     Adds a new employee into the database using the information entered in the add employee form.
    /// </summary>
    [RelayCommand]
    private async Task AddEmployee()
    {
        if (!await ValidateEmployee()) return;

        try
        {
            // Parse the department string to the Department enum
            if (!Enum.TryParse<Department>(Department, out var departmentEnum))
            {
                Message = "Invalid department selected!";
                return;
            }

            var employee = new EmployeeModel
            {
                FirstName = FirstName,
                LastName = LastName,
                Email = Email,
                Password = Password,
                Department = departmentEnum
            };

            await _employeeService.AddEmployee(employee);

            Message = $"{employee.FirstName}{employee.LastName} added successfully!";
            await Task.Delay(1500);
            NavigateToEmployees();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    /// <summary>
    ///     Validates that all input fields are not empty and format is correct.
    /// </summary>
    /// <returns>True or false based on the validation check result.</returns>
    private async Task<bool> ValidateEmployee()
    {
        if (string.IsNullOrEmpty(FirstName))
        {
            Message = "First name cannot be empty!";
            return false;
        }

        if (string.IsNullOrEmpty(LastName))
        {
            Message = "Last name cannot be empty!";
            return false;
        }

        if (string.IsNullOrEmpty(Email) || !Email.Contains("@") || !Email.Contains("."))
        {
            Message = "Email invalid or empty!";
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

        if (string.IsNullOrEmpty(Department))
        {
            Message = "Department cannot be empty!";
            return false;
        }

        return true; // Return true if validation passes.
    }

    /// <summary>
    ///     Navigates back to the employee display
    /// </summary>
    [RelayCommand]
    private void NavigateToEmployees()
    {
        var mainWindow = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();
        mainWindow?.NavigateToEmployees();
    }
}