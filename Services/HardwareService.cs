using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ScottishGlen.Models;

namespace ScottishGlen.Services;

/// <summary>
///     Service for managing hardware operations in the database.
/// </summary>
public class HardwareService
{
    private readonly DbConnection _dbConnection;

    /// <summary>
    ///     Initilises a new instance of the hardware service.
    /// </summary>
    /// <param name="dbConnection">Database context used for database queries.</param>
    public HardwareService(DbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    /// <summary>
    ///     Function for adding new hardware details to the database.
    /// </summary>
    /// <param name="hardwareModel">The hardware information.</param>
    /// <returns>The hardware added to the database.</returns>
    public async Task<HardwareModel> SaveHardwareAsync(HardwareModel hardwareModel)
    {
        try
        {
            // Set timestamp.
            hardwareModel.DateAdded = DateTime.Now;
            hardwareModel.LastEdited = DateTime.Now;

            // Adds asset to the database.
            await _dbConnection.Hardware.AddAsync(hardwareModel);
            await _dbConnection.SaveChangesAsync();

            return hardwareModel;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    /// <summary>
    ///     Retrieves all the hardware records in the database.
    /// </summary>
    /// <returns>List of all hardware records.</returns>
    public async Task<List<HardwareDisplayModel>> GetAllHardwareAsync()
    {
        try
        {
            // Get all the hardware records and order by the tag first.
            var hardware = await _dbConnection.Hardware
                .OrderBy(h => h.Tag)
                .Select(h =>
                    new HardwareDisplayModel(h.HardwareId, h.EmployeeId, h.Model, h.Tag, $"{h.Model}, ({h.Tag})"))
                .ToListAsync();

            return hardware;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return new List<HardwareDisplayModel>();
        }
    }

    /// <summary>
    ///     Updates an existing hardware in the database.
    /// </summary>
    /// <param name="hardwareModel">Hardware entity to update.</param>
    public async Task UpdateHardwareAsync(HardwareModel hardwareModel)
    {
        try
        {
            // Get the existing hardware data from the database.
            var existingHardware = await _dbConnection.Hardware.FindAsync(hardwareModel.HardwareId);

            if (existingHardware != null)
            {
                existingHardware.Tag = hardwareModel.Tag;
                existingHardware.Model = hardwareModel.Model;
                existingHardware.Processor = hardwareModel.Processor;
                existingHardware.RamGb = hardwareModel.RamGb;
                existingHardware.StorageGb = hardwareModel.StorageGb;
                existingHardware.IpAddress = hardwareModel.IpAddress;
                existingHardware.Type = hardwareModel.Type;
                existingHardware.Notes = hardwareModel.Notes;
                existingHardware.PurchaseDate = hardwareModel.PurchaseDate;
                existingHardware.LastEdited = hardwareModel.LastEdited;
                existingHardware.EmployeeId = hardwareModel.EmployeeId;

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