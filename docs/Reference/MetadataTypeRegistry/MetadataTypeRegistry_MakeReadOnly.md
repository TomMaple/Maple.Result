# MetadataTypeRegistry.MakeReadOnly() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/MetadataTypeRegistry.cs#L82" target="_blank">MetadataTypeRegistry.cs</a>

Makes the registry read-only. Nothing happens if it is read-only already.

```csharp
public void MakeReadOnly();
```

## Remarks
The first use of the registry does the same. Call the method to find a registration that comes too late already when the application starts.

## See Also
* [MetadataTypeRegistry](MetadataTypeRegistry.md)
