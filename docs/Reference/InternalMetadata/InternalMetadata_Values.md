# InternalMetadata.Values Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.cs#L84" target="_blank">InternalMetadata.cs</a>

Gets the values by their keys, as they were given.

```csharp
public IReadOnlyDictionary<string, object?> Values { get; }
```

### Property Value
[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;

The values of the item, each as the object that was added. A key is found whatever its case; the keys are enumerated in the spelling in which they were added.

## Remarks
`error.GetInternalMetadata()` ([InternalMetadataExtensions.GetInternalMetadata](../InternalMetadataExtensions/InternalMetadataExtensions_GetInternalMetadata.md)) returns this dictionary for the item of an error, and an empty one for an error without the item.

The values of an item that was read from its text have the types that they were written with, see [TryRead(String, InternalMetadata)](InternalMetadata_TryRead.md#tryreadstring-internalmetadata). To read a value as a type, whatever the item was created from, use [TryGetInternalMetadata](../InternalMetadataExtensions/InternalMetadataExtensions_TryGetInternalMetadata.md).

## See Also
* [InternalMetadata](InternalMetadata.md)
* [InternalMetadataExtensions](../InternalMetadataExtensions/InternalMetadataExtensions.md)
