# InternalMetadata.Empty Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.cs#L79" target="_blank">InternalMetadata.cs</a>

Gets the item without values.

```csharp
public static InternalMetadata Empty { get; }
```

### Property Value
[InternalMetadata](../InternalMetadata/InternalMetadata.md)

The item without values. It is one shared instance.

## Remarks
It is the start of an item that is built by hand, e.g., `InternalMetadata.Empty.With("upstreamStatus", 502)`. An error that has no internal metadata has no item at all, not this one.

## See Also
* [InternalMetadata](InternalMetadata.md)
* [InternalMetadataExtensions](../InternalMetadataExtensions/InternalMetadataExtensions.md)
