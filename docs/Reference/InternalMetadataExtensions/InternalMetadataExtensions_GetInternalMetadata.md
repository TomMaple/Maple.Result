# InternalMetadataExtensions.GetInternalMetadata(Error) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L39" target="_blank">InternalMetadataExtensions.cs</a>

Gets the internal metadata of the error: the values of its [InternalMetadata](../InternalMetadata/InternalMetadata.md) item by their keys.

```csharp
public static IReadOnlyDictionary<string, MetadataValue> GetInternalMetadata(this Error error);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

### Returns
[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [MetadataValue](../MetadataValue/MetadataValue.md)&gt;

The values, in which a key is found whatever its case; an empty dictionary if the error has none.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `error` is `null`.

## Remarks
It is a method, not a property: the values are read from the extension items of the error ([Error.Extensions](../Error/Error_Extensions.md)), which may have to be read from their written form first, e.g., after the error came from another process. To read one value as a type, use [TryGetInternalMetadata](InternalMetadataExtensions_TryGetInternalMetadata.md).

## Examples
```csharp
foreach (var (key, value) in error.GetInternalMetadata())
    Console.WriteLine($"{key} = {value}");
```

## See Also
* [InternalMetadataExtensions](InternalMetadataExtensions.md)
* [InternalMetadata](../InternalMetadata/InternalMetadata.md)
* [MetadataValue](../MetadataValue/MetadataValue.md)
