using PublishSubscribe.Core.Abstractions;

namespace PublishSubscribe.Core.Transformations;

public sealed class UppercaseTextTransformer : ITextTransformer
{
    private const int MaximumInputLength = 1_000;

    public string Name => "Uppercase";

    public string Transform(string input)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(input);

        string trimmedInput = input.Trim();
        if (trimmedInput.Length > MaximumInputLength)
        {
            throw new ArgumentException(
                "Input cannot exceed 1,000 characters.",
                nameof(input));
        }

        return trimmedInput.ToUpperInvariant();
    }
}
