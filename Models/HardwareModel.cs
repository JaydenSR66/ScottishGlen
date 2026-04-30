using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScottishGlen.Models;

/// <summary>
///     Represents hardware in ScottishGlen, this entity maps to the hardware table in the database.
/// </summary>
[Table("hardware")]
public class HardwareModel
{
    [Key] [Column("hardwareId")] public int HardwareId { get; set; }

    [Column("employeeId")] public int? EmployeeId { get; set; }

    [Required]
    [Column("tag")]
    [MaxLength(255)]
    public string Tag { get; set; } = string.Empty;

    [Required]
    [Column("model")]
    [MaxLength(255)]
    public string Model { get; set; } = string.Empty;

    [Required]
    [Column("type")]
    [MaxLength(255)]
    public string Type { get; set; } = string.Empty;

    [Required]
    [Column("processor")]
    [MaxLength(255)]
    public string Processor { get; set; } = string.Empty;

    [Required]
    [Column("ramGB")]
    [MaxLength(255)]
    public string RamGb { get; set; } = string.Empty;

    [Required]
    [Column("storageGB")]
    [MaxLength(255)]
    public string StorageGb { get; set; } = string.Empty;

    [Required]
    [Column("ipAddress")]
    [MaxLength(255)]
    public string IpAddress { get; set; } = string.Empty;

    [Required]
    [Column("notes")]
    [MaxLength(100)]
    public string? Notes { get; set; } = string.Empty;

    [Required] [Column("purchaseDate")] public DateTime PurchaseDate { get; set; }

    [Required] [Column("dateAdded")] public DateTime DateAdded { get; set; }

    [Column("lastEdited")] public DateTime LastEdited { get; set; }
}