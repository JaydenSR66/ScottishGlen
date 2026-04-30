using System;

namespace ScottishGlen.Models;

/// <summary>
///     Model for displaying combined hardware and software asset information.
/// </summary>
public class AssetDisplayModel
{
    public AssetDisplayModel(
        int hardwareId,
        int? softwareId,
        string tag,
        string model,
        string processor,
        string ramGb,
        string storageGb,
        string ipAddress,
        string notes,
        string type,
        DateTime purchaseDate,
        DateTime dateAdded,
        DateTime? lastEdited,
        string operatingSystem,
        string version,
        string manufacturer,
        int? employeeId,
        string employeeName)
    {
        HardwareId = hardwareId;
        SoftwareId = softwareId;
        Tag = tag;
        Model = model;
        Processor = processor;
        RamGb = ramGb;
        StorageGb = storageGb;
        IpAddress = ipAddress;
        Notes = notes ?? "N/A";
        Type = type;
        PurchaseDate = purchaseDate;
        DateAdded = dateAdded;
        LastEdited = lastEdited;
        OperatingSystem = operatingSystem ?? "Not Installed";
        Version = version ?? "N/A";
        Manufacturer = manufacturer ?? "N/A";
        EmployeeId = employeeId;
        EmployeeName = employeeName ?? "N/A";
    }

    public int HardwareId { get; set; }
    public int? SoftwareId { get; set; }
    public string Tag { get; set; }
    public string Model { get; set; }
    public string Processor { get; set; }
    public string RamGb { get; set; }
    public string StorageGb { get; set; }
    public string IpAddress { get; set; }
    public string Notes { get; set; }
    public string Type { get; set; }
    public DateTime PurchaseDate { get; set; }
    public DateTime DateAdded { get; set; }
    public DateTime? LastEdited { get; set; }
    public string OperatingSystem { get; set; }
    public string Version { get; set; }
    public string Manufacturer { get; set; }
    public int? EmployeeId { get; set; }
    public string EmployeeName { get; set; }


    // Display active or inactive status for assets.
    private bool HasEmployee => EmployeeId.GetValueOrDefault() > 0;
    private bool HasSoftware => SoftwareId.GetValueOrDefault() > 0;
    public string StatusText => HasEmployee && HasSoftware ? "Active" : "Inactive";
    public string StatusColour => HasEmployee && HasSoftware ? "#10B981" : "#F59E0B";
}