# region Imports

using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using ScottishGlen.Services;
using ScottishGlen.Views;

#endregion

namespace ScottishGlen.ViewModels;

/// <summary>
///     Handles the login functionalilty for the system.
///     Manages user input and interaction with the authentication service.
/// </summary>
public partial class LoginViewModel : ViewModelBase
{
    private readonly AuthenticationService _authService;
    private readonly CurrentEmployeeService _currentEmployeeService;

    private string _email = string.Empty;
    private string _message = string.Empty;
    private string _password = string.Empty;

    /// <summary>
    ///     Initialises a new instance of the LoginViewModel class.
    ///     Injects related services.
    /// </summary>
    /// <param name="authService">The authentication service, verifies employee's details.</param>
    /// <param name="currentEmployeeService">The current employee service, holds the current logged in employee's information</param>
    public LoginViewModel(
        AuthenticationService authService,
        CurrentEmployeeService currentEmployeeService
    )
    {
        _authService = authService;
        _currentEmployeeService = currentEmployeeService;
    }

    /// <summary>
    ///     Gets and sets the email entered by the user during the login.
    ///     Automatically updates the user interface when the value is changed.
    /// </summary>
    public string Email
    {
        get => _email;
        set
        {
            _email = value;
            OnPropertyChanged(); // Tells the interface that the value has changed.
        }
    }

    /// <summary>
    ///     Gets and sets the password entered by the user during the login.
    ///     Automatically updates the user interface when the value is changed.
    /// </summary>
    public string Password
    {
        get => _password;
        set
        {
            _password = value;
            OnPropertyChanged(); // Tells the interface that the value has changed.
        }
    }

    /// <summary>
    ///     Displays the validation messages to the user during the login.
    /// </summary>
    public string Message
    {
        get => _message;
        set
        {
            _message = value;
            OnPropertyChanged(); // Tells the interface that the value has changed
        }
    }

    /// <summary>
    ///     Command executed when the user attempts to log in.
    ///     Validates input and authentication details.
    /// </summary>
    [RelayCommand]
    private async Task Login()
    {
        // Clear any previous message.
        Message = string.Empty;

        // Validate that the login details are valid.
        if (!validLogin()) return;

        try
        {
            // Authenticate the user using their provided details.
            var employee = await _authService.LoginAsync(Email, Password);

            // If the authentication is successful employee is return, if employee is not null
            if (employee != null)
            {
                // Store the logged in employee's details in the "CurrentEmployeeService".
                _currentEmployeeService.Login(employee);
                
                NavigateToMainWindow();
                
            }
            else
            {
                // Display the error message.
                Message = "Invalid login credntials!";
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message); // Display error message in the console.
            Message = "Login failed, Please try again later!";
        }
    }

    /// <summary>
    ///     Validates the user input using the details provided.
    /// </summary>
    /// <returns>True if the login details are valid otherwise return false.</returns>
    private bool validLogin()
    {
        // Checks that the email and password are not empty.
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            Message = "Email or Password cannot be empty!"; // Display the error message.
            return false; // Return false.
        }

        // Checks the email format is correct.
        if (!Email.Contains("@") || !Email.Contains("."))
        {
            Message = "Invalid Email"; // Display error message.
            return false; // Return false.
        }

        // If validation passed, return true.
        return true;
    }
    
    /// <summary>
    /// Navigates to the main window.
    /// </summary>
    private void NavigateToMainWindow()
    {
        // Store the reference to the current login window.
        var loginWindow = Program.Desktop?.MainWindow;

        // Navigate to the Main Window.
        var mainView = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();
        Program.Desktop!.MainWindow = new MainWindow { DataContext = mainView };
        Program.Desktop.MainWindow.Show();

        loginWindow?.Close(); // Close the login window after navigation.
    }
    
    /// <summary>
    /// Navigates to the register window.
    /// </summary>
    [RelayCommand]
    private void NavigateToRegister()
    {
        // Store the reference to the current login window.
        var loginWindow = Program.Desktop?.MainWindow;

        // Navigate to the register Window.
        var registerView = Program.ServiceProvider?.GetRequiredService<RegisterViewModel>();
        Program.Desktop!.MainWindow = new RegisterWindow { DataContext = registerView };
        Program.Desktop.MainWindow.Show();

        loginWindow?.Close(); // Close the login window after navigation.
    }
}