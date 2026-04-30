    # region Imports
    using Avalonia;
    using System;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Avalonia.Controls.ApplicationLifetimes;
    using Microsoft.Extensions.DependencyInjection.Extensions;
    using ScottishGlen.Services;
    using ScottishGlen.ViewModels;
    # endregion

    namespace ScottishGlen;

    sealed class Program
    {
        // Initialization code. Don't use any Avalonia, third-party APIs or any
        // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
        // yet and stuff might break.
        public static IServiceProvider? ServiceProvider { get; private set; }
        public static IClassicDesktopStyleApplicationLifetime? Desktop { get; internal set; }
        
        [STAThread]
        public static void Main(string[] args)
        {
            // Load config from appsettings.json
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();
            
            // Get the connection string called "MySql"
            var conn = config.GetConnectionString("MySql");
            
            // Create dependency injection
            var services = new ServiceCollection();
            
            // Register database service
            services.AddDbContext<DbConnection>(options => 
                options.UseMySql(conn, ServerVersion.AutoDetect(conn)));
            
            // Register services
            services.AddTransient<AuthenticationService>();
            services.AddSingleton<CurrentEmployeeService>();
            services.AddSingleton<SystemInfoService>();
            services.AddSingleton<HardwareService>();
            services.AddSingleton<SoftwareService>();
            services.AddSingleton<EmployeeService>();
            services.AddSingleton<AssetService>();
            services.AddSingleton<VulnerabilityService>();
            
            // Register viewModels
            services.AddTransient<LoginViewModel>();
            services.AddSingleton<MainWindowViewModel>();
            services.AddTransient<RegisterViewModel>();
            services.AddTransient<DashboardViewModel>();
            services.AddTransient<AddHardwareViewModel>();
            services.AddTransient<AddSoftwareViewModel>();
            services.AddTransient<AssetsViewModel>();
            services.AddTransient<EditAssetViewModel>();
            services.AddTransient<EmployeesViewModel>();
            services.AddTransient<AddEmployeeViewModel>();
            services.AddTransient<EditEmployeeViewModel>();
            services.AddTransient<VulnerabilityCheckViewModel>();
            
            services.AddSingleton<IConfiguration>(config);
            
            // Build the service
            ServiceProvider = services.BuildServiceProvider(); 
            
            // Tests the database connection
            using var db = ServiceProvider.GetRequiredService<DbConnection>();
            Console.WriteLine(db.Database.CanConnect() ? "Database Connected" : "Database Not Connected");
            
            BuildAvaloniaApp()
                .StartWithClassicDesktopLifetime(args);
        }

        // Avalonia configuration, don't remove; also used by visual designer.
        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .WithInterFont()
                .LogToTrace();
    }