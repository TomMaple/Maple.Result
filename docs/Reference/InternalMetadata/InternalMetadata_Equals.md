# InternalMetadata.Equals Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Determines whether an item is equal to the current [InternalMetadata](InternalMetadata.md): whether it has equal values under the same keys.

## Overloads
| Name | Description |
| ---- | ----------- |
| [Equals(InternalMetadata)](#equalsinternalmetadata) | Determines whether the specified item has equal values under the same keys. |
| [Equals(Object)](#equalsobject) | Determines whether the specified object is an item that is equal to the current one. |


## Equals(InternalMetadata)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.cs#L91" target="_blank">InternalMetadata.cs</a>

Determines whether the specified item has equal values under the same keys.

```csharp
public bool Equals(InternalMetadata? other);
```

### Parameters
#### `other` [InternalMetadata](InternalMetadata.md)
The item to compare with the current instance.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the items are equal; otherwise, `false`.

### Remarks
* **The keys** are compared with their spelling, though a key is found whatever its case: `limit` and `Limit` are different keys here, as the spelling is written. The order in which the values were added does not matter.
* **The values** are compared with `Object.Equals`. The same number of another type is another value: the `Int32` `100` is not equal to the `Int64` `100`. A `null` is equal only to a `null`.
* **Lists** (any `ICollection`, e.g., an array or a `List<T>`) are equal when they have the same count and equal elements in the same order, whatever the types of the lists: an `Int32[]` is equal to a `List<Int32>` with the same numbers.
* **Dictionaries** (any `IDictionary`) are equal when they have the same count and equal values under the same keys.
* **A sequence that cannot tell its count** (e.g., the result of a LINQ query) is not enumerated, as it may be endless or give its elements only once: it is compared with `Object.Equals`. So is a collection that is nested deeper than 64 levels, e.g., a list that holds itself.

The equality of an [Error](../Error/Error.md) compares two items with this method. An item and an entry that was read from another process and that no code has asked for yet are compared by their written texts instead, see [ErrorExtensionCollection.Equals(ErrorExtensionCollection)](../ErrorExtensionCollection/ErrorExtensionCollection_Equals.md#equalserrorextensioncollection).

### Examples
```csharp
var first = InternalMetadata.Empty
    .With("limit", 100)
    .With("ids", new[] { 1, 2 });
var second = InternalMetadata.Empty
    .With("ids", new List<int> { 1, 2 })
    .With("limit", 100);

Console.WriteLine(first.Equals(second)); // True

// The same number of another type is another value.
var number = InternalMetadata.Empty.With("limit", 100);
var longNumber = InternalMetadata.Empty.With("limit", 100L);

Console.WriteLine(number.Equals(longNumber)); // False
```


## Equals(Object)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.cs#L102" target="_blank">InternalMetadata.cs</a>

Determines whether the specified object is a [InternalMetadata](InternalMetadata.md) that is equal to the current one.

```csharp
public override bool Equals(object? obj);
```

### Parameters
#### `obj` [Object](https://learn.microsoft.com/dotnet/api/system.object)
The object to compare with the current instance.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the specified object is an item that is equal to the current one, as [Equals(InternalMetadata)](#equalsinternalmetadata) defines it; otherwise, `false`.

## See Also
* [InternalMetadata](InternalMetadata.md)
* [GetHashCode()](InternalMetadata_GetHashCode.md)
* [Error.Equals(Error)](../Error/Error_Equals.md)
