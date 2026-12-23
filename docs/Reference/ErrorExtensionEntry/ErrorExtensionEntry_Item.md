# ErrorExtensionEntry.Item Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/ErrorExtensionEntry.cs#L73" target="_blank">ErrorExtensionEntry.cs</a>

Gets the item of the entry.

```csharp
public IErrorExtension? Item { get; }
```

### Property Value
[IErrorExtension](../IErrorExtension/IErrorExtension.md)

The item, or `null` when the entry is unresolved ([IsUnresolved](ErrorExtensionEntry_IsUnresolved.md)).

## See Also
* [ErrorExtensionEntry](ErrorExtensionEntry.md)
* [IsUnresolved](ErrorExtensionEntry_IsUnresolved.md)
