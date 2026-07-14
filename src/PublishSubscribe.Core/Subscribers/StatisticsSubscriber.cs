using PublishSubscribe.Core.Abstractions;
using PublishSubscribe.Core.Models;

namespace PublishSubscribe.Core.Subscribers;

public sealed class StatisticsSubscriber : ISubscriber<TextMessage>
{
    public string Name => "Statistics Subscriber";

    public Task<SubscriberResult> HandleAsync(
        TextMessage message,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        cancellationToken.ThrowIfCancellationRequested();

        int characterCount = message.TransformedContent.Length;
        int wordCount = message.TransformedContent.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Length;

        string output = string.Join(
            Environment.NewLine,
            $"Character Count: {characterCount}",
            $"Word Count: {wordCount}");

        return Task.FromResult(new SubscriberResult(
            Name,
            DeliveryStatus.Delivered,
            output));
    }
}
