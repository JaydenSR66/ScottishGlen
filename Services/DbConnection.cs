using Microsoft.EntityFrameworkCore;
using ScottishGlen.Models;

namespace ScottishGlen.Services;

/// <summary>
///     Entity framework database context for the system.
///     Manages access to the database tables and entity configuration.
/// </summary>
public class DbConnection : DbContext
{
    /// <summary>
    ///     Initialises a new instance of DbConnection class.
    /// </summary>
    /// <param name="options">The config options used to setup the database connection.</param>
    public DbConnection(DbContextOptions<DbConnection> options)
        : base(options)
    {
    }

    // Represents the employee table in the database.
    public DbSet<EmployeeModel> Employee { get; set; }

    // Represents the hardware table in the database.
    public DbSet<HardwareModel> Hardware { get; set; }

    // Represents the software table in the database.
    public DbSet<SoftwareModel> Software { get; set; }

    /// <summary>
    ///     Configures the entity relationships and conversions when the model is created.
    /// </summary>
    /// <param name="modelBuilder"></param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Base class applies by default.
        base.OnModelCreating(modelBuilder);

        // Configuration for department enum storage.
        modelBuilder.Entity<EmployeeModel>().Property(e => e.Department).HasConversion<string>();

        // Configure hardware and employee relationship
        modelBuilder.Entity<HardwareModel>()
            .HasOne<EmployeeModel>()
            .WithMany()
            .HasForeignKey(e => e.EmployeeId)
            .OnDelete(DeleteBehavior.SetNull);

        // Configure software and hardware relationship.
        modelBuilder.Entity<SoftwareModel>()
            .HasOne<HardwareModel>()
            .WithMany()
            .HasForeignKey(s => s.HardwareId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}