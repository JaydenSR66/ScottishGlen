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
///     Handles the display and management of assets (hardware and software).
/// </summary>
public partial class AssetsViewModel : ViewModelBase
{
    private readonly AssetService _assetService;
    private readonly CurrentEmployeeService _currentEmployeeService;
    private readonly IServiceProvider _serviceProvider;
    private readonly VulnerabilityService _vulnerabilityService;

    private ObservableCollection<AssetDisplayModel> _asssets;
    private int _currentEmployeeId;
    private ObservableCollection<AssetDisplayModel> _filteredAssets;
    private int _hardwareCount;
    private int _inUseCount;

    private bool _isItDepartment;
    private string _message;
    private string _searchText;
    private AssetDisplayModel _selectedAsset;
    private int _softwareCount;
    private int _totalAssets;
    private int _unassignedCount;

    public AssetsViewModel(AssetService assetService, CurrentEmployeeService currentEmployeeService,
        IServiceProvider serviceProvider, VulnerabilityService vulnerabilityService)
    {
        _assetService = assetService;
        _currentEmployeeService = currentEmployeeService;
        _serviceProvider = serviceProvider;
        _vulnerabilityService = vulnerabilityService;

        // Automatically set the employee ID of the currently logged in employee.
        CurrentEmployeeId = _currentEmployeeService.CurrentEmployee?.EmployeeId ?? 0;

        // Check if the current logged in employee is in the IT department.
        IsItDepartment = _currentEmployeeService.CurrentEmployee?.Department == Department.InformationTechnology;

        Assets = new ObservableCollection<AssetDisplayModel>();
        FilteredAssets = new ObservableCollection<AssetDisplayModel>();

        LoadAssets();
    }

