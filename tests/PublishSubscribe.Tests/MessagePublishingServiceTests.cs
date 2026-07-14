using PublishSubscribe.Core.Models;
using PublishSubscribe.Core.Services;
using PublishSubscribe.Core.Transformations;
using PublishSubscribe.Tests.TestDoubles;
using Xunit;

namespace PublishSubscribe.Tests;

public sealed class MessagePublishingServiceTests
{
    [Fact]
    public async Task PublishAsync_ShouldPublishTransformedMessage()
    {
        var transformer = new UppercaseTextTransformer();
        var broker = new RecordingBroker<TextMessage>();
        var service = new MessagePublishingService(
            transformer,
            broker,
            TimeProvider.System);

        await service.PublishAsync("hello world", CancellationToken.None);

        TextMessage message = Assert.Single(broker.PublishedMessages);
        Assert.Equal("hello world", message.OriginalContent);
        Assert.Equal("HELLO WORLD", message.TransformedContent);
        Assert.Equal("Uppercase", message.TransformationName);
    }
}
