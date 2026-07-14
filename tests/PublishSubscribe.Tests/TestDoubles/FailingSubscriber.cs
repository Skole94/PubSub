using PublishSubscribe.Core.Abstractions;
using PublishSubscribe.Core.Models;

namespace PublishSubscribe.Tests.TestDoubles;

public sealed class FailingSubscriber<TMessage> : ISubscriber<TMessage>
{
    public string Name => "Failing Subscriber";

    public Task<SubscriberResult> HandleAsync(
        TMessage message,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        cancellationToken.ThrowIfCancellationRequested();

        throw new InvalidOperationException("Simulated subscriber failure.");
    }
}
