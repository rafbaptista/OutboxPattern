using Amazon;
using Amazon.Extensions.NETCore.Setup;
using Amazon.SQS;
using PublisherWorker.BackgroundServices;
using PublisherWorker.Data;
using PublisherWorker.Providers;
using PublisherWorker.Repositories;
using PublisherWorker.Services;

namespace PublisherWorker
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);
            builder.Services.AddHostedService<PublisherBackgroundService>();

            builder.Services.AddTransient<OutboxRepository>();
            builder.Services.AddTransient<PublisherService>();
            builder.Services.AddTransient<QueueProvider>();
            builder.Services.AddTransient<MySqlConnectionProvider>();

            var awsOptions = builder.Configuration.GetAWSOptions();
            builder.Services.AddDefaultAWSOptions(awsOptions);

            var client = new AmazonSQSClient(new AmazonSQSConfig
            {
                ServiceURL = "http://localhost:4566"
            });
            builder.Services.AddSingleton<IAmazonSQS>(client);

            var host = builder.Build();
            host.Run();
        }
    }
}