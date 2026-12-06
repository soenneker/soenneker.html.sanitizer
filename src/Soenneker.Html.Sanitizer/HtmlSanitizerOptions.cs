using System.Collections.Immutable;

namespace Soenneker.Html.Sanitizer;

/// <summary>Additional restrictions for authored HTML. Defaults preserve the article policy.</summary>
public sealed record HtmlSanitizerOptions
{
    /// <summary>Maximum input length in UTF-16 code units. Null allows any length.</summary>
    public int? MaxInputLength { get; init; }

    /// <summary>Additional tag names to remove, including their contents.</summary>
    public ImmutableArray<string> ExcludedTags { get; init; } = [];

    /// <summary>Additional attribute names to remove from all elements.</summary>
    public ImmutableArray<string> ExcludedAttributes { get; init; } = [];
}
