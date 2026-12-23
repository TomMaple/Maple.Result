# Metadata.With(String, Object) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/Metadata.cs#L273" target="_blank">Metadata.cs</a>

Returns a copy of the item with a value under a key.

```csharp
public Metadata With(string key, object? value);
```

### Parameters
#### `key` [String](https://learn.microsoft.com/dotnet/api/system.string)
The key. A key that differs only in case from a stored one replaces it, with its spelling. Any key is stored, also one that a response cannot have, which the analyzer reports where it is a constant ([MR0008](../../Analyzers/MR0008.md)).

#### `value` [Object](https://learn.microsoft.com/dotnet/api/system.object)
The value, of any type. It is stored as it is.

### Returns
[Metadata](../Metadata/Metadata.md)

A new item with the value.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `key` is `null`.

## Remarks
The current item is not changed. To change the metadata of an error, use `error.WithMetadata(key, value)` ([MetadataExtensions.WithMetadata](../MetadataExtensions/MetadataExtensions_WithMetadata.md)), which does this for the item of the error.

Which types of values are written, and how values are compared, is described with the item: [Metadata](Metadata.md#values).

## See Also
* [Metadata](Metadata.md)
* [MetadataExtensions](../MetadataExtensions/MetadataExtensions.md)
