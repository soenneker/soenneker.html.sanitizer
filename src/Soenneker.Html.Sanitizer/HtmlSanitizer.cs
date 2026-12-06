using System;
using System.Collections.Immutable;
using Soenneker.Html.Sanitizer.Abstract;

namespace Soenneker.Html.Sanitizer;

public sealed class HtmlSanitizer : IHtmlSanitizer
{
    private readonly Ganss.Xss.HtmlSanitizer _sanitizer = new();
    private readonly int? _maxInputLength;

    public HtmlSanitizer() : this(new HtmlSanitizerOptions()) { }

    public HtmlSanitizer(HtmlSanitizerOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (options.MaxInputLength is < 0)
            throw new ArgumentOutOfRangeException(nameof(options), "MaxInputLength must be zero or greater.");

        _maxInputLength = options.MaxInputLength;
        _sanitizer.AllowedTags.ExceptWith(["button", "form", "input", "keygen", "menuitem", "optgroup", "option", "select", "textarea"]);
        _sanitizer.AllowedAttributes.ExceptWith(["action", "autofocus", "contenteditable", "formaction"]);
        RemoveNames(options.ExcludedTags, _sanitizer.AllowedTags, nameof(options.ExcludedTags));
        RemoveNames(options.ExcludedAttributes, _sanitizer.AllowedAttributes, nameof(options.ExcludedAttributes));
    }

    public string Sanitize(string html)
    {
        ArgumentNullException.ThrowIfNull(html);
        if (html.Length > _maxInputLength)
            throw new ArgumentOutOfRangeException(nameof(html), "HTML exceeds the configured maximum input length.");

        return _sanitizer.Sanitize(html);
    }

    private static void RemoveNames(ImmutableArray<string> names, System.Collections.Generic.ISet<string> allowed, string parameter)
    {
        if (names.IsDefault)
            throw new ArgumentException("An initialized collection is required.", parameter);

        foreach (string name in names)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name, parameter);
            allowed.Remove(name.Trim().ToLowerInvariant());
        }
    }
}
