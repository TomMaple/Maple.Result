# MetadataValue.Kind Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.cs#L132" target="_blank">MetadataValue.cs</a>

Gets what the value holds.

```csharp
public MetadataValueKind Kind { get; }
```

### Property Value
[MetadataValueKind](../MetadataValueKind.md)

The kind of the value: nothing, a boolean, a number, a text, a list or an object.

## Remarks
A character, a date, a time, a duration and an identifier are held as a text, so their kind is [MetadataValueKind.String](../MetadataValueKind.md). A [Single](https://learn.microsoft.com/dotnet/api/system.single) or a [Double](https://learn.microsoft.com/dotnet/api/system.double) that is not finite (`NaN`, `Infinity`, `-Infinity`) is held as a text too.

## Examples
```csharp
MetadataValue limit = 100;
MetadataValue expires = new DateOnly(2026, 12, 31);

Console.WriteLine(limit.Kind);              // Number
Console.WriteLine(expires.Kind);            // String
Console.WriteLine(MetadataValue.Null.Kind); // Null
```

## See Also
* [MetadataValue](MetadataValue.md)
* [MetadataValueKind](../MetadataValueKind.md)
