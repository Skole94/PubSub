namespace PublishSubscribe.Core.Models;

public sealed record PublishResult(
    Guid MessageId,
    IReadOnlyCollection<SubscriberResult> SubscriberResults);
