# InternalMetadata.Write() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.cs#L200" target="_blank">InternalMetadata.cs</a>

Writes the item as a text: a JSON object of the values, in the ordinal order of their keys.

```csharp
public string Write();
```

### Returns
[String](https://learn.microsoft.com/dotnet/api/system.string)

The text, which [TryRead(String, InternalMetadata)](InternalMetadata_TryRead.md) reads back as the same values.

## Remarks
It is the method of [IErrorExtension](../IErrorExtension/IErrorExtension.md) that a serializer calls to write the item for another .NET process.

The text has the type of each value, so that [TryRead(String, InternalMetadata)](InternalMetadata_TryRead.md) gives values of the same types:

* **`null`, a `String` and a `Boolean`** are written as JSON holds them: `null`, `"reports"`, `true`.
* **A `Char`, a number, a date, a time, a `TimeSpan` and a `Guid`** are written as an object with the full name of the type and the text of the value in one invariant format, e.g., `{"$type":"System.Int32","$text":"100"}`, `{"$type":"System.DateOnly","$text":"2026-12-18"}` and `{"$type":"System.DateTimeOffset","$text":"2026-12-18T09:30:00+01:00"}`. A `Decimal` keeps its scale (`12.50`), and a `Single` or a `Double` that is not a number is written as its name (`NaN`, `Infinity`).
* **A list and a dictionary with text keys** are written as an array and an object of values that are written the same way; the members of an object are in the ordinal order of their names. The type of the collection is not written.
* **A dictionary that has the key `$type` or `$members`** is written in a wrapper, `{"$members":{…}}`, so that it is not read as a value with its type.
* **A `JsonElement`** is written as its JSON, so a number in it has no type.
* **A value of a type that is not written** is left out, and so is a list or a dictionary that holds one, or that is nested deeper than 64 levels. See [InternalMetadata](InternalMetadata.md#values) for the types that are written.

The names `$type` and `$text` are those of the entry of an extension item in a serialized error. A type name is only compared with the names of the types above: it is never turned into a type.

Items with the same keys (in the same spelling) and the same written values write the same text, whatever the order in which the values were added.

## Examples
```csharp
var item = InternalMetadata.Empty
    .With("unit", "reports")
    .With("limit", 100)
    .With("when", new DateOnly(2026, 12, 18))
    .With("version", new Version(1, 2)); // not written

Console.WriteLine(item.Write());
// {"limit":{"$type":"System.Int32","$text":"100"},"unit":"reports","when":{"$type":"System.DateOnly","$text":"2026-12-18"}}
```

## See Also
* [InternalMetadata](InternalMetadata.md)
* [InternalMetadataExtensions](../InternalMetadataExtensions/InternalMetadataExtensions.md)
