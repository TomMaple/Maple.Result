# ErrorDetails.GetMembers() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/ErrorDetails.cs#L73" target="_blank">ErrorDetails.cs</a>

Returns the error details as the member `errors` of a response ([ProblemDetailsMembers.Errors](../Http/ProblemDetailsMembers.md)).

```csharp
public IReadOnlyDictionary<string, object?> GetMembers();
```

### Returns
[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;

One member, `errors`: a read-only list with a read-only dictionary for each error detail, which has its `detail`, its `pointer` if it has one, and its `detailTemplated` (with `templateId` and `params`) if it has one.

## Remarks
It is the method of [IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md) that a package which writes a response calls, without knowing the type of the item. See [`errors`](../../problem-details.md#error-details-errors) for the format.

## Examples
```csharp
var details = ErrorDetails.Empty.With(new ErrorDetail("#/email", "The email is required."));

var errors = (IReadOnlyList<object?>)details.GetMembers()["errors"]!;
var first = (IReadOnlyDictionary<string, object?>)errors[0]!;

Console.WriteLine(first["detail"]);  // The email is required.
Console.WriteLine(first["pointer"]); // #/email
```

## See Also
* [ErrorDetails](ErrorDetails.md)
* [ErrorDetailsExtensions](../ErrorDetailsExtensions/ErrorDetailsExtensions.md)
