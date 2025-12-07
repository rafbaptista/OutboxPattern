DROP TABLE IF EXISTS Orders;
DROP TABLE IF EXISTS Outbox;

CREATE TABLE Orders (
    Id CHAR(36) PRIMARY KEY,
    Description VARCHAR(500),
    Price DECIMAL(10, 2),
    Status VARCHAR(20),
    AddressId INT,
    BuyerId CHAR(36),
    SellerId CHAR(36),
	CreatedAt DATETIME(3)
);

CREATE TABLE Outbox (
    Id CHAR(36) PRIMARY KEY,
    CreatedAt DATETIME(3),
    ProcessedAt DATETIME(3) NULL,
    EventType VARCHAR(100),
    Status VARCHAR(20),
    Content JSON, 
    AggregateId VARCHAR(36),
    AggregateType VARCHAR(50)
);

CREATE TABLE OrderPayments (
    Id CHAR(36) PRIMARY KEY,
	OrderId CHAR(36),
    PaymentType VARCHAR(100),
	Status VARCHAR(20),
	CreatedAt DATETIME(3)
);

CREATE TABLE ProcessedPayments (
    Id CHAR(36) PRIMARY KEY,
	OrderId CHAR(36),
	OutboxId CHAR(36),
	CreatedAt DATETIME(3)
);

ALTER TABLE ProcessedPayments
ADD CONSTRAINT FK_ProcessedPayments_Orders
FOREIGN KEY (OrderId) REFERENCES Orders(Id);

ALTER TABLE ProcessedPayments
ADD CONSTRAINT FK_ProcessedPayments_Outbox
FOREIGN KEY (OutboxId) REFERENCES Outbox(Id);