    /// <summary>
    ///     Gets whether the current employee is in the IT department.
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
    ///     Gets the collectin of assets for display.
    /// </summary>
    public ObservableCollection<AssetDisplayModel> Assets
    {
        get => _asssets;
        private set
        {
            _asssets = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets the collection of filtered assets for display.
    /// </summary>
    public ObservableCollection<AssetDisplayModel> FilteredAssets
    {
        get => _filteredAssets;
        private set
        {
            _filteredAssets = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets and sets the selected asset.
    /// </summary>
    public AssetDisplayModel SelectedAsset
    {
        get => _selectedAsset;
        private set
        {
            _selectedAsset = value;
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
    ///     Gets and sets the search text for filtering assets.
    /// </summary>
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (_searchText != value)
            {
                _searchText = value;
                OnPropertyChanged();
                FilterAssets();
            }
        }
    }

    /// <summary>
    ///     Gets the total number of assets
    /// </summary>
    public int TotalAssets
    {
        get => _totalAssets;
        private set
        {
            _totalAssets = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets the total number of hardware devices.
    ///     Will also be the same as total, this is pointless but looks good in design.
    /// </summary>
    public int HardwareCount
    {
        get => _hardwareCount;
        private set
        {
            _hardwareCount = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets the total hardware devices with software installed.
    /// </summary>
    public int SoftwareCount
    {
        get => _softwareCount;
        private set
        {
            _softwareCount = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets the total of assets that are actively in use.
    /// </summary>
    public int InUseCount
    {
        get => _inUseCount;
        private set
        {
            _inUseCount = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Gets the total amount of assets that are currently unassigned.
    /// </summary>
    public int UnassignedCount
    {
        get => _unassignedCount;
        private set
        {
            _unassignedCount = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Loads assets based on the employee's department.
    ///     IT see all assets, other emplooyees ony see their own assets.
    /// </summary>
    private async void LoadAssets()
    {
        try
        {
            Assets.Clear();
            FilteredAssets.Clear();

            var assets = IsItDepartment
                ? await _assetService.GetAllAssetsAsync()
                : await _assetService.GetAssetsByEmployeeAsync(CurrentEmployeeId);

            foreach (var asset in assets) Assets.Add(asset);

            foreach (var asset in Assets) FilteredAssets.Add(asset);
            CalculateStats();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    /// <summary>
    ///     Calculate stats for the dashboard cards.
    /// </summary>
    private void CalculateStats()
    {
        // Count hardware devices.
        HardwareCount = Assets.Select(a => a.HardwareId).Distinct().Count();

        // Count assets with software installed.
        SoftwareCount = Assets.Count(a => a.SoftwareId != null);

        // Total assets (asset cannot exist without hardware).
        TotalAssets = HardwareCount;

        // In use has an employee assigned.
        InUseCount = Assets.Count(a => a.EmployeeId.HasValue && a.EmployeeId.Value > 0 && a.SoftwareId.HasValue);

        // Unassigned asset does not have an employee.
        UnassignedCount =
            Assets.Count(a => !a.EmployeeId.HasValue || a.EmployeeId.Value == 0 || !a.SoftwareId.HasValue);
    }

    /// <summary>
    ///     Filters the asset collection from the SearchText.
    ///     Updates the FilterAssets collection.
    /// </summary>
    private void FilterAssets()
    {
        FilteredAssets.Clear();

        if (string.IsNullOrEmpty(SearchText))
        {
            foreach (var asset in Assets) FilteredAssets.Add(asset);
        }
        else
        {
            // Convert search text to lowercase.
            var searchLower = SearchText.ToLower();

            var filtered = Assets.Where(a =>
                (a.StatusText?.ToLower().Contains(searchLower) ?? false) ||
                (a.Tag?.ToLower().Contains(searchLower) ?? false) ||
                (a.Model?.ToLower().Contains(searchLower) ?? false) ||
                (a.Processor?.ToLower().Contains(searchLower) ?? false) ||
                (a.IpAddress?.ToLower().Contains(searchLower) ?? false) ||
                (a.OperatingSystem?.ToLower().Contains(searchLower) ?? false) ||
                (a.EmployeeName?.ToLower().Contains(searchLower) ?? false)
            );

            foreach (var asset in filtered) FilteredAssets.Add(asset);
        }
    }

    /// <summary>
    ///     Navigates to the add hardware view.
    /// </summary>
    [RelayCommand]
    private void NavigateToAddHardware()
    {
        var mainWindow = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();
        mainWindow?.NavigateToAddHardware();
    }

    /// <summary>
    ///     Navigates to the add software view.
    /// </summary>
    [RelayCommand]
    private void NavigateToAddSoftware()
    {
        var mainWindow = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();
        mainWindow?.NavigateToAddSoftware();
    }

    [RelayCommand]
    private void NavigateToDashboard()
    {
        var mainWindow = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();
        mainWindow?.NavigateToDashboard();
    }

    /// <summary>
    ///     Navigate to the edit the selected asset.
    /// </summary>
    /// <param name="asset">asset to edit.</param>
    [RelayCommand]
    private void EditAsset(AssetDisplayModel asset)
    {
        if (asset == null) return;

        var mainWindow = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();
        mainWindow?.NavigateToEditAsset(asset);
    }

    /// <summary>
    ///     Deletes an asset from the database.
    /// </summary>
    /// <param name="asset">Asset to be deleted.</param>
    [RelayCommand]
    private async Task DeleteAsset(AssetDisplayModel asset)
    {
        try
        {
            if (asset == null) return;

            await _assetService.DeleteAssetAsync(asset.HardwareId);

            Assets.Remove(asset);
            FilteredAssets.Remove(asset);

            Message = $"Asset {asset.Model} ({asset.Tag}) deleted successfully!";

            CalculateStats();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            Message = $"Asset {asset.Model} ({asset.Tag}) could not be deleted!";
            throw;
        }
    }
    
    /// <summary>
    ///Navigates to the vulnerability check display.
    /// </summary>
    /// <param name="asset"></param>
    [RelayCommand]
    private void CheckVulnerability(AssetDisplayModel asset)
    {
        if (asset == null) return;

        var mainWindow = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();
        mainWindow?.NavigateToVulnerability(asset);
    }
}