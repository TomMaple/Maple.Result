# ErrorExtensionEntry.IsUnresolved Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/ErrorExtensionEntry.cs#L68" target="_blank">ErrorExtensionEntry.cs</a>

Gets a value indicating whether the entry has no item: only the name of a type and the written value, as they were read.

```csharp
public bool IsUnresolved { get; }
```

### Property Value
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the entry is unresolved; otherwise, `false`. When it is `false`, [Item](ErrorExtensionEntry_Item.md) is not `null`.

## See Also
* [ErrorExtensionEntry](ErrorExtensionEntry.md)
* [Item](ErrorExtensionEntry_Item.md)
