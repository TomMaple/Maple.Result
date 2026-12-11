# ErrorUri.ToString() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.5/src/Maple.Result/ErrorUri.cs#L347" target="_blank">ErrorUri.cs</a>

Returns the *URI* [Value](ErrorUri_Value.md).

```csharp
public override string ToString();
```

### Returns
[String](https://learn.microsoft.com/dotnet/api/system.string)

The *URI* value, e.g., `about:blank` or `tag:example.com,2026:errors:example-app/users/not-found`.

## Remarks
It overrides the compiler-generated `ToString()` of the record struct, which would return `ErrorUri { Value = … }`, so that an [ErrorUri](ErrorUri.md) can be logged or interpolated directly. A default instance returns `about:blank`.

## Examples
```csharp
var typeUri = ErrorUri.Tag("tag:example.com,2026:errors:example-app/users/not-found");

Console.WriteLine($"Problem type: {typeUri}"); // Problem type: tag:example.com,2026:errors:example-app/users/not-found
```

## See Also
* [Value](ErrorUri_Value.md)
