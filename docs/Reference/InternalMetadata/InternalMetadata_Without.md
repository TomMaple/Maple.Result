# InternalMetadata.Without(String) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.cs#L201" target="_blank">InternalMetadata.cs</a>

Returns a copy of the item without the value of a key.

```csharp
public InternalMetadata Without(string key);
```

### Parameters
#### `key` [String](https://learn.microsoft.com/dotnet/api/system.string)
The key, which is found whatever its case.

### Returns
[InternalMetadata](../InternalMetadata/InternalMetadata.md)

A new item without the value, or the current item if it has no value under the `key`.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `key` is `null`.

## See Also
* [InternalMetadata](InternalMetadata.md)
* [InternalMetadataExtensions](../InternalMetadataExtensions/InternalMetadataExtensions.md)
