# Metadata.Empty Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/Metadata.cs#L83" target="_blank">Metadata.cs</a>

Gets the item without values.

```csharp
public static Metadata Empty { get; }
```

### Property Value
[Metadata](../Metadata/Metadata.md)

The item without values. It is one shared instance.

## Remarks
It is the start of an item that is built by hand, e.g., `Metadata.Empty.With("limit", 100)`. An error that has no metadata has no item at all, not this one.

## See Also
* [Metadata](Metadata.md)
* [MetadataExtensions](../MetadataExtensions/MetadataExtensions.md)
