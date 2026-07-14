using PublishSubscribe.Core.Abstractions;
using PublishSubscribe.Core.Brokers;
using PublishSubscribe.Core.Models;
using PublishSubscribe.Tests.TestDoubles;
using Xunit;

namespace PublishSubscribe.Tests;

public sealed class InMemoryMessageBrokerTests
{
    [Fact]
    public async Task PublishAsync_ShouldDeliverMessageToAllSubscribers()
    {
        var broker = new InMemoryMessageBroker<TextMessage>();
        var firstSubscriber = new RecordingSubscriber<TextMessage>();
        var secondSubscriber = new RecordingSubscriber<TextMessage>();
        TextMessage message = CreateMessage();
        broker.Subscribe(firstSubscriber);
        broker.Subscribe(secondSubscriber);

        PublishResult result = await broker.PublishAsync(message, CancellationToken.None);

        Assert.Single(firstSubscriber.ReceivedMessages);
        Assert.Single(secondSubscriber.ReceivedMessages);
        Assert.Equal(2, result.SubscriberResults.Count);
    }

    [Fact]
    public async Task Unsubscribe_ShouldPreventFurtherDelivery()
    {
        var broker = new InMemoryMessageBroker<TextMessage>();
        var subscriber = new RecordingSubscriber<TextMessage>();
        broker.Subscribe(subscriber);
        broker.Unsubscribe(subscriber);

        await broker.PublishAsync(CreateMessage(), CancellationToken.None);

        Assert.Empty(subscriber.ReceivedMessages);
    }

    [Fact]
    public async Task PublishAsync_ShouldContinueWhenSubscriberFails()
    {
        var broker = new InMemoryMessageBroker<TextMessage>();
        var successfulSubscriber = new RecordingSubscriber<TextMessage>();
        broker.Subscribe(new FailingSubscriber<TextMessage>());
        broker.Subscribe(successfulSubscriber);

        PublishResult result = await broker.PublishAsync(
            CreateMessage(),
            CancellationToken.None);

        Assert.Single(successfulSubscriber.ReceivedMessages);
        Assert.Contains(
            result.SubscriberResults,
            subscriberResult => subscriberResult.Status == DeliveryStatus.Failed);
        Assert.Contains(
            result.SubscriberResults,
            subscriberResult => subscriberResult.Status == DeliveryStatus.Delivered);
    }

    [Fact]
    public async Task Subscribe_ShouldNotRegisterSameInstanceTwice()
    {
        var broker = new InMemoryMessageBroker<TextMessage>();
        var subscriber = new RecordingSubscriber<TextMessage>();
        broker.Subscribe(subscriber);
        broker.Subscribe(subscriber);

        await broker.PublishAsync(CreateMessage(), CancellationToken.None);

        Assert.Single(subscriber.ReceivedMessages);
    }

    [Fact]
    public async Task Subscribe_ShouldBeThreadSafeAndPreventConcurrentDuplicates()
    {
        var broker = new InMemoryMessageBroker<TextMessage>();
        var subscriber = new RecordingSubscriber<TextMessage>();

        Parallel.For(
            0,
            1_000,
            _ => broker.Subscribe(subscriber));

        await broker.PublishAsync(CreateMessage(), CancellationToken.None);

        Assert.Single(subscriber.ReceivedMessages);
    }

    [Fact]
    public async Task PublishAsync_ShouldSupportAnotherMessageType()
    {
        var broker = new InMemoryMessageBroker<AlertMessage>();
        var subscriber = new RecordingSubscriber<AlertMessage>();
        var message = new AlertMessage(Guid.NewGuid(), "System unavailable");
        broker.Subscribe(subscriber);

        PublishResult result = await broker.PublishAsync(
            message,
            CancellationToken.None);

        Assert.Equal(message.Id, result.MessageId);
        Assert.Same(message, Assert.Single(subscriber.ReceivedMessages));
    }

    private static TextMessage CreateMessage()
    {
        return new TextMessage(
            Guid.NewGuid(),
            "hello world",
            "HELLO WORLD",
            "Uppercase",
            DateTimeOffset.UtcNow);
    }

    private sealed record AlertMessage(Guid Id, string Content) : IMessage;
}
