# ErrorExtensionCollection.Equals Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Determines whether a collection is equal to the current [ErrorExtensionCollection](ErrorExtensionCollection.md), comparing the entries by the names of their types and their written values.

## Overloads
| Name | Description |
| ---- | ----------- |
| [Equals(ErrorExtensionCollection)](#equalserrorextensioncollection) | Determines whether the specified collection has the same entries and raw members as the current one. |
| [Equals(Object)](#equalsobject) | Determines whether the specified object is a collection that is equal to the current one. |


## Equals(ErrorExtensionCollection)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/ErrorExtensionCollection.cs#L124" target="_blank">ErrorExtensionCollection.cs</a>

Determines whether the specified collection has entries of the same type names with the same written values, and equal raw members.

```csharp
public bool Equals(ErrorExtensionCollection? other);
```

### Parameters
#### `other` [ErrorExtensionCollection](ErrorExtensionCollection.md)
The collection to compare with the current instance.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the specified collection is equal to the current one; otherwise, `false`.

### Remarks
* **An item and an unresolved entry are equal** when they have the same type name and the same written value, so an error is equal to the one that another process reads from it.
* **The written values are compared character by character:** two JSON texts that differ in white space or in the order of their properties are not equal. An item always writes the same text, so this matters only for a value that other code wrote.
* **The order of the entries does not matter.**
* **Two [Metadata](../Metadata/Metadata.md) items, and two [InternalMetadata](../InternalMetadata/InternalMetadata.md) items, are compared by their values** instead ([Metadata.Equals(Metadata)](../Metadata/Metadata_Equals.md#equalsmetadata)), as they hold them as they were given: a value of a type that is not written counts too, and equal values that are written differently are equal (e.g., the `Decimal` values `1.0` and `1.00`). Such an item and an unresolved entry are compared by their written values, as any other item.
* **The raw members** are compared by the spelling of their names and with the `object.Equals` of their values. An item is not equal to the raw members that it would read itself from.

The value of an item is written for the comparison (once, see [ErrorExtensionEntry.Value](../ErrorExtensionEntry/ErrorExtensionEntry_Value.md)), unless both collections hold the same entry.


## Equals(Object)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/ErrorExtensionCollection.cs#L152" target="_blank">ErrorExtensionCollection.cs</a>

Determines whether the specified object is an [ErrorExtensionCollection](ErrorExtensionCollection.md) that is equal to the current one.

```csharp
public override bool Equals(object? obj);
```

### Parameters
#### `obj` [Object](https://learn.microsoft.com/dotnet/api/system.object)
The object to compare with the current instance.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the specified object is a collection that is equal to the current one, as [Equals(ErrorExtensionCollection)](#equalserrorextensioncollection) defines it; otherwise, `false`.

## See Also
* [ErrorExtensionCollection](ErrorExtensionCollection.md)
* [GetHashCode()](ErrorExtensionCollection_GetHashCode.md)
* [Error.Equals(Error)](../Error/Error_Equals.md)
