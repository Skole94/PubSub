using PublishSubscribe.Core.Abstractions;
using PublishSubscribe.Core.Models;

namespace PublishSubscribe.Core.Brokers;

public sealed class InMemoryMessageBroker<TMessage> : IMessageBroker<TMessage>
    where TMessage : IMessage
{
    private readonly object _subscriberLock = new();
    private readonly List<ISubscriber<TMessage>> _subscribers = [];

    public void Subscribe(ISubscriber<TMessage> subscriber)
    {
        ArgumentNullException.ThrowIfNull(subscriber);

        lock (_subscriberLock)
        {
            if (!_subscribers.Contains(subscriber))
            {
                _subscribers.Add(subscriber);
            }
        }
    }

    public void Unsubscribe(ISubscriber<TMessage> subscriber)
    {
        ArgumentNullException.ThrowIfNull(subscriber);

        lock (_subscriberLock)
        {
            _subscribers.Remove(subscriber);
        }
    }

    public async Task<PublishResult> PublishAsync(
        TMessage message,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);

        ISubscriber<TMessage>[] subscribers;

        lock (_subscriberLock)
        {
            subscribers = _subscribers.ToArray();
        }

        var results = new List<SubscriberResult>(subscribers.Length);

        foreach (var subscriber in subscribers)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                results.Add(
                    await subscriber.HandleAsync(
                        message,
                        cancellationToken));
            }
            catch (Exception exception)
            {
                results.Add(new SubscriberResult(
                    subscriber.Name,
                    DeliveryStatus.Failed,
                    string.Empty,
                    exception.Message));
            }
        }

        return new PublishResult(message.Id, results);
    }
}
