namespace PublishSubscribe.Core.Abstractions;

public interface IMessage
{
    Guid Id { get; }
}
