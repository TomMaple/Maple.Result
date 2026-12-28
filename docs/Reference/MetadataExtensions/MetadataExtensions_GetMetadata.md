# MetadataExtensions.GetMetadata(Error) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L42" target="_blank">MetadataExtensions.cs</a>

Gets the metadata of the error: the values of its [Metadata](../Metadata/Metadata.md) item by their keys.

```csharp
public static IReadOnlyDictionary<string, object?> GetMetadata(this Error error);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

### Returns
[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;

The values as they were given, in which a key is found whatever its case; an empty dictionary if the error has none.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `error` is `null`.

## Remarks
It is a method, not a property: the values are read from the extension items of the error ([Error.Extensions](../Error/Error_Extensions.md)), which may have to be read from their written form first, e.g., after the error came from another process. To read one value as a type, use [TryGetMetadata](MetadataExtensions_TryGetMetadata.md).

For an error that was read from a response (e.g., by *Maple.Result.Extensions.HttpClient*), the values are all its [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md): the members of the response that are not standard members, also those that another item is read from.

## Examples
```csharp
foreach (var (key, value) in error.GetMetadata())
    Console.WriteLine($"{key} = {value}");
```

## See Also
* [MetadataExtensions](MetadataExtensions.md)
* [Metadata](../Metadata/Metadata.md)
