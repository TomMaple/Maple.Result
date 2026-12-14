# Error.TypeUri Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.5/src/Maple.Result/Error.cs#L128" target="_blank">Error.cs</a>

Gets a *URI* that identifies the type of the problem.

```csharp
public ErrorUri TypeUri { get; }
```

### Property Value
[ErrorUri](../ErrorUri/ErrorUri.md)

The *URI* that identifies the type of the problem; its text is the [Value](../ErrorUri/ErrorUri_Value.md).

## Remarks
The [ErrorUri](../ErrorUri/ErrorUri.md) that the error was created with, which identifies the type of the problem. Every error of this library has one: each factory method takes it. *RFC 9457* (section 3.1.1) does not require the `type` member, and reads a missing one as `about:blank`.

> [!NOTE]
> [Error](Error.md) is immutable, so this property is set when the error is created: by the factory methods (e.g., [Validation](Error_Validation.md)) or an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md). To change it, use [ToBuilder()](Error_ToBuilder.md).

> [!NOTE]
> Its [Value](../ErrorUri/ErrorUri_Value.md) is never `null` and never empty. A default [ErrorUri](../ErrorUri/ErrorUri.md) yields `about:blank`, and an [ErrorUri](../ErrorUri/ErrorUri.md) carrying an empty or whitespace-only value is rejected with an [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception).

To check the type of an error, compare it with the [ErrorUri](../ErrorUri/ErrorUri.md) that defines it: two [ErrorUri](../ErrorUri/ErrorUri.md) values are equal when their texts are equal (ordinal; see [Equals(ErrorUri)](../ErrorUri/ErrorUri_Equals.md)). A pattern compares the text: `error.TypeUri.Value is "…"`.

The value of this property should be:
* `about:blank` ([ErrorUri.None](../ErrorUri/ErrorUri_None.md)), with the phrase of the HTTP status code as the title (*RFC 9457*, section 4.2.1; see [HttpErrorTitles](../Http/HttpErrorTitles.md)),
* a *URI Locator*, or
* a *URI Tag*.

If the value is a *URI Locator*, it is a *URL* (with an “http” or “https” scheme) that, when dereferenced, provides human-readable documentation about the problem type. The locator should use absolute *URI*s to avoid confusion and malfunctions. However, consumers **should not** automatically dereference the type *URI*, unless they do so when providing information to developers (e.g., when a debugging tool is in use).

If the value is a *URI Tag*, it is not dereferenceable and uniquely represents the different types of problems.

> [!WARNING]
> The scheme is not restricted: a value read from another service can be, e.g., `javascript:` or `file:` ([ErrorUri.Other](../ErrorUri/ErrorUri_Other.md)). Treat it as untrusted: a consumer that shows it as a link (e.g., in HTML) or opens it has to check the scheme first, e.g., allow only `http` and `https`.

## Examples
```csharp
var error = Error.NotFound(
                // uses the ErrorUri record to provide value for the TypeUri property
                ErrorUri.Tag("tag:example.com,2026:errors:example-app/users/not-found"),
                "User has not been found.");
```

## See Also
* [ErrorUri](../ErrorUri/ErrorUri.md)
* [RFC 9457: Problem Details for HTTP APIs](https://datatracker.ietf.org/doc/html/rfc9457)
* [Tag URI scheme](https://en.wikipedia.org/wiki/Tag_URI_scheme)
