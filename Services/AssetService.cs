using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ScottishGlen.Models;

namespace ScottishGlen.Services;

public class AssetService
{
    private readonly DbConnection _dbConnection;

    /// <summary>
    ///     Initilises a new instance of the asset service.
    /// </summary>
    /// <param name="dbConnection">Database context used for database queries.</param>
    public AssetService(DbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    /// <summary>
    ///     Gets all assets (hardware and software) for display.
    /// </summary>
    /// <returns>List of assets with combined data hardware and software details.</returns>
    public async Task<List<AssetDisplayModel>> GetAllAssetsAsync()
    {
        try
        {
            // Database call to retrieve both hardware and software data and group them together.
            var rawAssets = await _dbConnection.Hardware
                .GroupJoin(
                    _dbConnection.Software,
                    h => h.HardwareId,
                    s => s.HardwareId,
                    (hardware, software) => new { hardware, software })
                .SelectMany(
                    x => x.software.DefaultIfEmpty(),
                    (x, software) => new { x.hardware, software })
                .GroupJoin(
                    _dbConnection.Employee,
                    x => x.hardware.EmployeeId,
                    e => e.EmployeeId,
                    (x, employees) => new { x.hardware, x.software, employees })
                .SelectMany(
                    x => x.employees.DefaultIfEmpty(),
                    (x, employee) => new
                    {
                        x.hardware.HardwareId,
                        SoftwareId = x.software != null ? (int?)x.software.SoftwareId : null,
                        x.hardware.Tag,
                        x.hardware.Model,
                        x.hardware.Processor,
                        x.hardware.RamGb,
                        x.hardware.StorageGb,
                        x.hardware.IpAddress,
                        x.hardware.Notes,
                        x.hardware.Type,
                        x.hardware.PurchaseDate,
                        x.hardware.DateAdded,
                        x.hardware.LastEdited,
                        OperatingSystem = x.software != null ? x.software.OperatingSystem : null,
                        Version = x.software != null ? x.software.Version : null,
                        Manufacturer = x.software != null ? x.software.Manufacturer : null,
                        EmployeeId = employee != null ? (int?)employee.EmployeeId : null,
                        FirstName = employee != null ? employee.FirstName : null,
                        LastName = employee != null ? employee.LastName : null
                    })
                .ToListAsync();

            var assets = rawAssets
                .Select(x => new AssetDisplayModel(
                    x.HardwareId,
                    x.SoftwareId,
                    x.Tag,
                    x.Model,
                    x.Processor,
                    x.RamGb,
                    x.StorageGb,
                    x.IpAddress,
                    x.Notes,
                    x.Type,
                    x.PurchaseDate,
                    x.DateAdded,
                    x.LastEdited,
                    x.OperatingSystem,
                    x.Version,
                    x.Manufacturer,
                    x.EmployeeId,
                    x.FirstName != null && x.LastName != null ? $"{x.FirstName} {x.LastName}" : null
                ))
                .OrderBy(a => a.Tag)
                .ToList();

            // Return assets with hardware and software data grouped together.
            return assets;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return new List<AssetDisplayModel>();
        }
    }

    /// <summary>
    ///     Gets assets for a specific employee.
    /// </summary>
    /// <param name="employeeId">The employee id to filter by.</param>
    /// <returns>List of assets for the specific employee.</returns>
    public async Task<List<AssetDisplayModel>> GetAssetsByEmployeeAsync(int employeeId)
    {
        try
        {
            // Calls GetAllAssetAsync to retrieve all assets, only returns the assets that have that specific employee id.
            var assets = await GetAllAssetsAsync();
            return assets.Where(a => a.EmployeeId == employeeId).ToList();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return new List<AssetDisplayModel>();
        }
    }

    /// <summary>
    ///     Deletes a hardware and its associated software data.
    /// </summary>
    /// <param name="hardwareId">The hardware id to delete.</param>
    public async Task DeleteAssetAsync(int hardwareId)
    {
        try
        {
            // Retrieve the hardware using hardware ID.
            var hardware = await _dbConnection.Hardware
                .FirstOrDefaultAsync(h => h.HardwareId == hardwareId);

            if (hardware != null)
            {
                // Database call to delete the hardware, software data will be deleted too.
                _dbConnection.Hardware.Remove(hardware);
                await _dbConnection.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}