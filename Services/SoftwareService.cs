using System;
using System.Threading.Tasks;
using ScottishGlen.Models;

namespace ScottishGlen.Services;

public class SoftwareService
{
    private readonly DbConnection _dbConnection;

    /// <summary>
    ///     Initilises a new instance of the software service.
    /// </summary>
    /// <param name="dbConnection">Database context used for software queries.</param>
    public SoftwareService(DbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    /// <summary>
    ///     Function for adding new software details to the database.
    /// </summary>
    /// <param name="softwareModel">The software information.</param>
    /// <returns>The software recently added to the database.</returns>
    public async Task<SoftwareModel> SaveSoftwareAsync(SoftwareModel softwareModel)
    {
        try
        {
            // Adds software to the database.
            await _dbConnection.Software.AddAsync(softwareModel);
            await _dbConnection.SaveChangesAsync();

            return softwareModel;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    /// <summary>
    ///     Updates an existing software record in the database
    /// </summary>
    /// <param name="softwareModel"></param>
    public async Task UpdateSoftwareAsync(SoftwareModel softwareModel)
    {
        try
        {
            // Get the existing software data from the database.
            var existingSoftware = await _dbConnection.Software.FindAsync(softwareModel.SoftwareId);

            // If existing software is not null, update the software data and save changes.
            if (existingSoftware != null)
            {
                existingSoftware.OperatingSystem = softwareModel.OperatingSystem;
                existingSoftware.Version = softwareModel.Version;
                existingSoftware.Manufacturer = softwareModel.Manufacturer;
                existingSoftware.HardwareId = softwareModel.HardwareId;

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