# MetadataValue.Equality(MetadataValue, MetadataValue) Operator
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.cs#L353" target="_blank">MetadataValue.cs</a>

Determines whether two values are equal: of the same kind, with the same content.

```csharp
public static bool operator ==(MetadataValue left, MetadataValue right);
```

### Parameters
#### `left` [MetadataValue](../MetadataValue/MetadataValue.md)
The first value.

#### `right` [MetadataValue](../MetadataValue/MetadataValue.md)
The second value.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the values are equal, as [Equals(MetadataValue)](MetadataValue_Equals.md#equalsmetadatavalue) defines it; otherwise, `false`.

## Remarks
Both operands have to be values, so a literal is converted first: `value == 100` compares the value with the number `100`, and `value == "100"` with the text `100`.

## Examples
```csharp
if (error.GetMetadata().TryGetValue("unit", out var unit) && unit == "reports")
    …
```

## See Also
* [MetadataValue](MetadataValue.md)
* [Equals(MetadataValue)](MetadataValue_Equals.md#equalsmetadatavalue)
* [Inequality(MetadataValue, MetadataValue)](MetadataValue_Inequality.md)
