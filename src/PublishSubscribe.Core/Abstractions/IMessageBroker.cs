using PublishSubscribe.Core.Models;

namespace PublishSubscribe.Core.Abstractions;

public interface IMessageBroker<TMessage>
    where TMessage : IMessage
{
    void Subscribe(ISubscriber<TMessage> subscriber);

    void Unsubscribe(ISubscriber<TMessage> subscriber);

    Task<PublishResult> PublishAsync(
        TMessage message,
        CancellationToken cancellationToken);
}
