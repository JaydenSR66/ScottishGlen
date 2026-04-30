using System;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.Sockets;

namespace ScottishGlen.Services;

/// <summary>
///     Service to get all the system hardware and software information about the current machine
/// </summary>
public class SystemInfoService
{
    /// <summary>
    ///     Generates a unique asset tag.
    /// </summary>
    /// <returns>A unique asset tag.</returns>
    public string GenerateAssetTag()
    {
        // Get the current timestamp.
        var timestamp = DateTime.Now.ToString("dd");

        // Generate random 4 number suffix.
        var random = new Random();
        var suffix = random.Next(1, 90);

        // Return and combine the timestamp and suffix.
        return $"SG-{suffix}{timestamp}";
    }

    /// <summary>
    ///     Retrieves the OS manufacturer.
    /// </summary>
    /// <returns>The OS manufacturer or unknown on failure.</returns>
    public string GetManufacturer()
    {
        try
        {
            // Query WMI for operating system information.
            using var searcher = new ManagementObjectSearcher(
                "select * from Win32_OperatingSystem"
            );

            // Query the collection and get the first result.
            var result = searcher.Get().Cast<ManagementObject>().FirstOrDefault();

            if (result?["Manufacturer"] is string manufacturer) return manufacturer; // Return the manufacturer.
        }
        catch (Exception ex)
        {
            // Log any exceptions in the console.
            Console.WriteLine(ex.Message);
            return "Unable to detect";
        }

        return "Unknown"; // Return unknown if manufacturer couldn't be retrieved.
    }

    /// <summary>
    ///     Retrieves the current machine's system name.
    /// </summary>
    /// <returns>The system name or unknown on failure.</returns>
    public string GetSystemName()
    {
        try
        {
            // Get the machine name directly from the Environment.
            return Environment.MachineName;
        }
        catch (Exception ex)
        {
            // Log exception in the console.
            Console.WriteLine(ex.Message);
            return "Unknown"; // Return unknown if system name could not be retrieved.
        }
    }

    /// <summary>
    ///     Retrieves the system model.
    /// </summary>
    /// <returns>Model name or unknown on failure.</returns>
    public string GetModel()
    {
        try
        {
            // Query WMI for computer system information
            using var searcher = new ManagementObjectSearcher("select * from Win32_ComputerSystem");

            // Query the collection and get the first system model.
            var result = searcher.Get().Cast<ManagementObject>().FirstOrDefault();

            if (result?["Model"] is string model) return model.Trim(); // Return the model name
        }
        catch (Exception ex)
        {
            // Log exception in the console.
            Console.WriteLine(ex.Message);
        }

        // Return Unknown if the model couldn't be retrieved.
        return "Unknown";
    }

    /// <summary>
    ///     Retrieves the operating system.
    /// </summary>
    /// <returns>The OS or unknown on failure.</returns>
    public string GetOperatingSystem()
    {
        try
        {
            // Get the current operating system.
            var operatingSystem = Environment.OSVersion;

            // Check that the operating system is Windows.
            if (operatingSystem.Platform == PlatformID.Win32NT)
            {
                var version = operatingSystem.Version;

                if (version.Major == 10 && version.Build >= 22000) return "Windows 11";
                if (version.Major == 10) return "Windows 10";
            }
        }
        catch (Exception ex)
        {
            // Log exceptions in the console.
            Console.WriteLine(ex.Message);
        }

        // Return Unknown if OS cannot be retrieved.
        return "Unknown";
    }

    /// <summary>
    ///     Retrieves the operating system version.
    /// </summary>
    /// <returns>The OS version or unknown on failure.</returns>
    public string GetOperatingSystemVersion()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher("select Version from  Win32_OperatingSystem");

