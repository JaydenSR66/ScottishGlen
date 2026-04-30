using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using ScottishGlen.Models;
using ScottishGlen.Services;

namespace ScottishGlen.ViewModels;

/// <summary>
///     Handles the creation of software into the database.
/// </summary>
public partial class AddSoftwareViewModel : ViewModelBase
{
    private readonly CurrentEmployeeService _currentEmployeeService;
    private readonly HardwareService _hardwareService;
    private readonly SoftwareService _softwareService;
    private readonly SystemInfoService _systemInfoService;

    private int _currentEmployeeId;
    private ObservableCollection<HardwareDisplayModel> _hardwares;
    private bool _isItDeparment;
    private string _manufacturer;
    private string _message;
    private string _operatingSystem;
    private HardwareDisplayModel _selectedHardware;
    private string _version;

    /// <summary>
    ///     Initialises a new instance of the AddSoftwareViewModel class.
    /// </summary>
    /// <param name="currentEmployeeService">Service that provides info on the current logged in employee.</param>
    /// <param name="systemInfoService">Service for getting system information.</param>
    /// <param name="softwareService">Service responsible related for software operations.</param>
    /// <param name="hardwareService">Service responsible related for hardware operations.</param>
    public AddSoftwareViewModel(CurrentEmployeeService currentEmployeeService, SystemInfoService systemInfoService,
        SoftwareService softwareService, HardwareService hardwareService)
    {
        _currentEmployeeService = currentEmployeeService;
        _systemInfoService = systemInfoService;
        _softwareService = softwareService;
        _hardwareService = hardwareService;

        // Automatically set the employee ID of the currently logged in employee.
        CurrentEmployeeId = _currentEmployeeService.CurrentEmployee?.EmployeeId ?? 0;

        // Check if the current logged in employee is in the IT department.
        IsItDepartment = _currentEmployeeService.CurrentEmployee?.Department == Department.InformationTechnology;

        Hardwares = new ObservableCollection<HardwareDisplayModel>();

        // Load hardwares.
        LoadHardware();
    }

    /// <summary>
    ///     Gets the current logged in employee's id.
    /// </summary>
    public int CurrentEmployeeId
    {
        get => _currentEmployeeId;
        private set
        {
            _currentEmployeeId = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets whether the current employee is in the IT Department.
    ///     Controls visibility of all hardware selection in dropdown.
    /// </summary>
    public bool IsItDepartment
    {
        get => _isItDeparment;
        private set
        {
            _isItDeparment = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets the list of all hardware assets for the dropdown.
    /// </summary>
    public ObservableCollection<HardwareDisplayModel> Hardwares
    {
        get => _hardwares;
        private set
        {
            _hardwares = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the selected hardware from the dropdown.
    /// </summary>
    public HardwareDisplayModel SelectedHardware
    {
        get => _selectedHardware;
        set
        {
            _selectedHardware = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the operating system.
    /// </summary>
    public string OperatingSystem
    {
        get => _operatingSystem;
        set
        {
            _operatingSystem = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the version of the machine.
    /// </summary>
    public string Version
    {
        get => _version;
        set
        {
            _version = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and set the OS manufacturer.
    /// </summary>
    public string Manufacturer
    {
        get => _manufacturer;
        set
        {
            _manufacturer = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Displays the success or failure messages to the user.
    /// </summary>
    public string Message
    {
        get => _message;
        set
        {
            _message = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Loads hardware into the dropdown list.
    ///     IT Department can see all the hardware, other employees can only see their own.
    /// </summary>
    private async void LoadHardware()
    {
        try
        {
            // Fetch all hardware records.
            var hardware = await _hardwareService.GetAllHardwareAsync();

            Hardwares.Clear();

            foreach (var hardwareItem in hardware)
                if (IsItDepartment || hardwareItem.EmployeeId == CurrentEmployeeId)
                    Hardwares.Add(hardwareItem);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    /// <summary>
    ///     Loads the system information from the system info service.
    /// </summary>
    [RelayCommand]
    private void LoadSystemInfo()
    {
        OperatingSystem = _systemInfoService.GetOperatingSystem();
        Version = _systemInfoService.GetOperatingSystemVersion();
        Manufacturer = _systemInfoService.GetManufacturer();
    }

    /// <summary>
    ///     Saves the current entered software information into the database.
    /// </summary>
    [RelayCommand]
    private async Task SaveSoftware()
    {
        // Validate that all required software data fields are preset.
        if (!ValidateSoftware()) return;

        try
        {
            // Create a new software object using the data entered in the form.
            var software = new SoftwareModel
            {
                HardwareId = SelectedHardware.HardwareId,
                OperatingSystem = OperatingSystem,
                Version = Version,
                Manufacturer = Manufacturer
            };

            // Save the software in the database.
            await _softwareService.SaveSoftwareAsync(software);

            // Display success message.
            Message = $"Software saved Successfully for {_selectedHardware.DisplayName}!";
            await Task.Delay(1500);
            NavigateToAssets();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            // Display error message on failure.
            Message = "Software Failed to save!";
        }
    }

    /// <summary>
    ///     Validates all required inputs are valid for the asset.
    /// </summary>
    /// <returns>True if validation passes, false if any field is invalid.</returns>
    private bool ValidateSoftware()
    {
        if (SelectedHardware == null)
        {
            Message = "Select a hardware";
            return false;
        }

        if (string.IsNullOrEmpty(OperatingSystem))
        {
            Message = "Operating system is required!";
            return false;
        }

        if (string.IsNullOrEmpty(Version))
        {
            Message = "Version is required!";
            return false;
        }

        if (string.IsNullOrEmpty(Manufacturer))
        {
            Message = "Manufacturer is required!";
            return false;
        }

        return true; // Return true if validation passes.
    }

    /// <summary>
    ///     Navigates to the asset view.
    /// </summary>
    [RelayCommand]
    private void NavigateToAssets()
    {
        var mainWindow = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();
        mainWindow?.NavigateToAssets();
    }
}