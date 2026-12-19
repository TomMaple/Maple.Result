# MetadataValue.Equals Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Determines whether a value is equal to the current [MetadataValue](MetadataValue.md): of the same kind, with the same content.

## Overloads
| Name | Description |
| ---- | ----------- |
| [Equals(MetadataValue)](#equalsmetadatavalue) | Determines whether the specified value is of the same kind and has the same content. |
| [Equals(Object)](#equalsobject) | Determines whether the specified object is a value that is equal to the current one. |


## Equals(MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.cs#L162" target="_blank">MetadataValue.cs</a>

Determines whether the value is equal to another one: of the same kind, with the same content.

```csharp
public bool Equals(MetadataValue other);
```

### Parameters
#### `other` [MetadataValue](../MetadataValue/MetadataValue.md)
The value to compare with the current one.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the values are equal; otherwise, `false`.

### Remarks
* **Texts** are compared character by character, with their case.
* **Numbers** are compared by their digits: `100` is equal to `100L` and to the `Double` `100.0`, whose digits are `100`, but not to the `Decimal` `100.0m`, which keeps its zero (so `1.0m` is not equal to `1.00m` either). A number that was read from JSON keeps the digits of the document. A number is never equal to a text, so `100` is not equal to `"100"`.
* **Lists** are compared item by item, in their order.
* **Objects** are compared member by member, whatever the order of the members; the names are compared with their case.
* A date, a time, a duration and an identifier are texts: two of them are equal when their texts are, e.g., a [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset) of the same moment with another offset is a different value.


## Equals(Object)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.cs#L180" target="_blank">MetadataValue.cs</a>

Determines whether the specified object is a [MetadataValue](MetadataValue.md) that is equal to the current one.

```csharp
public override bool Equals(object? obj);
```

### Parameters
#### `obj` [Object](https://learn.microsoft.com/dotnet/api/system.object)
The object to compare with the current value.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the object is a value that is equal to the current one, as [Equals(MetadataValue)](#equalsmetadatavalue) defines it; otherwise, `false`. An object of another type (e.g., an `Int32`) is never equal.

## See Also
* [MetadataValue](MetadataValue.md)
* [Equality(MetadataValue, MetadataValue)](MetadataValue_Equality.md)
* [GetHashCode()](MetadataValue_GetHashCode.md)