            var result = searcher.Get().Cast<ManagementObject>().FirstOrDefault();
            return result?["Version"].ToString() ?? "Unknown";
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        // Return unknown if OS version cannnot be retrieved. 
        return "Unknown";
    }

    /// <summary>
    ///     Retrieves the processor name.
    /// </summary>
    /// <returns>The processor name or unknown on failure.</returns>
    public string GetProcessor()
    {
        try
        {
            // Query WMI for processor information.
            using var searcher = new ManagementObjectSearcher("select * from Win32_Processor");

            // Query the collection and get the first processor.
            var result = searcher.Get().Cast<ManagementObject>().FirstOrDefault();

            if (result?["Name"] is string processorName)
                // Return the processor name.
                return processorName.Trim();
        }
        catch (Exception ex)
        {
            // Log exceptions to the console.
            Console.WriteLine(ex.Message);
        }

        // Return Unknown if processor name cannot be retrieved.
        return "Unknown";
    }

    /// <summary>
    ///     Retrieves the total computer memory in GB.
    /// </summary>
    /// <returns>The total RAM in GB or unknown on failure.</returns>
    public string GetRamGb()
    {
        try
        {
            // Query WMI for computer system information.
            using var searcher = new ManagementObjectSearcher("select * from Win32_ComputerSystem");

            // Query the collection and get the first result.
            var result = searcher.Get().Cast<ManagementObject>().FirstOrDefault();

            if (result?["TotalPhysicalMemory"] is ulong totalBytes)
            {
                // Convert bytes to gigabytes.
                var ramGb = Math.Round(totalBytes / (1024.0 * 1024.0 * 1024.0), 2);

                // Format the number to always show 2 decimal places.
                return ramGb.ToString("F2");
            }
        }
        catch (Exception ex)
        {
            // Log exceptions in the console.
            Console.WriteLine(ex.Message);
        }

        // Return Unknown if RAM cannot be retrieved.
        return "Unknown";
    }

    /// <summary>
    ///     Retrieves the total storage capacity in GB across all drives.
    /// </summary>
    /// <returns>The total storage in GB or unknown on failure.</returns>
    public string GetStorageGb()
    {
        try
        {
            double totalStorage = 0;

            // Query WMI for all physical disk drives.
            using var searcher = new ManagementObjectSearcher("select * from Win32_DiskDrive");

            // for each physical drive found.
            foreach (var obj in searcher.Get().Cast<ManagementObject>())
                // Extract the size property.
                if (obj["Size"] is ulong size)
                    // Add the drive capacity to the totalStorage.
                    totalStorage += size;

            if (totalStorage > 0)
            {
                // Convert total bytes to gigabytes.
                var storageGb = Math.Round(totalStorage / (1024.0 * 1024.0 * 1024.0), 2);

                // Format to always show 2 decimal places.
                return storageGb.ToString("F2");
            }
        }
        catch (Exception ex)
        {
            // Log any exceptions in the console.
            Console.WriteLine(ex.Message);
        }

        // Return Unknown if storage couldn't be retreieved.
        return "Unknown";
    }

    /// <summary>
    ///     Retrieves the IP address of the machine.
    /// </summary>
    /// <returns>The IP address or unknown on failure.</returns>
    public string GetIpAddress()
    {
        try
        {
            // Get the host entry for this computer.
            var host = Dns.GetHostEntry(Dns.GetHostName());

            // Filter the address list to find the first IPv4 address.
            var ipAddress = host.AddressList.FirstOrDefault(ip =>
                ip.AddressFamily == AddressFamily.InterNetwork
            );

            // Convert the IP address to string format or return unknown if not found.
            return ipAddress?.ToString() ?? "Unknown";
        }
        catch (Exception ex)
        {
            // Log any exceptions to the console.
            Console.WriteLine(ex.Message);
            return "Unknown"; // Return unknown on failure.
        }
    }

    /// <summary>
    ///     Retrieves the system architecture type.
    /// </summary>
    /// <returns>The system type or unknown on failure.</returns>
    public string GetType()
    {
        try
        {
            // Query WMI for computer system information.ww
            using var searcher = new ManagementObjectSearcher("select * from Win32_ComputerSystem");

            // Query the collection and get the first result.
            var result = searcher.Get().Cast<ManagementObject>().FirstOrDefault();

            if (result?["SystemType"] is string systemType) return systemType; // Return the system type.
        }
        catch (Exception ex)
        {
            // Log any exceptions in the console.
            Console.WriteLine(ex.Message);
        }

        return "Unknown"; // Return unknown if fails.
    }
}