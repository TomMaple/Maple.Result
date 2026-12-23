# Metadata.GetHashCode() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/Metadata.cs#L123" target="_blank">Metadata.cs</a>

Returns a hash code that is consistent with [Equals(Metadata)](Metadata_Equals.md#equalsmetadata).

```csharp
public override int GetHashCode();
```

### Returns
[Int32](https://learn.microsoft.com/dotnet/api/system.int32)

A hash code for the current [Metadata](Metadata.md).

## Remarks
The hash code is built from the keys, with their spelling, and from the values, independent of their order. A list and a dictionary are hashed by their content, so equal items have the same hash code. A value that changes after it was added changes the hash code of the item.

## See Also
* [Metadata](Metadata.md)
* [Equals(Metadata)](Metadata_Equals.md#equalsmetadata)
