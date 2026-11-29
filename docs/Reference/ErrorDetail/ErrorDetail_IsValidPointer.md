# ErrorDetail.IsValidPointer(String) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.4/src/Maple.Result/ErrorDetail.cs#L88" target="_blank">ErrorDetail.cs</a>

Determines whether the value is a *JSON Pointer* ([RFC 6901](https://datatracker.ietf.org/doc/html/rfc6901)) that the [constructor](ErrorDetail_constructors.md) of [ErrorDetail](ErrorDetail.md) accepts as the [PropertyPointer](ErrorDetail_PropertyPointer.md).

```csharp
public static bool IsValidPointer(string? pointer);
```

### Parameters
#### `pointer` [String](https://learn.microsoft.com/dotnet/api/system.string)
The value to check, e.g., the pointer of an error occurrence received from another service.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the `pointer` is a JSON Pointer in the string form (empty, or starting with `/`, e.g., `/email`) or in the URI fragment form (e.g., `#/email`); `false` if it is not (e.g., `email`, `Items[0].Name` or `/a~2b`), or if it is `null`.

## Remarks
The method never throws, and a rejected value is checked without throwing an exception internally, so it suits values that are often invalid, such as the `pointer` of an `errors` item written by another service. It applies the same rules as the constructor, which throws an [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception) for a rejected value.

`null` is “no pointer”, which the constructor accepts, but there is nothing to check, so the result is `false`. The result of [Pointer(ReadOnlySpan&lt;Object&gt;)](ErrorDetail_Pointer.md) is always valid.

## Examples
```csharp
// RFC 6901, section 7: an invalid pointer is dropped, and the detail is kept.
var propertyPointer = ErrorDetail.IsValidPointer(pointer)
    ? pointer
    : null;

var errorDetail = new ErrorDetail(propertyPointer, detail);
```

## See Also
* [ErrorDetail.PropertyPointer](ErrorDetail_PropertyPointer.md)
* [ErrorDetail.Pointer(ReadOnlySpan&lt;Object&gt;)](ErrorDetail_Pointer.md)
* [Problem details: Reading problem details](../../problem-details.md#reading-problem-details)
* [RFC 6901: JavaScript Object Notation (JSON) Pointer](https://datatracker.ietf.org/doc/html/rfc6901)
