# InternalMetadata.With(String, Object) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.cs#L185" target="_blank">InternalMetadata.cs</a>

Returns a copy of the item with a value under a key.

```csharp
public InternalMetadata With(string key, object? value);
```

### Parameters
#### `key` [String](https://learn.microsoft.com/dotnet/api/system.string)
The key. A key that differs only in case from a stored one replaces it, with its spelling. Any key is stored.

#### `value` [Object](https://learn.microsoft.com/dotnet/api/system.object)
The value, of any type. It is stored as it is.

### Returns
[InternalMetadata](../InternalMetadata/InternalMetadata.md)

A new item with the value.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `key` is `null`.

## Remarks
The current item is not changed. To change the internal metadata of an error, use `error.WithInternalMetadata(key, value)` ([InternalMetadataExtensions.WithInternalMetadata](../InternalMetadataExtensions/InternalMetadataExtensions_WithInternalMetadata.md)), which does this for the item of the error.

Which types of values are written, and how values are compared, is described with the item: [InternalMetadata](InternalMetadata.md#values).

## See Also
* [InternalMetadata](InternalMetadata.md)
* [InternalMetadataExtensions](../InternalMetadataExtensions/InternalMetadataExtensions.md)
