# InternalMetadata.Write() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.cs#L180" target="_blank">InternalMetadata.cs</a>

Writes the item as a text: a JSON object of the values, in the ordinal order of their keys.

```csharp
public string Write();
```

### Returns
[String](https://learn.microsoft.com/dotnet/api/system.string)

The text, which [TryRead(String, InternalMetadata)](InternalMetadata_TryRead.md) reads back as plain values.

## Remarks
It is the method of [IErrorExtension](../IErrorExtension/IErrorExtension.md) that a serializer calls to write the item for another .NET process.

* **A number** is written with its digits, and a `Decimal` keeps its scale (`12.50`).
* **A `Char`, a date, a time, a `TimeSpan` and a `Guid`** are written as a text in one invariant format, e.g., `2026-12-18` for a `DateOnly` and `2026-12-18T09:30:00+01:00` for a `DateTimeOffset`. A `Single` or a `Double` that is not a number (`NaN`, `Infinity`) is written as its name.
* **A list and a dictionary with text keys** are written as an array and an object; the members of an object are in the ordinal order of their names.
* **A value of a type that is not written** is left out, and so is a list or a dictionary that holds one, or that is nested deeper than 64 levels. See [InternalMetadata](InternalMetadata.md#values) for the types that are written.

Items with the same keys (in the same spelling) and the same written values write the same text, whatever the order in which the values were added.

## Examples
```csharp
var item = InternalMetadata.Empty
    .With("unit", "reports")
    .With("limit", 100)
    .With("when", new DateOnly(2026, 12, 18))
    .With("version", new Version(1, 2)); // not written

Console.WriteLine(item.Write()); // {"limit":100,"unit":"reports","when":"2026-12-18"}
```

## See Also
* [InternalMetadata](InternalMetadata.md)
* [InternalMetadataExtensions](../InternalMetadataExtensions/InternalMetadataExtensions.md)
