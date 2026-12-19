# InternalMetadata.Values Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.cs#L63" target="_blank">InternalMetadata.cs</a>

Gets the values by their keys.

```csharp
public IReadOnlyDictionary<string, MetadataValue> Values { get; }
```

### Property Value
[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [MetadataValue](../MetadataValue/MetadataValue.md)&gt;

The values of the item. A key is found whatever its case; the keys are enumerated in the spelling in which they were added.

## Remarks
`error.GetInternalMetadata()` ([InternalMetadataExtensions.GetInternalMetadata](../InternalMetadataExtensions/InternalMetadataExtensions_GetInternalMetadata.md)) returns this dictionary for the item of an error, and an empty one for an error without the item.

## See Also
* [InternalMetadata](InternalMetadata.md)
* [InternalMetadataExtensions](../InternalMetadataExtensions/InternalMetadataExtensions.md)
