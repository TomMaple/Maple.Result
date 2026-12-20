# ErrorDetails.TryReadMembers(IReadOnlyDictionary&lt;String, Object&gt;, ErrorDetails) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/ErrorDetails.cs#L116" target="_blank">ErrorDetails.cs</a>

Reads an item from the member `errors` of a response ([ProblemDetailsMembers.Errors](../Http/ProblemDetailsMembers.md)).

```csharp
public static bool TryReadMembers(IReadOnlyDictionary<string, object?> members, out ErrorDetails? item);
```

### Parameters
#### `members` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;
The members of the response, with plain values or JSON elements.

#### `item` [ErrorDetails](../ErrorDetails/ErrorDetails.md)
When this method returns, the item; `null` if no error detail was read.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if at least one error detail was read; otherwise, `false`.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `members` is `null`.

## Remarks
It is the method of [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md) that [Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md) calls for an error that was read from a response (e.g., by *Maple.Result.Extensions.HttpClient*), whose members are the [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md) of the error.

The response of another service is not trusted to follow the format:
* the member `errors` has to be a list; any other value (e.g., the object of the ASP.NET Core validation format) is not read;
* an entry that has no `detail` is left out;
* a `pointer` that is not a JSON Pointer and a `detailTemplated` that cannot be read are left out, and the entry is read without them.

## See Also
* [ErrorDetails](ErrorDetails.md)
* [ErrorDetailsExtensions](../ErrorDetailsExtensions/ErrorDetailsExtensions.md)
