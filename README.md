[![](https://img.shields.io/nuget/v/soenneker.html.sanitizer.svg?style=for-the-badge)](https://www.nuget.org/packages/soenneker.html.sanitizer/)
[![](https://img.shields.io/github/actions/workflow/status/soenneker/soenneker.html.sanitizer/publish-package.yml?style=for-the-badge)](https://github.com/soenneker/soenneker.html.sanitizer/actions/workflows/publish-package.yml)
[![](https://img.shields.io/nuget/dt/soenneker.html.sanitizer.svg?style=for-the-badge)](https://www.nuget.org/packages/soenneker.html.sanitizer/)

# ![](https://user-images.githubusercontent.com/4441470/224455560-91ed3ee7-f510-4041-a8d2-3fc093025112.png) Soenneker.Html.Sanitizer
### Allowlist-based HTML sanitization for authored content.

## Installation

```
dotnet add package Soenneker.Html.Sanitizer
```

## Usage

Register the service once and inject `IHtmlSanitizer` from `Soenneker.Html.Sanitizer.Abstract`. The singleton supports concurrent calls.

```csharp
using Soenneker.Html.Sanitizer;
using Soenneker.Html.Sanitizer.Registrars;

services.AddHtmlSanitizerAsSingleton();
```

Pass the rendered HTML fragment to `sanitizer.Sanitize(html)` before inserting it into the document body. The default policy uses the Ganss.Xss allowlist and removes form controls and editing attributes.

Applications can register additional restrictions before resolving the service. This example removes images and inline styles and limits each input to 100,000 UTF-16 code units.

```csharp
services.AddSingleton(new HtmlSanitizerOptions
{
    ExcludedTags = ["img"],
    ExcludedAttributes = ["style"],
    MaxInputLength = 100_000
});
```

The default input length is unlimited. Inputs exceeding a configured limit throw `ArgumentOutOfRangeException` before parsing.
