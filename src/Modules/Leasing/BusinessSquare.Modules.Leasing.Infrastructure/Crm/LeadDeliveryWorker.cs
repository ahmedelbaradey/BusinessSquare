using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Crm;

/// <summary>Runs the delivery every few seconds for as long as the server is up.</summary>
internal sealed class LeadDeliveryWorker(LeadDeliveryRun run, IOptions<CrmOptions> options, ILogger<LeadDeliveryWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (options.Value.CheckEverySeconds <= 0) return;
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(options.Value.CheckEverySeconds));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await run.RunAsync(stoppingToken);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                logger.LogError(e, "Sending requests to the CRM failed; the next run tries again");
            }
        }
    }
}
