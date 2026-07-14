using PublishSubscribe.Core.Abstractions;
using PublishSubscribe.Core.Models;

namespace PublishSubscribe.Core.Services;

public sealed class MessagePublishingService
{
    private readonly ITextTransformer _textTransformer;
    private readonly IMessageBroker<TextMessage> _messageBroker;
    private readonly TimeProvider _timeProvider;

    public MessagePublishingService(
        ITextTransformer textTransformer,
        IMessageBroker<TextMessage> messageBroker,
        TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(textTransformer);
        ArgumentNullException.ThrowIfNull(messageBroker);
        ArgumentNullException.ThrowIfNull(timeProvider);

        _textTransformer = textTransformer;
        _messageBroker = messageBroker;
        _timeProvider = timeProvider;
    }

    public async Task<PublishResult> PublishAsync(
        string input,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);

        string originalContent = input.Trim();
        string transformedContent = _textTransformer.Transform(originalContent);
        var message = new TextMessage(
            Guid.NewGuid(),
            originalContent,
            transformedContent,
            _textTransformer.Name,
            _timeProvider.GetUtcNow());

        return await _messageBroker
            .PublishAsync(message, cancellationToken)
            .ConfigureAwait(false);
    }
}
