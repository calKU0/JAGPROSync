using JAGPROSync.Contracts.Services;
using JAGPROSync.Service.Services;
using JAGPROSync.Service.Settings;
using Microsoft.Extensions.Options;

namespace JAGPROSync.Service
{
    public class Worker(
        ILogger<Worker> logger,
        IServiceProvider serviceProvider,
        IOptions<AppSettings> appSettings,
        IXlApiService xlApiService) : BackgroundService
    {
        private DateTime _lastSync = DateTime.MinValue;
        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation("Worker starting at: {Time}", DateTime.Now);
            xlApiService.Login();
            logger.LogInformation("Logged into XL API.");
            await base.StartAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var interval = TimeSpan.FromMinutes(appSettings.Value.RunIntervalMinutes);

                if (_lastSync.Date >= DateTime.Now.Date)
                {
                    logger.LogInformation("Already synchronized today. Next sync scheduled after: {NextSyncTime}", _lastSync.Add(interval));
                    await Task.Delay(interval, stoppingToken);
                    continue;
                }

                try
                {
                    logger.LogInformation("Worker running at: {Time}", DateTime.Now);
                    using var scope = serviceProvider.CreateScope();
                    var syncService = scope.ServiceProvider.GetRequiredService<SyncService>();

                    await syncService.SyncProducts(stoppingToken);
                    logger.LogInformation("Job executed at: {Time}", DateTime.Now);
                    _lastSync = DateTime.Now;
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Worker execution failed.");
                }
                finally
                {
                    await Task.Delay(interval, stoppingToken);
                }
            }
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation("Worker stopping at: {Time}", DateTime.Now);
            try
            {
                xlApiService.Logout();
                logger.LogInformation("Logged out from XL API.");
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to logout from XL API during service shutdown.");
            }

            await base.StopAsync(cancellationToken);
        }
    }
}
