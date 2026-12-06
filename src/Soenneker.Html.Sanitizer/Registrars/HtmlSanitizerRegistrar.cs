using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Html.Sanitizer.Abstract;

namespace Soenneker.Html.Sanitizer.Registrars;

/// <summary>
/// Allowlist-based HTML sanitization for authored content.
/// </summary>
public static class HtmlSanitizerRegistrar
{
    /// <summary>
    /// Adds <see cref="IHtmlSanitizer"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddHtmlSanitizerAsSingleton(this IServiceCollection services)
    {
        services.TryAddSingleton<IHtmlSanitizer, HtmlSanitizer>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="IHtmlSanitizer"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddHtmlSanitizerAsScoped(this IServiceCollection services)
    {
        services.TryAddScoped<IHtmlSanitizer, HtmlSanitizer>();

        return services;
    }
}
