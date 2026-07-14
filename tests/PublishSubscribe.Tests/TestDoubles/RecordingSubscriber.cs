using PublishSubscribe.Core.Abstractions;
using PublishSubscribe.Core.Models;

namespace PublishSubscribe.Tests.TestDoubles;

public sealed class RecordingSubscriber<TMessage> : ISubscriber<TMessage>
{
    public string Name => "Recording Subscriber";

    public List<TMessage> ReceivedMessages { get; } = [];

    public Task<SubscriberResult> HandleAsync(
        TMessage message,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        cancellationToken.ThrowIfCancellationRequested();

        ReceivedMessages.Add(message);

        return Task.FromResult(new SubscriberResult(
            Name,
            DeliveryStatus.Delivered,
            string.Empty));
    }
}
