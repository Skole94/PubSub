using PublishSubscribe.Core.Abstractions;
using PublishSubscribe.Core.Models;

namespace PublishSubscribe.Tests.TestDoubles;

public sealed class RecordingBroker<TMessage> : IMessageBroker<TMessage>
    where TMessage : IMessage
{
    public List<TMessage> PublishedMessages { get; } = [];

    public void Subscribe(ISubscriber<TMessage> subscriber)
    {
        ArgumentNullException.ThrowIfNull(subscriber);
    }

    public void Unsubscribe(ISubscriber<TMessage> subscriber)
    {
        ArgumentNullException.ThrowIfNull(subscriber);
    }

    public Task<PublishResult> PublishAsync(
        TMessage message,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        cancellationToken.ThrowIfCancellationRequested();

        PublishedMessages.Add(message);
        return Task.FromResult(new PublishResult(
            message.Id,
            Array.Empty<SubscriberResult>()));
    }
}
