
using PublisherWorker.Services;

namespace PublisherWorker.BackgroundServices;
public class PublisherBackgroundService(PublisherService publisherService) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await publisherService.RunAsync();

            await Task.Delay(10 * 1000, stoppingToken);
        }
    }
}
