# ErrorExtensionCollection.GetTypeName&lt;T&gt;() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/ErrorExtensionCollection.cs#L201" target="_blank">ErrorExtensionCollection.cs</a>

Returns the name that identifies the item type `T` between .NET processes: the name of the type with its namespace.

```csharp
public static string GetTypeName<T>()
    where T : class, IErrorExtension<T>;
```

### Type Parameters
#### `T`
The type of an extension item.

### Returns
[String](https://learn.microsoft.com/dotnet/api/system.string)

The name of the type, as `Type.ToString()` returns it.

## Remarks
| Type | Name |
| ---- | ---- |
| `QuotaDetails` in the namespace `MyApp.Reports` | `MyApp.Reports.QuotaDetails` |
| `QuotaDetails` nested in the class `MyApp.Reports` | `MyApp.Reports+QuotaDetails` |
| `Marker<int>` in the namespace `MyApp` | ``MyApp.Marker`1[System.Int32]`` |

It is the [TypeName](../ErrorExtensionEntry/ErrorExtensionEntry_TypeName.md) of the entry of an item, which a converter writes next to the written value.

* **The name has no assembly and no version,** so an item can move to another assembly.
* **A type that is renamed or moved to another namespace gets another name:** an item that was written before is no longer found by it. Treat the name of an item type as a part of the contract between the services that exchange it.
* **The name is only compared,** with the names of the types that the code asks for. It is never turned into a type, so a name in a payload cannot make the process load or create a type.

## Examples
```csharp
var typeName = ErrorExtensionCollection.GetTypeName<QuotaDetails>(); // "MyApp.Reports.QuotaDetails"
```

## See Also
* [ErrorExtensionCollection](ErrorExtensionCollection.md)
* [ErrorExtensionEntry.TypeName](../ErrorExtensionEntry/ErrorExtensionEntry_TypeName.md)
* [ErrorBuilder.SetUnresolved(String, String)](../ErrorBuilder/ErrorBuilder_SetUnresolved.md)
