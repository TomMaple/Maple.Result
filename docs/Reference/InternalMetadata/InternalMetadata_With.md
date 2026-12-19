# InternalMetadata.With(String, MetadataValue) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.cs#L88" target="_blank">InternalMetadata.cs</a>

Returns a copy of the item with a value under a key.

```csharp
public InternalMetadata With(string key, MetadataValue value);
```

### Parameters
#### `key` [String](https://learn.microsoft.com/dotnet/api/system.string)
The key. A key that differs only in case from a stored one replaces it, with its spelling. Any key is stored.

#### `value` [MetadataValue](../MetadataValue/MetadataValue.md)
The value.

### Returns
[InternalMetadata](../InternalMetadata/InternalMetadata.md)

A new item with the value.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `key` is `null`.

## Remarks
The current item is not changed. To change the internal metadata of an error, use `error.WithInternalMetadata(key, value)` ([InternalMetadataExtensions.WithInternalMetadata](../InternalMetadataExtensions/InternalMetadataExtensions_WithInternalMetadata.md)), which does this for the item of the error.

## See Also
* [InternalMetadata](InternalMetadata.md)
* [InternalMetadataExtensions](../InternalMetadataExtensions/InternalMetadataExtensions.md)
