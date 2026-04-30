using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using ScottishGlen.Models;
using ScottishGlen.Services;

namespace ScottishGlen.ViewModels;

/// <summary>
///     Handles editing an existing asset (hardware and software).
/// </summary>
public partial class EditAssetViewModel : ViewModelBase
{
    private readonly CurrentEmployeeService _currentEmployeeService;
    private readonly EmployeeService _employeeService;
    private readonly HardwareService _hardwareService;
    private readonly IServiceProvider _serviceProvider;
    private readonly SoftwareService _softwareService;
    private readonly SystemInfoService _systemInfoService;
    private ObservableCollection<EmployeeDisplayModel> _employees;

    // Hardware Properties.
    private int _hardwareId;
    private string _ipAddress;

    // Employee Properties.
    private bool _isItDepartment;
    private string _manufacturer;

    private string _message;
    private string _model;
    private string _notes;
    private string _operatingSystem;
    private int _originalEmployeeId;
    private string _processor;
    private DateTimeOffset? _purchaseDate;
    private string _ramGb;
    private EmployeeDisplayModel _selectedEmployee;
    private int _selectedEmployeeId;

    // Software Properties.
    private int? _softwareId;
    private string _storageGb;
    private string _Tag;
    private string _type;
    private string _version;

    /// <summary>
    ///     Initialises a new instance of the EditAssetView class.
    /// </summary>
    /// <param name="hardwareService">Hardware service responsible for hardware operations.</param>
    /// <param name="softwareService">Software service responsible for software operations.</param>
    /// <param name="employeeService">Employee service responsible for employee operations.</param>
    /// <param name="currentEmployeeService">Service that provides info on the current employee logged in.</param>
    /// <param name="serviceProvider">Dependency injection service provider used to navigate to new view models.</param>
    /// <param name="systemInfoService">Service for getting system information.</param>
    public EditAssetViewModel(HardwareService hardwareService, SoftwareService softwareService,
        EmployeeService employeeService, CurrentEmployeeService currentEmployeeService,
        IServiceProvider serviceProvider, SystemInfoService systemInfoService)
    {
        _hardwareService = hardwareService;
        _softwareService = softwareService;
        _employeeService = employeeService;
        _currentEmployeeService = currentEmployeeService;
        _serviceProvider = serviceProvider;
        _systemInfoService = systemInfoService;

        Employees = new ObservableCollection<EmployeeDisplayModel>();

        // Check if the current logged in employee is in the IT department.
        IsItDepartment = _currentEmployeeService?.CurrentEmployee?.Department == Department.InformationTechnology;

        // Set defaut purchase date.
        PurchaseDate = DateTime.Now;
    }

