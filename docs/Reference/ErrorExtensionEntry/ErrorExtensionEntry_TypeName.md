# ErrorExtensionEntry.TypeName Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/ErrorExtensionEntry.cs#L83" target="_blank">ErrorExtensionEntry.cs</a>

Gets the name of the type of the item, with its namespace (e.g., `MyApp.Reports.QuotaDetails`).

```csharp
public string TypeName { get; }
```

### Property Value
[String](https://learn.microsoft.com/dotnet/api/system.string)

The name of the type, as [ErrorExtensionCollection.GetTypeName&lt;T&gt;()](../ErrorExtensionCollection/ErrorExtensionCollection_GetTypeName.md) returns it. Never `null` or empty.

## Remarks
The name identifies the item between .NET processes. It is only compared with the names of the types that the code asks for; it is never turned into a type.

## See Also
* [ErrorExtensionEntry](ErrorExtensionEntry.md)
* [ErrorExtensionCollection.GetTypeName&lt;T&gt;()](../ErrorExtensionCollection/ErrorExtensionCollection_GetTypeName.md)
