# IErrorExtension Interface
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/IErrorExtension.cs" target="_blank">IErrorExtension.cs</a>

An extension item of an [Error](../Error/Error.md): data of a type of its own that the error carries besides its category and the members of RFC 9457.

```csharp
public interface IErrorExtension
```

Derived [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md), [IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md)

## Remarks
This is the type that an [ErrorExtensionCollection](../ErrorExtensionCollection/ErrorExtensionCollection.md) holds and enumerates, for the code that handles the items of an error without knowing their types.

An item type does not implement this interface directly, but one of the generic ones, which add the way back from the written value:

| The item | Implements | To write |
| -------- | ---------- | -------- |
| stays in the service | [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md) | `Write`, `TryRead` |
| may be carried by a response | [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md) | `Write`, `TryRead`, `MemberName`, `GetValue`, `TryReadValue` |

An item **does not change** once it is part of an error: its written value is read once and kept, for the equality and the hash code of the error. A sealed record with read-only members is the simplest way to write one.

## Methods
| Name | Description |
| ---- | ----------- |
| [Write()](IErrorExtension_Write.md) | Returns the value of the item as a text, in a format that the item chooses. |

## See Also
* [Error.Extensions](../Error/Error_Extensions.md)
* [ErrorExtensionCollection](../ErrorExtensionCollection/ErrorExtensionCollection.md)
* [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md)
