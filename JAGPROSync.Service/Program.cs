using JAGPROSync.Contracts.Repositories;
using JAGPROSync.Contracts.Services;
using JAGPROSync.Contracts.Settings;
using JAGPROSync.Infrastructure.Data;
using JAGPROSync.Infrastructure.Logging;
using JAGPROSync.Infrastructure.Repositories;
using JAGPROSync.Infrastructure.Services;
using JAGPROSync.Service;
using JAGPROSync.Service.Constants;
using JAGPROSync.Service.Services;
using JAGPROSync.Service.Settings;
using Serilog;

var host = Host.CreateDefaultBuilder(args)
    .UseWindowsService(options =>
    {
        options.ServiceName = ServiceConstants.ServiceName;
    })
    .UseSerilog((hostContext, _, loggerConfiguration) =>
    {
        loggerConfiguration.ConfigureServiceLogging(hostContext.Configuration, ServiceConstants.ServiceName);
    })
    .ConfigureServices((hostContext, services) =>
    {
        var configuration = hostContext.Configuration;

        // Configuration
        services.Configure<AppSettings>(configuration.GetSection("AppSettings"));
        services.Configure<XlApiSettings>(configuration.GetSection("XlApiSettings"));

        // Database context
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddSingleton<IDbExecutor>(sp => new DapperDbExecutor(connectionString));

        // Repositories
        services.AddScoped<IProductRepository, ProductRepository>();

        // Services
        services.AddSingleton<IXlApiService, XlApiService>();
        services.AddScoped<SyncService>();

        // Background worker
        services.AddHostedService<Worker>();

        // Host options
        services.Configure<HostOptions>(options => options.ShutdownTimeout = TimeSpan.FromSeconds(15));
    })
    .Build();

host.Run();