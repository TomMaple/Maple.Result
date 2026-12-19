# MetadataValue.Inequality(MetadataValue, MetadataValue) Operator
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.cs#L364" target="_blank">MetadataValue.cs</a>

Determines whether two values are different: of another kind, or with another content.

```csharp
public static bool operator !=(MetadataValue left, MetadataValue right);
```

### Parameters
#### `left` [MetadataValue](../MetadataValue/MetadataValue.md)
The first value.

#### `right` [MetadataValue](../MetadataValue/MetadataValue.md)
The second value.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the values are not equal, as [Equals(MetadataValue)](MetadataValue_Equals.md#equalsmetadatavalue) defines it; otherwise, `false`.

## See Also
* [MetadataValue](MetadataValue.md)
* [Equals(MetadataValue)](MetadataValue_Equals.md#equalsmetadatavalue)
* [Equality(MetadataValue, MetadataValue)](MetadataValue_Equality.md)
