# Metadata.Values Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/Metadata.cs#L96" target="_blank">Metadata.cs</a>

Gets the values by their keys, as they were given.

```csharp
public IReadOnlyDictionary<string, object?> Values { get; }
```

### Property Value
[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;

The values of the item, each as the object that was added. A key is found whatever its case; the keys are enumerated in the spelling in which they were added.

## Remarks
`error.GetMetadata()` ([MetadataExtensions.GetMetadata](../MetadataExtensions/MetadataExtensions_GetMetadata.md)) returns this dictionary for the item of an error, and an empty one for an error without the item.

The values of an item that was read from its text have the types that they were written with, see [TryRead(String, Metadata)](Metadata_TryRead.md#tryreadstring-metadata); those of an item that was read from a response are plain values, see [TryReadValue](Metadata_TryReadValue.md). To read a value as a type, whatever the item was created from, use [TryGetMetadata](../MetadataExtensions/MetadataExtensions_TryGetMetadata.md).

## See Also
* [Metadata](Metadata.md)
* [MetadataExtensions](../MetadataExtensions/MetadataExtensions.md)
