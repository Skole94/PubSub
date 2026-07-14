# PublishSubscribe

PublishSubscribe is a small .NET console application that demonstrates the
Publish/Subscribe pattern with a thread-safe, in-memory message broker. It reads
text, transforms it to uppercase, publishes an immutable `TextMessage`, and shows
the results returned by multiple independent subscribers.

## Features

- Generic, type-safe broker and subscriber contracts
- Asynchronous delivery to multiple subscribers
- Thread-safe subscription management
- Subscriber failure isolation
- Immutable messages with unique IDs
- Independently testable components
- Extensible message, publisher, subscriber, and transformation types

## Requirements

- .NET 10 SDK

## Architecture

```text
Console input
    |
    v
MessagePublishingService
    |
    v
UppercaseTextTransformer
    |
    v
TextMessage
    |
    v
InMemoryMessageBroker<TextMessage>
    |
    +--> DisplaySubscriber
    +--> AuditSubscriber
    +--> StatisticsSubscriber
```

`InMemoryMessageBroker<TextMessage>` accepts only subscribers implementing
`ISubscriber<TextMessage>`. This supplies compile-time message-type safety while
keeping publishers and subscribers loosely coupled.

## Project structure

```text
PublishSubscribe.sln
src/
|-- PublishSubscribe.Core/
|   |-- Abstractions/
|   |-- Brokers/
|   |-- Models/
|   |-- Services/
|   |-- Subscribers/
|   `-- Transformations/
`-- PublishSubscribe.Console/
tests/
`-- PublishSubscribe.Tests/
    `-- TestDoubles/
```

## Run the application

```bash
dotnet restore
dotnet run --project src/PublishSubscribe.Console
```

Type `exit` to stop the application.

## Build and test

```bash
dotnet build PublishSubscribe.sln
dotnet test PublishSubscribe.sln
dotnet format PublishSubscribe.sln --verify-no-changes
```

## Design decisions

- The in-memory broker keeps the exercise small and easy to understand.
- `TextMessage` is immutable so every subscriber receives the same message data.
- The asynchronous subscriber contract allows future API or database subscribers.
- Sequential subscriber execution provides predictable registration-order delivery.
- Subscriber failures are captured without blocking later subscribers.
- The broker lock protects registration and snapshots but is not held while
  subscriber code executes.
- Duplicate registration of the same subscriber instance is prevented.
- A publish uses a point-in-time subscriber snapshot, so subscription changes made
  during delivery take effect on the next publish.
- Concurrent publish calls may invoke the same subscriber concurrently; subscribers
  that keep mutable state must synchronize that state.

## Extending the demonstration

To add a subscriber for the existing message type, implement
`ISubscriber<TextMessage>` and register it without changing the broker:

```csharp
public sealed class WordCountSubscriber : ISubscriber<TextMessage>
{
    public string Name => "Word count";

    public Task<SubscriberResult> HandleAsync(
        TextMessage message,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        int wordCount = message.TransformedContent.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries).Length;

        return Task.FromResult(new SubscriberResult(
            Name,
            DeliveryStatus.Delivered,
            $"Words: {wordCount}"));
    }
}

broker.Subscribe(new WordCountSubscriber());
```

To demonstrate a new publisher/message type, define a message that implements
`IMessage`, then create a broker dedicated to that type:

```csharp
public sealed record AlertMessage(Guid Id, string Content) : IMessage;

var alertBroker = new InMemoryMessageBroker<AlertMessage>();
alertBroker.Subscribe(new AlertSubscriber());

await alertBroker.PublishAsync(
    new AlertMessage(Guid.NewGuid(), "System unavailable"),
    CancellationToken.None);
```

A new publishing service only needs an `IMessageBroker<AlertMessage>` dependency.
The existing text publisher and subscribers remain unchanged.

## SOLID principles

- **Single Responsibility:** each class has one focused purpose.
- **Open/Closed:** new subscriber implementations can be added without changing the broker.
- **Liskov Substitution:** subscriber implementations are interchangeable through their interface.
- **Interface Segregation:** the broker, subscriber, and transformer contracts remain small.
- **Dependency Inversion:** the publishing service depends on broker and transformer abstractions.

## Advantages

- Loose coupling
- One-to-many communication
- Easy subscriber extension
- Independent testing

## Disadvantages

- Harder execution tracing
- More complex failure handling
- In-memory messages are not durable
- No offline subscriber recovery
- No cross-process communication

## Future extensions

Possible extensions include more message types, different transformers, API and database subscribers, topic filtering, parallel delivery, RabbitMQ, Kafka, Azure Service Bus, retries, dead-letter queues, idempotency, and message persistence. These capabilities are deliberately excluded here to avoid overengineering a focused demonstration.
