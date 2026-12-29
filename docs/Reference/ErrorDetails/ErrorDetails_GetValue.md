# ErrorDetails.GetValue() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/ErrorDetails.cs#L120" target="_blank">ErrorDetails.cs</a>

Returns the error details as plain values.

```csharp
[EditorBrowsable(EditorBrowsableState.Never)]
public IReadOnlyList<IReadOnlyDictionary<string, object?>> GetValue();
```

### Returns
[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)&lt;[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;&gt;

A read-only list with a read-only dictionary for each error detail, which has its `detail`, its `pointer` if it has one, and its `detailTemplated` (with `templateId` and `params`) if it has one.

## Remarks
It is the value of the item for a library that builds an output without knowing the type of the item, which calls [IPublicErrorExtension.GetValue()](../IPublicErrorExtension/IPublicErrorExtension_GetValue.md) and gets the same list as an `Object`. The names inside it are those of [`errors`](../../problem-details.md#error-details-errors) of the problem details format.

**A library that builds its own shape reads [Items](ErrorDetails_Items.md) instead:** the [ErrorDetail](../ErrorDetail/ErrorDetail.md) objects have the pointer, the detail and the template as typed properties (e.g., to build a dictionary of the messages of each property, or the error of another protocol).

## Examples
```csharp
var details = ErrorDetails.Empty.With(new ErrorDetail("#/email", "The email is required."));

var errors = details.GetValue();

Console.WriteLine(errors[0]["detail"]);  // The email is required.
Console.WriteLine(errors[0]["pointer"]); // #/email
```

## See Also
* [ErrorDetails](ErrorDetails.md)
* [MemberName](ErrorDetails_MemberName.md)
* [ErrorDetailsExtensions](../ErrorDetailsExtensions/ErrorDetailsExtensions.md)
