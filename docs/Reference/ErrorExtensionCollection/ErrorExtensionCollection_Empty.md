# ErrorExtensionCollection.Empty Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/ErrorExtensionCollection.cs#L69" target="_blank">ErrorExtensionCollection.cs</a>

Gets the collection without any entry or raw member.

```csharp
public static ErrorExtensionCollection Empty { get; }
```

### Property Value
[ErrorExtensionCollection](ErrorExtensionCollection.md)

The empty collection. It is one shared instance: an error without extension items has it as its [Extensions](../Error/Error_Extensions.md).

## See Also
* [ErrorExtensionCollection](ErrorExtensionCollection.md)
* [Error.Extensions](../Error/Error_Extensions.md)
