#region Imports

using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ScottishGlen.Models;

#endregion

namespace ScottishGlen.Services;

/// <summary>
///     Handles all the authentication operations.
/// </summary>
public class AuthenticationService
{
    private readonly DbConnection _dbConnection;

    /// <summary>
    ///     Initialises a new instance of the AuthenticationService class.
    /// </summary>
    /// <param name="dbConnection">Database context used for database queries.</param>
    public AuthenticationService(DbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    /// <summary>
    ///     Authenticates the employee into the system using their email and password.
    /// </summary>
    /// <param name="email">The employee's email.</param>
    /// <param name="password">The employee's password.</param>
    /// <returns>The matching employee object if authentication is successful otherwise returns null.</returns>
    public async Task<EmployeeModel?> LoginAsync(string email, string password)
    {
        // Find the employee using their email.
        var employee = await _dbConnection.Employee.FirstOrDefaultAsync(e => e.Email == email);

        // If no matching employee is not found return null.
        if (employee == null) return null;

        // Validates the password against the hashed password in the database.
        var passwordValid = BCrypt.Net.BCrypt.Verify(password, employee.Password);

        // Return the employee object if password matches otherwise return null.
        return passwordValid ? employee : null;
    }
}