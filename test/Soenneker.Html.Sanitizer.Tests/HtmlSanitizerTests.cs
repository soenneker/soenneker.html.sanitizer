using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Soenneker.Html.Sanitizer.Registrars;
using Soenneker.Html.Sanitizer.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Html.Sanitizer.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class HtmlSanitizerTests : HostedUnitTest
{
    private readonly IHtmlSanitizer _sanitizer;

    public HtmlSanitizerTests(Host host) : base(host)
    {
        _sanitizer = Resolve<IHtmlSanitizer>(true);
    }

    [Test]
    [Arguments("<p><strong>Article</strong></p>", "<p><strong>Article</strong></p>")]
    [Arguments("<p contenteditable='true' autofocus>Text</p><button>Click</button><input>", "<p>Text</p>")]
    [Arguments("<script>example()</script><p onclick='example()'>Text</p>", "<p>Text</p>")]
    [Arguments("", "")]
    [Arguments("Hello,  world!", "Hello,  world!")]
    [Arguments("x & y", "x &amp; y")]
    [Arguments("a\u00a0b", "a&nbsp;b")]
    [Arguments("a\r\nb", "a\nb")]
    public async Task SanitizesArticleHtml(string html, string expected)
    {
        await Assert.That(_sanitizer.Sanitize(html)).IsEqualTo(expected);
    }

    [Test]
    public async Task AppliesRegisteredRestrictions()
    {
        var services = new ServiceCollection();
        services.AddSingleton(new HtmlSanitizerOptions { ExcludedTags = ["IMG"], ExcludedAttributes = ["title"] });
        services.AddHtmlSanitizerAsSingleton();
        using ServiceProvider provider = services.BuildServiceProvider();
        var restricted = provider.GetRequiredService<IHtmlSanitizer>();

        const string html = "<p title='Intro'>Text<img src='/photo.jpg'></p>";
        await Assert.That(restricted.Sanitize(html)).IsEqualTo("<p>Text</p>");
        await Assert.That(_sanitizer.Sanitize(html)).Contains("title=");
    }

    [Test]
    public async Task ChecksLengthBeforeParsing()
    {
        var sanitizer = new HtmlSanitizer(new HtmlSanitizerOptions { MaxInputLength = 3 });
        await Assert.That(sanitizer.Sanitize("abc")).IsEqualTo("abc");
        await Assert.That(() => sanitizer.Sanitize("abcd")).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => sanitizer.Sanitize(null!)).Throws<ArgumentNullException>();
    }

    [Test]
    public async Task RejectsInvalidConfiguration()
    {
        await Assert.That(() => new HtmlSanitizer(new HtmlSanitizerOptions { MaxInputLength = -1 })).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => new HtmlSanitizer(new HtmlSanitizerOptions { ExcludedAttributes = [" "] })).Throws<ArgumentException>();
    }

    [Test]
    public async Task ConcurrentCallsPreserveEachArticlesContent()
    {
        Task<string>[] calls = Enumerable.Range(0, 32)
            .Select(i => Task.Run(() => _sanitizer.Sanitize($"<p>{i}</p><input>")))
            .ToArray();

        string[] results = await Task.WhenAll(calls);
        for (int i = 0; i < results.Length; i++)
            await Assert.That(results[i]).IsEqualTo($"<p>{i}</p>");
    }
}
