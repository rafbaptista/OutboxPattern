## About

This repository contains a sample implementation of the Outbox Pattern, whose goal is to publish events reliably and atomically, preventing data inconsistency and ensuring that the message is delivered to consumers at least once.

The implementation consists of three projects: `OrderAPI`, `PublisherService`, and `PaymentService`.

![Image](assets/OutboxPattern.png)

The `OrderAPI` is an API responsible for receiving orders and persisting them in the database.

The `PublisherService` is the service responsible for monitoring the Outbox table and publishing the received records to a queue.

The `PaymentService` is the service that simulates payment processing. It polls the queue and processes the messages with idempotency support.

## Installation and Usage

Make sure you have .NET 8 and Docker installed on your machine.

```bash
git clone https://github.com/rafbaptista/OutboxPattern.git
docker compose -f infra/docker-compose.yml up -d && infra/init.sh
```

This will create all the necessary infrastructure, which includes the MySQL database with the required tables, an SQS queue on LocalStack, and the initialization of the three services needed for the solution to function.

## Example

Purchase a product sending an HTTP request to the `OrderAPI`.

```bash
curl -X POST "http://localhost:8080/orders" \
-H "Content-Type: application/json" \
-d '{"description":"Monitor Gamer Curvo Husky Boreal 27","price":769.9,"status":"Created","addressId":1,"buyerId":"99c206a5-4289-447d-9baf-bd58d2eaf3f4","sellerId":"b98041ae-96fc-4f38-b9f1-ff6a5720cd07"}' 
```

Now go to Adminer (http://localhost:8081) and inspect the Orders and Outbox tables.

![Image](assets/OrderCreated.png)

You should be able to see the created order and the outbox record with the `Pending` status. This means it has not been processed yet by the `PublisherService`.

Wait a few seconds for the record to be processed, and check the Outbox table again. The status of the Outbox record should now be `Success`.

![Image](assets/OutboxSucess.PNG)

This means the record was successfully processed and published to the SQS payments queue.

After a few more seconds, the event will be processed by the `PaymentService`, which will simulate the payment for this order and persist the data in the OrderPayments and ProcessedPayments tables.

![Image](assets/OrderPaymentProcessed.PNG)

Since the Outbox Pattern may deliver messages more than once, the `PaymentService` includes idempotency to prevent processing the payment multiple times.

To simulate a duplicate record, you can retrieve the generated Outbox Id and manually publish an event to the SQS Payments queue:

```bash
OUTBOX_ID="1eb7388c-9218-469b-9b13-f1a2018050c1"
aws sqs send-message \
    --endpoint-url http://localhost:4566 \
    --queue-url http://sqs.sa-east-1.localhost.localstack.cloud:4566/000000000000/order-events \
    --message-body "{\"Id\":\"${OUTBOX_ID}\",\"CreatedAt\":\"2025-12-06T17:43:39.421\",\"ProcessedAt\":null,\"EventType\":\"OrderCreated\",\"Status\":\"Pending\",\"Content\":\"{\\\"Id\\\": \\\"7814e93a-7b36-42f5-985b-f1a4437e5fad\\\", \\\"Price\\\": 769.9, \\\"Status\\\": \\\"Created\\\", \\\"BuyerId\\\": \\\"99c206a5-4289-447d-9baf-bd58d2eaf3f4\\\", \\\"SellerId\\\": \\\"b98041ae-96fc-4f38-b9f1-ff6a5720cd07\\\", \\\"AddressId\\\": 1, \\\"CreatedAt\\\": \\\"2025-12-06T17:43:39.016538-03:00\\\", \\\"Description\\\": \\\"Monitor Gamer Curvo Husky Boreal 27\\\"}\",\"AggregateId\":\"7814e93a-7b36-42f5-985b-f1a4437e5fad\",\"AggregateType\":\"Order\"}"
```

To validate that the payment was not processed a second time, you can check the `PaymentService` logs or simply query the OrderPayments table again to confirm that no new payment was inserted for that order.

![Image](assets/Idempotency.PNG)