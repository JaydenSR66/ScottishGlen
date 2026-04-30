using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ScottishGlen.Models;

namespace ScottishGlen.Services;

public class EmployeeService
{
    private readonly DbConnection _dbConnection;

    /// <summary>
    ///     Initilises a new instance of the employee service.
    /// </summary>
    /// <param name="dbConnection">Database context used for database queries.</param>
    public EmployeeService(DbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    /// <summary>
    ///     Adds a new employee into the database.
    /// </summary>
    /// <param name="employeeModel">Employee to add.</param>
    /// <returns>The employee created in the database.</returns>
    public async Task<EmployeeModel> AddEmployee(EmployeeModel employeeModel)
    {
        try
        {
            // Hash the employee's password.
            var hashPassword = BCrypt.Net.BCrypt.HashPassword(employeeModel.Password);
            employeeModel.Password = hashPassword;

            await _dbConnection.Employee.AddAsync(employeeModel);
            await _dbConnection.SaveChangesAsync();

            return employeeModel;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    /// <summary>
    ///     Updates an existing employees details.
    /// </summary>
    /// <param name="employeeModel">The employee to update.</param>
    public async Task UpdateEmployee(EmployeeModel employeeModel)
    {
        try
        {
            var existingEmployee = await _dbConnection.Employee.FindAsync(employeeModel.EmployeeId);

            if (existingEmployee != null)
            {
                existingEmployee.FirstName = employeeModel.FirstName;
                existingEmployee.LastName = employeeModel.LastName;
                existingEmployee.Email = employeeModel.Email;
                existingEmployee.Department = employeeModel.Department;

                if (!string.IsNullOrEmpty(employeeModel.Password))
                    existingEmployee.Password = BCrypt.Net.BCrypt.HashPassword(employeeModel.Password);

                await _dbConnection.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    /// <summary>
    ///     Gets all the employees from the database.
    /// </summary>
    /// <returns>List of all employees within the database to be used in dropdown list.</returns>
    public async Task<List<EmployeeDisplayModel>> GetAllEmployeesForDisplayAsync()
    {
        try
        {
            // Database call to retrieve all employees.
            var employees = await _dbConnection.Employee
                .OrderBy(e => e.FirstName)
                .ThenBy(e => e.LastName)
                .Select(e => new EmployeeDisplayModel(e.EmployeeId, e.FirstName, e.LastName))
                .ToListAsync();

            return employees;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return new List<EmployeeDisplayModel>();
        }
    }

    /// <summary>
    ///     Gets all employees from the database
    /// </summary>
    /// <returns>List of all employees within the database to display all their details in the data grid.</returns>
    public async Task<List<EmployeeModel>> GetAllEmployeesAsync()
    {
        try
        {
            // Database call to retrieve all employee records.
            var employees = await _dbConnection.Employee
                .OrderBy(e => e.FirstName)
                .ThenBy(e => e.LastName)
                .Select(e =>
                    new EmployeeModel(e.EmployeeId, e.FirstName, e.LastName, e.Email, e.Password, e.Department))
                .ToListAsync();

            return employees;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return new List<EmployeeModel>();
        }
    }

    /// <summary>
    ///     Returns a specific employee's details.
    /// </summary>
    /// <param name="employeeId">Employee id to filter by.</param>
    /// <returns>An employees detail or null if employee was not found.</returns>
    public async Task<EmployeeModel?> GetEmployeeByIdAsync(int employeeId)
    {
        try
        {
            return await _dbConnection.Employee
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }

    /// <summary>
    ///     Deletes an emploee from the database.
    /// </summary>
    /// <param name="employeeId">The employee id to delete</param>
    public async Task DeleteEmployeeAsync(int employeeId)
    {
        try
        {
            // Retrieve the employee using employee id.
            var employee = await _dbConnection.Employee
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

            if (employee != null)
            {
                // Database call to delete the employee.
                _dbConnection.Employee.Remove(employee);
                await _dbConnection.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
    
    /// <summary>
    /// Checks if an email is already in use.
    /// </summary>
    /// <param name="email">The email to check.</param>
    /// <returns>True if the email exists otherwise false</returns>
    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _dbConnection.Employee.AnyAsync(e => e.Email == email.ToLower());
    }
}