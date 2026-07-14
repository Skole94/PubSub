using PublishSubscribe.Core.Abstractions;

namespace PublishSubscribe.Core.Models;

public sealed record TextMessage(
    Guid Id,
    string OriginalContent,
    string TransformedContent,
    string TransformationName,
    DateTimeOffset CreatedAt) : IMessage;
