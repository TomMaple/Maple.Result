# MetadataValueKind Enum
## Definition
Namespace: [Maple.Results](namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValueKind.cs" target="_blank">MetadataValueKind.cs</a>

Specifies what a [MetadataValue](MetadataValue/MetadataValue.md) holds.

```csharp
public enum MetadataValueKind
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → MetadataValueKind

## Remarks
The kinds are those of a JSON value, as a [MetadataValue](MetadataValue/MetadataValue.md) holds what JSON holds.

## Fields
| Name    | Value | Description |
| ------- | ----- | ----------- |
| Null    | 0     | No value: the JSON `null`, and the default of a [MetadataValue](MetadataValue/MetadataValue.md). |
| Boolean | 1     | `true` or `false`. |
| Number  | 2     | A number: an integer, or a number with a fraction or an exponent. |
| String  | 3     | A text. A character, a date, a time, a duration and an identifier are texts too. |
| List    | 4     | A list of values, in their order. |
| Object  | 5     | An object: values by the names of its members. |

## See Also
* [MetadataValue](MetadataValue/MetadataValue.md)
* [MetadataValue.Kind](MetadataValue/MetadataValue_Kind.md)
