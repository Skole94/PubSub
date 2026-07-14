using PublishSubscribe.Core.Abstractions;
using PublishSubscribe.Core.Models;

namespace PublishSubscribe.Core.Subscribers;

public sealed class AuditSubscriber : ISubscriber<TextMessage>
{
    public string Name => "Audit Subscriber";

    public Task<SubscriberResult> HandleAsync(
        TextMessage message,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        cancellationToken.ThrowIfCancellationRequested();

        string output = string.Join(
            Environment.NewLine,
            $"Message ID: {message.Id}",
            $"Created At: {message.CreatedAt:O}",
            $"Transformation: {message.TransformationName}",
            $"Content: {message.TransformedContent}");

        return Task.FromResult(new SubscriberResult(
            Name,
            DeliveryStatus.Delivered,
            output));
    }
}
