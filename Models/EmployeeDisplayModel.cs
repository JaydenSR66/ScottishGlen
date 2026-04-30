namespace ScottishGlen.Models;

/// <summary>
///     Model for displaying employees in dropdown lists.
/// </summary>
public class EmployeeDisplayModel
{
    public EmployeeDisplayModel(int employeeId, string firstName, string lastName)
    {
        EmployeeId = employeeId;
        FirstName = firstName;
        LastName = lastName;

        // If employee ID is equal to 0 display Unassigned.
        if (employeeId == 0)
            DisplayName = "Unassign";
        else
            DisplayName = $"{firstName} {lastName} ({employeeId})";
    }

    public int EmployeeId { get; set; }
    public string DisplayName { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
}