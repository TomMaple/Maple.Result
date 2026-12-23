# UnresolvedMetadataValue.TypeName Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/UnresolvedMetadataValue.cs#L50" target="_blank">UnresolvedMetadataValue.cs</a>

Gets the name of the type of the value, with its namespace (e.g., `MyApp.Money`).

```csharp
public string TypeName { get; }
```

### Property Value
[String](https://learn.microsoft.com/dotnet/api/system.string)

The name. It is only compared with the names of the types that are known; it is never turned into a type.

## See Also
* [UnresolvedMetadataValue](UnresolvedMetadataValue.md)
