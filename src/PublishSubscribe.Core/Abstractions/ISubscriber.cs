using PublishSubscribe.Core.Models;

namespace PublishSubscribe.Core.Abstractions;

public interface ISubscriber<in TMessage>
{
    string Name { get; }

    Task<SubscriberResult> HandleAsync(
        TMessage message,
        CancellationToken cancellationToken);
}
