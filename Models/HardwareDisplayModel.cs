namespace ScottishGlen.Models;

/// <summary>
///     Model for displaying hardware in dropdown lists.
/// </summary>
public class HardwareDisplayModel
{
    public HardwareDisplayModel(int hardwareId, int? employeeId, string model, string tag, string displayName)
    {
        HardwareId = hardwareId;
        EmployeeId = employeeId;
        Model = model;
        Tag = tag;
        DisplayName = $"{Model} ({Tag})";
    }

    public int HardwareId { get; set; }
    public int? EmployeeId { get; set; }
    public string Model { get; set; }
    public string Tag { get; set; }
    public string DisplayName { get; set; }
}