using PublishSubscribe.Core.Abstractions;
using PublishSubscribe.Core.Models;

namespace PublishSubscribe.Core.Subscribers;

public sealed class DisplaySubscriber : ISubscriber<TextMessage>
{
    public string Name => "Display Subscriber";

    public Task<SubscriberResult> HandleAsync(
        TextMessage message,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult(new SubscriberResult(
            Name,
            DeliveryStatus.Delivered,
            message.TransformedContent));
    }
}
