# MetadataTypeRegistry.IsReadOnly Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/MetadataTypeRegistry.cs#L56" target="_blank">MetadataTypeRegistry.cs</a>

Gets a value indicating whether the registry can no longer be changed.

```csharp
public bool IsReadOnly { get; }
```

### Property Value
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` after the registry was first used to write or read values, or after [MakeReadOnly()](MetadataTypeRegistry_MakeReadOnly.md); otherwise, `false`.

## See Also
* [MetadataTypeRegistry](MetadataTypeRegistry.md)
