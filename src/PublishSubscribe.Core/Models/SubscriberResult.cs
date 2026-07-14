namespace PublishSubscribe.Core.Models;

public sealed record SubscriberResult(
    string SubscriberName,
    DeliveryStatus Status,
    string Output,
    string? ErrorMessage = null);
