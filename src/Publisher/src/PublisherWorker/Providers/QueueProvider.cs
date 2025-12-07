using Amazon.SQS;
using Amazon.SQS.Model;
using System.Net;

namespace PublisherWorker.Providers;
public class QueueProvider(IAmazonSQS queueClient)
{
    private const string _queueUrl = "http://sqs.sa-east-1.localhost.localstack.cloud:4566/000000000000/order-events";
    public async Task<bool> Publish(string content)
    {
        var request = new SendMessageRequest
        {
            QueueUrl = _queueUrl,
            MessageBody = content            
        };
        var response = await queueClient.SendMessageAsync(request);
        return response.HttpStatusCode == HttpStatusCode.OK;
    }
}