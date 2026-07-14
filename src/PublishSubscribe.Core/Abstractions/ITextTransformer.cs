namespace PublishSubscribe.Core.Abstractions;

public interface ITextTransformer
{
    string Name { get; }

    string Transform(string input);
}
