using Amazon;
using Amazon.SQS;
using Amazon.SQS.Model;
using System.Net;

namespace PaymentWorker.Providers;
public class QueueProvider(IAmazonSQS queueClient)
{
    private const string _queueUrl = "http://sqs.sa-east-1.localhost.localstack.cloud:4566/000000000000/order-events";
    public async Task<IEnumerable<Message>> GetMessagesAsync()
    {
        var request = new ReceiveMessageRequest { QueueUrl = _queueUrl };

        var response = await queueClient.ReceiveMessageAsync(request);
        
        return response.Messages ?? Enumerable.Empty<Message>();
    }

    public async Task<bool> DeleteMessageAsync(Message message)
    {
        var request = new DeleteMessageRequest
        {
            QueueUrl = _queueUrl,
            ReceiptHandle = message.ReceiptHandle
        };

        var response = await queueClient.DeleteMessageAsync(request);

        return response.HttpStatusCode == HttpStatusCode.OK;
    }

}