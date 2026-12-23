# ErrorExtensionCollection.GetHashCode() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/ErrorExtensionCollection.cs#L177" target="_blank">ErrorExtensionCollection.cs</a>

Returns a hash code that is consistent with [Equals(ErrorExtensionCollection)](ErrorExtensionCollection_Equals.md#equalserrorextensioncollection).

```csharp
public override int GetHashCode();
```

### Returns
[Int32](https://learn.microsoft.com/dotnet/api/system.int32)

A hash code for the current [ErrorExtensionCollection](ErrorExtensionCollection.md).

## Remarks
The hash code is built from the type names and the written values of the entries and from the raw members, independent of their order. Of an entry of [Metadata](../Metadata/Metadata.md) or [InternalMetadata](../InternalMetadata/InternalMetadata.md), only the type name counts: two such items are equal by their values, and an item is equal to an unresolved entry by its written value, so no hash code of the content would agree with both. The value of every item is written for it (once, see [ErrorExtensionEntry.Value](../ErrorExtensionEntry/ErrorExtensionEntry_Value.md)).

## See Also
* [ErrorExtensionCollection](ErrorExtensionCollection.md)
* [Equals(ErrorExtensionCollection)](ErrorExtensionCollection_Equals.md#equalserrorextensioncollection)
