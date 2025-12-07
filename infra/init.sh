#!/bin/bash

export AWS_ACCESS_KEY_ID="test"
export AWS_SECRET_ACCESS_KEY="test"
export AWS_DEFAULT_REGION="sa-east-1"

awslocal() {
  aws --endpoint-url=http://localhost:4566 "$@"
}

sleep 20

echo "Criando fila SQS"
awslocal sqs create-queue --queue-name order-events
echo "Fila criada com sucesso"

echo "Finalizando serviços em execução"
taskkill //IM dotnet.exe //F

echo "Iniciando API de Ordens"
dotnet publish src/orders/src/OrderAPI/OrderWebAPI.csproj -c Release -o order-web-api
dotnet order-web-api/OrderWebAPI.dll --urls "http://0.0.0.0:8080" &
echo "API de Ordens iniciada com sucesso"

echo "Iniciando Worker Outbox"
dotnet publish src/publisher/src/PublisherWorker/PublisherWorker.csproj -c Release -o publisher-worker
dotnet publisher-worker/PublisherWorker.dll &
echo "Worker Outbox iniciado com sucesso"

echo "Iniciando Worker Pagamentos"
dotnet publish src/payment/src/PaymentWorker/PaymentWorker.csproj -c Release -o payment-worker
dotnet payment-worker/PaymentWorker.dll &
echo "Worker Pagamentos iniciado com sucesso"


# rm -f -r order-web-api publisher-worker payment-worker