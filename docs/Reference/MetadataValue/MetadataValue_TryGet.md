# MetadataValue.TryGet&lt;T&gt;(T) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.cs#L337" target="_blank">MetadataValue.cs</a>

Reads the value as the specified type.

```csharp
public bool TryGet<T>(out T value);
```

### Type Parameters
#### `T`
The type to read the value as.

### Parameters
#### `value` T
When this method returns, the value that was read; the default of `T` if the value cannot be read as a `T`.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the value was read as a `T`; otherwise, `false`. This method never throws.

## Remarks
What a value is read as depends on its [Kind](MetadataValue_Kind.md):

| Kind | Read as |
| ---- | ------- |
| `Boolean` | `Boolean` |
| `Number` | Any numeric type that holds the number without a loss: `Byte`, `SByte`, `Int16`, `UInt16`, `Int32`, `UInt32`, `Int64`, `UInt64` and `Decimal`. `100` is read as an `Int32`, an `Int64` or a `Decimal`, but `2.5` is not read as an `Int32`, and `300` is not read as a `Byte`. A `Single` or a `Double` gets the nearest number that it can hold. |
| `String` | `String`, and the type whose invariant format the text has: `Char` (one character), `DateTimeOffset` (with an offset or `Z`), `DateTime`, `DateOnly`, `TimeOnly`, `TimeSpan` and `Guid`. The texts `NaN`, `Infinity` and `-Infinity` are read as a `Single` or a `Double`. |
| `List` | `IReadOnlyList<MetadataValue>` |
| `Object` | `IReadOnlyDictionary<String, MetadataValue>` |
| any, also `Null` | `MetadataValue` |

A value type is also read as its nullable form (e.g., an `Int32` as a `Nullable<Int32>`).

* **A number is never read as a text, and a text of digits never as a number.** The one who writes a value chooses its kind.
* **A value that holds nothing** is read only as a [MetadataValue](MetadataValue.md).
* **No other type is read:** not an `Object`, an interface (other than the two above), an array or an enum. Read an enum from its number or its name:

  ```csharp
  if (value.TryGet<string>(out var name) && Enum.TryParse<Unit>(name, out var unit))
      …
  ```

The same types are read before and after the error was written and read by another process, as a value is held in the form in which it is written.

## Examples
```csharp
MetadataValue limit = 100;

limit.TryGet<int>(out var number);       // true: 100
limit.TryGet<long>(out var longNumber);  // true: 100
limit.TryGet<byte?>(out var small);      // true: 100
limit.TryGet<string>(out var text);      // false

MetadataValue expires = new DateTimeOffset(2026, 12, 31, 0, 0, 0, TimeSpan.Zero);

expires.TryGet<DateTimeOffset>(out var moment); // true
expires.TryGet<string>(out var written);        // true: 2026-12-31T00:00:00+00:00
```

## See Also
* [MetadataValue](MetadataValue.md)
* [MetadataValueKind](../MetadataValueKind.md)
* [MetadataExtensions.TryGetMetadata](../MetadataExtensions/MetadataExtensions_TryGetMetadata.md)
