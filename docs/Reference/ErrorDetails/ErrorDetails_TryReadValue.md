# ErrorDetails.TryReadValue(Object, ErrorDetails) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/ErrorDetails.cs#L171" target="_blank">ErrorDetails.cs</a>

Reads an item from the value that [GetValue()](ErrorDetails_GetValue.md) returned, e.g., the member `errors` of a response.

```csharp
[EditorBrowsable(EditorBrowsableState.Never)]
public static bool TryReadValue(object? value, out ErrorDetails? item);
```

### Parameters
#### `value` [Object](https://learn.microsoft.com/dotnet/api/system.object)
The list, with plain values or JSON elements, or a [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) that is an array.

#### `item` [ErrorDetails](../ErrorDetails/ErrorDetails.md)
When this method returns, the item; `null` if no error detail was read.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if at least one error detail was read; otherwise, `false`. This method throws only for an element of a disposed [JsonDocument](https://learn.microsoft.com/dotnet/api/system.text.json.jsondocument).

## Remarks
It is the method of [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md) that [Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md) calls for an error that was read from a response (e.g., by *Maple.Result.Extensions.HttpClient*) and whose [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md) have a member `errors`.

The response of another service is not trusted to follow the format:
* the value has to be a list; any other value (e.g., the object of the ASP.NET Core validation format) is not read;
* an entry that has no `detail` is left out;
* a `pointer` that is not a JSON Pointer and a `detailTemplated` that cannot be read are left out, and the entry is read without them;
* a [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) that has a text or a name that is not valid Unicode (e.g., the escape of a lone surrogate, `\ud800`) is not read, whatever its other entries are;
* a list that throws while it is enumerated is not read.

## See Also
* [ErrorDetails](ErrorDetails.md)
* [ErrorDetailsExtensions](../ErrorDetailsExtensions/ErrorDetailsExtensions.md)
