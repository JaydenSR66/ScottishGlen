using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using ScottishGlen.Models;
using ScottishGlen.Services;

namespace ScottishGlen.ViewModels;

public partial class EditEmployeeViewModel : ViewModelBase
{
    private readonly CurrentEmployeeService _currentEmployeeService;
    private readonly EmployeeService _employeeService;
    private readonly IServiceProvider _serviceProvider;
    private bool _canEditDepartment;
    private string _confirmPassword = string.Empty;
    private int? _currentEmployeeId;
    private string _department = string.Empty;
    private string _email = string.Empty;

    // Employee Properties.
    private string _firstName = string.Empty;
    private bool _isItDepartment;
    private string _lastName = string.Empty;

    private string _message = string.Empty;
    private string _password = string.Empty;
    private EmployeeModel _selectedEmployeeModel;

    public EditEmployeeViewModel(CurrentEmployeeService currentEmployeeService, EmployeeService employeeService,
        IServiceProvider serviceProvider)
    {
        _currentEmployeeService = currentEmployeeService;
        _employeeService = employeeService;
        _serviceProvider = serviceProvider;

        // Checks that the current employee is in the IT department.
        IsItDepartment = _currentEmployeeService.CurrentEmployee?.Department == Models.Department.InformationTechnology;
        CurrentEmployeeId = currentEmployeeService.CurrentEmployee?.EmployeeId;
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
    ///     Gets the current logged in employee's id.
    /// </summary>
    public int? CurrentEmployeeId
    {
        get => _currentEmployeeId;
        private set
        {
            _currentEmployeeId = value;
            OnPropertyChanged();
        }
    }

    public bool CanEditDepartment
    {
        get => _canEditDepartment;
        private set
        {
            _canEditDepartment = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the selected employee to edit.
    /// </summary>
    public EmployeeModel SelectedEmployeeModel
    {
        get => _selectedEmployeeModel;
        set
        {
            _selectedEmployeeModel = value;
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
    ///     Loads an employees data for editing.
    /// </summary>
    /// <param name="employeeModel">The employee to edit.</param>
    public async Task LoadEmploye(EmployeeModel employeeModel)
    {
        try
        {
            if (employeeModel == null) return;

            // Non IT employee's can only edit themselves.
            if (!IsItDepartment && CurrentEmployeeId != employeeModel.EmployeeId)
            {
                Message = "You do not have permission to edit this employee!";
                await Task.Delay(500);
                NavigateToEmployees();
                return;
            }

            SelectedEmployeeModel = employeeModel;
            FirstName = employeeModel.FirstName;
            LastName = employeeModel.LastName;
            Email = employeeModel.Email;
            Password = string.Empty;
            Department = employeeModel.Department.ToString();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            Message = $"Error loading {SelectedEmployeeModel?.FirstName} {SelectedEmployeeModel?.LastName} data";
            throw;
        }
    }


    [RelayCommand]
    public async Task UpdateEmployee()
    {
        if (!await ValidateEmployee()) return;

        try
        {
            if (SelectedEmployeeModel == null) ;

            // Parse the department string to the Department enum
            if (!Enum.TryParse<Department>(Department, out var departmentEnum))
            {
                Message = "Invalid department selected!";
                return;
            }

            SelectedEmployeeModel.FirstName = FirstName;
            SelectedEmployeeModel.LastName = LastName;
            SelectedEmployeeModel.Email = Email;
            SelectedEmployeeModel.Password = Password;

            if (IsItDepartment) SelectedEmployeeModel.Department = departmentEnum;

            await _employeeService.UpdateEmployee(SelectedEmployeeModel);

            Message = $"{SelectedEmployeeModel.FirstName} {SelectedEmployeeModel.LastName} updated successfully!";
            await Task.Delay(1500);
            NavigateToEmployees();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            Message = $"Error updating {SelectedEmployeeModel?.FirstName} {SelectedEmployeeModel?.LastName}";
            throw;
        }
    }

    /// <summary>
    ///     Validates that all input fields are not empty and format is correct.
    /// </summary>
    /// <returns>True or false based on the validation check result.</returns>
    public async Task<bool> ValidateEmployee()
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

        if (Email != SelectedEmployeeModel.Email && await _employeeService.EmailExistsAsync(Email))
        {
            Message = "Email already exists!";
            return false;
        }

        if (!Email.Contains("@") || !Email.Contains("."))
        {
            Message = "Email invalid!";
            return false;
        }

        if (Password != ConfirmPassword)
        {
            Message = "Password must match!";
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
    ///     Navigates back to the employee display.
    /// </summary>
    [RelayCommand]
    public void NavigateToEmployees()
    {
        var mainWindw = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();
        mainWindw?.NavigateToEmployees();
    }
}