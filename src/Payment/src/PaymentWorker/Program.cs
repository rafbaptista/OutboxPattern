using Amazon.SQS;
using PaymentWorker.BackgroundServices;
using PaymentWorker.Data;
using PaymentWorker.Providers;
using PaymentWorker.Repositories;
using PaymentWorker.Services;

namespace PaymentWorker;
public static class Program
{
    public static void Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        builder.Services.AddHostedService<PaymentBackgroundService>();
        RegisterServices(builder.Services);

        var host = builder.Build();
        host.Run();
    }

    private static void RegisterServices(IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<MySqlConnectionProvider>();
        serviceCollection.AddScoped<UnitOfWork>();
        serviceCollection.AddAWSService<IAmazonSQS>();
        serviceCollection.AddSingleton<IAmazonSQS>(new AmazonSQSClient(new AmazonSQSConfig
        {
            ServiceURL = "http://localhost:4566"
        }));
        serviceCollection.AddSingleton<QueueProvider>();
        serviceCollection.AddTransient<HistoryRepository>();
        serviceCollection.AddTransient<OrderPaymentsRepository>();
        serviceCollection.AddScoped<PaymentService>();
    }
}