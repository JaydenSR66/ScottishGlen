using ScottishGlen.Models;

namespace ScottishGlen.Services;

/// <summary>
///     Manages the current authenticated employee within the system.
/// </summary>
public class CurrentEmployeeService
{
    /// <summary>
    ///     Represents the current employee logged in, will be null if no employee is authenticated.
    /// </summary>
    public EmployeeModel? CurrentEmployee { get; private set; }

    /// <summary>
    ///     Checks if an employee is currently logged in.
    /// </summary>
    public bool isLoggedIn => CurrentEmployee != null;

    /// <summary>
    ///     Sets the provided employee to the currently logged in employee.
    /// </summary>
    /// <param name="employeeModel"></param>
    public void Login(EmployeeModel employeeModel)
    {
        CurrentEmployee = employeeModel;
    }

    /// <summary>
    ///     Logouts the employee, by clearing the stored reference.
    /// </summary>
    public void Logout()
    {
        CurrentEmployee = null;
    }
}