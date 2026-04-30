using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScottishGlen.Models;

/// <summary>
///     Represents an employee in ScottishGlen, this entity maps to the employees table in the database.
/// </summary>
[Table("employee")]
public class EmployeeModel
{
    public EmployeeModel()
    {
    }

    public EmployeeModel(int employeeId, string firstName, string lastName, string email, string password,
        Department department)
    {
        EmployeeId = employeeId;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Password = password;
        Department = department;
    }

    [Key] [Required] public int EmployeeId { get; set; }

    [Required] [MaxLength(50)] public string FirstName { get; set; } = string.Empty;

    [Required] [MaxLength(50)] public string LastName { get; set; } = string.Empty;

    [Required] [MaxLength(100)] public string Email { get; set; } = string.Empty;

    [Required] [MaxLength(250)] public string Password { get; set; } = string.Empty;

    [Required] public Department Department { get; set; }
}

/// <summary>
///     Defines the department within ScottishGlen.
///     Uses "Display(Name =)" for interface display.
/// </summary>
public enum Department
{
    [Display(Name = "Finance")] Finance,

    [Display(Name = "Human Resources")] HumanResources,

    [Display(Name = "Operations")] Operations,

    [Display(Name = "Sales")] Sales,

    [Display(Name = "Information Technology")]
    InformationTechnology
}