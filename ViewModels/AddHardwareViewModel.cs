using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using ScottishGlen.Models;
using ScottishGlen.Services;

namespace ScottishGlen.ViewModels;

/// <summary>
///     Handles the creation of an asset into the database.
/// </summary>
public partial class AddHardwareViewModel : ViewModelBase
{
    private readonly CurrentEmployeeService _currentEmployeeService;
    private readonly EmployeeService _employeeService;
    private readonly HardwareService _hardwareService;
    private readonly SystemInfoService _systemInfoService;

    // Hardware Properties.
    private string _assetTag = string.Empty;

    // Employee Properties.
    private int _currentEmployeeId;
    private ObservableCollection<EmployeeDisplayModel> _employees;
    private string _ipAddress = string.Empty;
    private bool _isItDepartment;

    private string _message = string.Empty;
    private string _model = string.Empty;
    private string _notes = string.Empty;
    private string _processor = string.Empty;
    private DateTimeOffset? _purchaseDate = DateTimeOffset.Now;
    private string _ramGb = string.Empty;
    private EmployeeDisplayModel _selectedEmployee;
    private string _storageGb = string.Empty;
    private string _type = string.Empty;

    /// <summary>
    ///     Initialises a new instance of the AddHardwareViewModel class.
    /// </summary>
    /// <param name="currentEmployeeService">Service that provides info on the current logged in employee.</param>
    /// <param name="systemInfoService">Service for getting hardware system information.</param>
    /// <param name="hardwareService">Service responsible for hardware operations.</param>
    /// <param name="employeeService">Service responsible for employee operations.</param>
    public AddHardwareViewModel(CurrentEmployeeService currentEmployeeService, SystemInfoService systemInfoService,
        HardwareService hardwareService, EmployeeService employeeService)
    {
        _currentEmployeeService = currentEmployeeService;
        _systemInfoService = systemInfoService;
        _hardwareService = hardwareService;
        _employeeService = employeeService;

        // Automatically set the employee ID of the currently logged in employee.
        CurrentEmployeeId = currentEmployeeService.CurrentEmployee?.EmployeeId ?? 0;
        IsItDepartment = currentEmployeeService.CurrentEmployee?.Department == Department.InformationTechnology;

        // Automatically generate the asset tag.
        AssetTag = _systemInfoService.GenerateAssetTag();

        Employees = new ObservableCollection<EmployeeDisplayModel>();

        // Load employees only if the current employee is in the IT department.
        if (IsItDepartment) LoadEmployees();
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
            OnPropertyChanged(); // Tells the interface that the value has changed
        }
    }

    /// <summary>
    ///     Gets whether the current employee is in the IT Department.
    ///     Controls visibility of employee selection dropdown.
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
    ///     Gets and sets the selceted employee from the dropdown.
    ///     If null, defults to the current employee
    /// </summary>
    public EmployeeDisplayModel SelectedEmployee
    {
        get => _selectedEmployee;
        set
        {
            _selectedEmployee = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets the list of all employees for the dropdown.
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
    ///     Gets the employee ID to link for saving the hardware
    /// </summary>
    private int EmployeeToUse => SelectedEmployee?.EmployeeId ?? CurrentEmployeeId;

    /// <summary>
    ///     Gets and sets the asset tag which is generated.
    ///     Automatically updates the user interface when the value is changed.
    /// </summary>
    public string AssetTag
    {
        get => _assetTag;
        private set
        {
            _assetTag = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the model information for the hardware.
    ///     Automatically updates the user interface when the value is changed.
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
    ///     Gets and sets the processor of the hardware.
    ///     Automatically updates the user interface when the value is changed.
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
    ///     Gets and sets the RAM capacity of the hardware in GB.
    ///     Automatically updates the user interface when the value is changed.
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
    ///     Gets and sets the storage capacity of the hardware in GB.
    ///     Automatically updates the user interface when the value is changed.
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
    ///     Gets and sets the IP address assigned to the hardware.
    ///     Automatically updates the user interface when the value is changed.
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
    ///     Gets and sets the type of hardware.
    ///     Automatically updates the user interface when the value is changed.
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
    ///     Gets and sets additional text free notes for hardware.
    ///     Automatically updates the user interface when the value is changed.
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
    ///     Gets and sets the purchase date for the hardware.
    ///     Automatically updates the user interface when the value is changed.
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
    ///     Loads all employees into the dropdown list.
    /// </summary>
    public async void LoadEmployees()
    {
        try
        {
            var employees = await _employeeService.GetAllEmployeesForDisplayAsync();

            Employees.Clear();

            foreach (var employee in employees)
                Employees.Add(new EmployeeDisplayModel(
                    employee.EmployeeId,
                    employee.FirstName,
                    employee.LastName));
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
        try
        {
            Model = _systemInfoService.GetModel();
            Processor = _systemInfoService.GetProcessor();
            RamGb = _systemInfoService.GetRamGb();
            StorageGb = _systemInfoService.GetStorageGb();
            IpAddress = _systemInfoService.GetIpAddress();
            Type = _systemInfoService.GetType();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    /// <summary>
    ///     Saves the current entered hardware information into the database.
    /// </summary>
    [RelayCommand]
    private async Task SaveHardware()
    {
        // Validate that all required hardware data fields are preset.
        if (!ValidateHardware()) return;

        try
        {
            // Create a new hardware entity using the data entered in the form.
            var hardware = new HardwareModel
            {
                EmployeeId = EmployeeToUse,
                Tag = AssetTag,
                Model = Model,
                Processor = Processor,
                RamGb = RamGb,
                StorageGb = StorageGb,
                IpAddress = IpAddress,
                Type = Type,
                Notes = Notes,
                PurchaseDate = PurchaseDate.HasValue ? PurchaseDate.Value.DateTime : DateTime.Now
            };

            // Save the hardware in the database.
            var saveAsset = await _hardwareService.SaveHardwareAsync(hardware);

            // Display success message and navigate back to the asset view. 
            Message = $"({AssetTag}) Saved Successfully!";
            await Task.Delay(1500);
            NavigateToAssets();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            Message = $"({AssetTag}) Failed to save!"; // Display error message on failure.
        }
    }

    /// <summary>
    ///     Validates all required inputs are valid for the asset.
    /// </summary>
    /// <returns>True if validation passes, false if any field is invalid.</returns>
    private bool ValidateHardware()
    {
        if (string.IsNullOrEmpty(AssetTag))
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