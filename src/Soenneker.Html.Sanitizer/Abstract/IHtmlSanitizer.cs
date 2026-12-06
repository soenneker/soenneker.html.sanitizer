namespace Soenneker.Html.Sanitizer.Abstract;

/// <summary>Sanitizes authored HTML for display as article content.</summary>
public interface IHtmlSanitizer
{
    /// <summary>Applies the Ganss.Xss default allowlist with additional exclusions for interactive controls and form attributes.</summary>
    /// <param name="html">An HTML fragment to display in the document body.</param>
    /// <returns>The sanitized HTML fragment.</returns>
    /// <exception cref="System.ArgumentNullException">The input is null.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException">The input exceeds the configured length limit.</exception>
    string Sanitize(string html);
}
