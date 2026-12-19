# MetadataValue.Null Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.cs#L137" target="_blank">MetadataValue.cs</a>

Gets the value that holds nothing.

```csharp
public static MetadataValue Null { get; }
```

### Property Value
[MetadataValue](../MetadataValue/MetadataValue.md)

The value of the kind [MetadataValueKind.Null](../MetadataValueKind.md), which is also the default of a [MetadataValue](MetadataValue.md) (`default(MetadataValue)`).

## Remarks
A `null` text converts to this value. A nullable value type does not convert implicitly; name the value for its `null`:

```csharp
int? limit = GetLimit();

error = error.WithMetadata("limit", limit ?? MetadataValue.Null);
```

In a response, the value is written as the JSON `null`.

## See Also
* [MetadataValue](MetadataValue.md)
* [MetadataValueKind.Null](../MetadataValueKind.md)
