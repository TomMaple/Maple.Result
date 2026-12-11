# ErrorBuilder.PermissionDenied(ErrorUri, String) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.5/src/Maple.Result/ErrorBuilder.cs#L124" target="_blank">ErrorBuilder.cs</a>

Returns a new [ErrorBuilder](ErrorBuilder.md) of the *PermissionDenied* [ErrorCategory](../ErrorCategory.md).

```csharp
public static ErrorBuilder PermissionDenied(ErrorUri typeUri, string title);
```

### Parameters
#### `typeUri` [ErrorUri](../ErrorUri/ErrorUri.md)
A mandatory record containing a *URI* reference that identifies the type of the problem.

#### `title` [String](https://learn.microsoft.com/dotnet/api/system.string)
A mandatory short, human-readable summary of the problem.

### Returns
[ErrorBuilder](ErrorBuilder.md)

A new instance of the [ErrorBuilder](ErrorBuilder.md) class for a unauthorized error.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `title` is `null`.

[ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception)

The `title` is empty or consists only of white-space characters.

## Remarks
It is equivalent to `new ErrorBuilder(ErrorCategory.PermissionDenied, typeUri, title)`. See [Error.PermissionDenied](../Error/Error_PermissionDenied.md) for when to use this category.

## Examples
```csharp
var error = ErrorBuilder.PermissionDenied(
                ErrorUri.Tag("tag:example.com,2026:errors:example-app/accounts/forbidden"),
                "You cannot update this account.")
            .WithDetail("A human-readable explanation of this occurrence.")
            .Build();
```

## See Also
* [ErrorBuilder](ErrorBuilder.md)
* [Error.PermissionDenied](../Error/Error_PermissionDenied.md)
* [ErrorCategory](../ErrorCategory.md)
