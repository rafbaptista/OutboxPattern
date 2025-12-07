using PaymentWorker.Services;

namespace PaymentWorker.BackgroundServices;

public class PaymentBackgroundService(IServiceScopeFactory serviceScopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = serviceScopeFactory.CreateScope();

            var service = scope.ServiceProvider.GetRequiredService<PaymentService>();

            await service.ProcessAsync();

            await Task.Delay(10 * 1000, stoppingToken);
        }
    }
}