    /// <summary>
    ///     Gets whether the current user is in the IT department.
    /// </summary>
    public bool IsItDepartment
    {
        get => _isItDepartment;
        private set
        {
            _isItDepartment = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the selected employee.
    /// </summary>
    public EmployeeDisplayModel SelectedEmployee
    {
        get => _selectedEmployee;
        set
        {
            _selectedEmployee = value;
            OnPropertyChanged();

            SelectedEmployeeId = value?.EmployeeId ?? 0;
        }
    }

    /// <summary>
    ///     Gets and sets the selected employee ID.
    /// </summary>
    public int SelectedEmployeeId
    {
        get => _selectedEmployeeId;
        set
        {
            _selectedEmployeeId = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the original employee ID.
    /// </summary>
    public int OriginalEmployeeId
    {
        get => _originalEmployeeId;
        set
        {
            _originalEmployeeId = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets the list of employees for assignment.
    /// </summary>
    public ObservableCollection<EmployeeDisplayModel> Employees
    {
        get => _employees;
        private set
        {
            _employees = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets the hardware ID of the asset to be edited.
    /// </summary>
    public int HardwareId
    {
        get => _hardwareId;
        private set
        {
            _hardwareId = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the asset tag.
    /// </summary>
    public string Tag
    {
        get => _Tag;
        set
        {
            _Tag = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the hardware model.
    /// </summary>
    public string Model
    {
        get => _model;
        set
        {
            _model = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the processor.
    /// </summary>
    public string Processor
    {
        get => _processor;
        set
        {
            _processor = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the RAM in GB.
    /// </summary>
    public string RamGb
    {
        get => _ramGb;
        set
        {
            _ramGb = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the storge in GB.
    /// </summary>
    public string StorageGb
    {
        get => _storageGb;
        set
        {
            _storageGb = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the IP address.
    /// </summary>
    public string IpAddress
    {
        get => _ipAddress;
        set
        {
            _ipAddress = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the hardware type.
    /// </summary>
    public string Type
    {
        get => _type;
        set
        {
            _type = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the notes.
    /// </summary>
    public string Notes
    {
        get => _notes;
        set
        {
            _notes = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the purchase date
    /// </summary>
    public DateTimeOffset? PurchaseDate
    {
        get => _purchaseDate;
        set
        {
            _purchaseDate = value;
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
    ///     Gets and sets the OS version.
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
    ///     Gets and sets the OS manufacturer.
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
    ///     Gets whether this asset has software installed.
    /// </summary>
    public bool HasSoftware => _softwareId.HasValue;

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
    ///     Loads the asset data for editing.
    /// </summary>
    /// <param name="asset">The asset display model.</param>
    public async Task LoadAsset(AssetDisplayModel asset)
    {
        try
        {
            if (asset == null) return;

            await LoadEmployees();

            // Hardware Data.
            HardwareId = asset.HardwareId;
            Tag = asset.Tag;
            Model = asset.Model;
            Processor = asset.Processor;
            RamGb = asset.RamGb;
            StorageGb = asset.StorageGb;
            IpAddress = asset.IpAddress;
            Type = asset.Type;
            Notes = asset.Notes;
            PurchaseDate = asset.PurchaseDate;

            // Software Data.
            _softwareId = asset.SoftwareId;
            OperatingSystem = asset.OperatingSystem ?? string.Empty;
            Version = asset.Version ?? string.Empty;
            Manufacturer = asset.Manufacturer ?? string.Empty;

            // Update software status. 
            OnPropertyChanged(nameof(HasSoftware));

            // Employee Assignment.
            OriginalEmployeeId = asset.EmployeeId ?? 0;

            // Display the current assigned employee's name.
            if (asset.EmployeeId.HasValue && asset.EmployeeId.Value > 0)
            {
                SelectedEmployeeId = asset.EmployeeId.Value;
                SelectedEmployee = Employees.FirstOrDefault(e => e.EmployeeId == asset.EmployeeId.Value);
            }
            else
            {
                // Set to unassigned option.
                SelectedEmployeeId = 0;
                SelectedEmployee = Employees.FirstOrDefault(e => e.EmployeeId == 0);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            Message = "Error loading asset data."; // Display failure message
            throw;
        }
    }

    /// <summary>
    ///     Loads all employees for the dropdown.
    /// </summary>
    private async Task LoadEmployees()
    {
        try
        {
            Employees.Clear();

            // Add unassigned option.
            Employees.Add(new EmployeeDisplayModel(0, "Unassigned", ""));

            if (IsItDepartment)
            {
                // IT sees all employees.
                var employees = await _employeeService.GetAllEmployeesForDisplayAsync();
                foreach (var employee in employees)
                    Employees.Add(new EmployeeDisplayModel(
                        employee.EmployeeId,
                        employee.FirstName,
                        employee.LastName
                    ));
            }
            else
            {
                var currentEmployee = _currentEmployeeService.CurrentEmployee;

                if (currentEmployee != null)
                    Employees.Add(new EmployeeDisplayModel(
                        currentEmployee.EmployeeId,
                        currentEmployee.FirstName,
                        currentEmployee.LastName
                    ));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    /// <summary>
    ///     Loads the OS system information from the system info service.
    /// </summary>
    [RelayCommand]
    private void LoadSoftwareInfo()
    {
        OperatingSystem = _systemInfoService.GetOperatingSystem();
        Version = _systemInfoService.GetOperatingSystemVersion();
        Manufacturer = _systemInfoService.GetManufacturer();
    }

    [RelayCommand]
    private async Task SaveAsset()
    {
        try
        {
            if (!ValidateInput()) return;

            // Create a new hardware entity using the information provided in the form.
            var hardware = new HardwareModel
            {
                HardwareId = HardwareId,
                Tag = Tag,
                Model = Model,
                Processor = Processor,
                RamGb = RamGb,
                StorageGb = StorageGb,
                IpAddress = IpAddress,
                Type = Type,
                Notes = Notes,
                PurchaseDate = PurchaseDate.HasValue ? PurchaseDate.Value.DateTime : DateTime.Now,
                LastEdited = DateTime.Now,
                EmployeeId = SelectedEmployeeId > 0 ? SelectedEmployeeId : null
            };

            await _hardwareService.UpdateHardwareAsync(hardware);

            // If operating system is not null.
            if (!string.IsNullOrEmpty(OperatingSystem))
            {
                // If software ID has a value create a new software entity, call UpdateSoftwareAsync.
                if (_softwareId.HasValue)
                {
                    var software = new SoftwareModel
                    {
                        SoftwareId = _softwareId.Value,
                        OperatingSystem = OperatingSystem,
                        Version = Version,
                        Manufacturer = Manufacturer,
                        HardwareId = HardwareId
                    };

                    await _softwareService.UpdateSoftwareAsync(software);
                }
                else
                {
                    // If software ID does not have a value create a new software entity and call SaveSoftwareAsync instead.
                    var software = new SoftwareModel
                    {
                        OperatingSystem = OperatingSystem,
                        Version = Version,
                        Manufacturer = Manufacturer,
                        HardwareId = HardwareId
                    };

                    await _softwareService.SaveSoftwareAsync(software);
                }
            }

            Message = $"Asset {Model} ({Tag}) successfully updated!"; // Display success message.
            await Task.Delay(1500);
            NavigateToAssets();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            Message = $"Failed to update {Model} ({Tag})!";
            throw;
        }
    }

    /// <summary>
    ///     Validates all required inputs are valid for the asset.
    /// </summary>
    /// <returns>True if validation passes, false if any field is invalid.</returns>
    private bool ValidateInput()
    {
        if (string.IsNullOrEmpty(Tag))
        {
            Message = "Asset Tag is required!";
            return false;
        }

        if (string.IsNullOrEmpty(Model))
        {
            Message = "Hardware Model is required!";
            return false;
        }

        if (string.IsNullOrEmpty(Processor))
        {
            Message = "Hardware Processor is required!";
            return false;
        }

        if (string.IsNullOrEmpty(RamGb))
        {
            Message = "Hardware Ram is required!";
            return false;
        }

        if (string.IsNullOrEmpty(StorageGb))
        {
            Message = "Harware Storage is required!";
            return false;
        }

        if (string.IsNullOrEmpty(IpAddress))
        {
            Message = "Hardware Ip Address is required!";
            return false;
        }

        if (string.IsNullOrEmpty(Type))
        {
            Message = "Hardware Type is required!";
            return false;
        }

        if (PurchaseDate == null || !PurchaseDate.HasValue)
        {
            Message = "Hardware Purchase Date is required!";
            return false;
        }

        if (PurchaseDate.Value > DateTimeOffset.Now)
        {
            Message = "Purchase date cannot be in the future!";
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
    ///     Return button to navigate back to the asset view.
    /// </summary>
    [RelayCommand]
    private void Return()
    {
        NavigateToAssets();
    }

    /// <summary>
    ///     Navigate back to the assets view.
    /// </summary>
    private void NavigateToAssets()
    {
        var mainWindw = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();
        mainWindw?.NavigateToAssets();
    }
}