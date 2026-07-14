using PublishSubscribe.Core.Transformations;
using Xunit;

namespace PublishSubscribe.Tests;

public sealed class UppercaseTextTransformerTests
{
    [Fact]
    public void Transform_ShouldTrimAndConvertInputToUppercase()
    {
        var transformer = new UppercaseTextTransformer();

        string result = transformer.Transform("  hello world  ");

        Assert.Equal("HELLO WORLD", result);
    }

    [Fact]
    public void Transform_ShouldRejectWhitespaceInput()
    {
        var transformer = new UppercaseTextTransformer();

        Assert.Throws<ArgumentException>(() => transformer.Transform("   "));
    }
}
