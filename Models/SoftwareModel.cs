using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScottishGlen.Models;

/// <summary>
///     Represents hardware in ScottishGlen, this entity maps to the hardware table in the database.
/// </summary>
[Table("software")]
public class SoftwareModel
{
    [Key] [Column("softwareId")] public int SoftwareId { get; set; }

    [Required] [Column("hardwareId")] public int HardwareId { get; set; }

    [Required]
    [Column("operatingSystem")]
    [MaxLength(255)]
    public string OperatingSystem { get; set; } = string.Empty;

    [Required]
    [Column("version")]
    [MaxLength(255)]
    public string Version { get; set; } = string.Empty;

    [Required]
    [Column("manufacturer")]
    [MaxLength(255)]
    public string Manufacturer { get; set; } = string.Empty;
}