# IErrorExtension&lt;TSelf&gt; Interface
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/IErrorExtension.cs" target="_blank">IErrorExtension.cs</a>

An extension item of an [Error](../Error/Error.md) of the type `TSelf`, which can be read back from its written value.

```csharp
public interface IErrorExtension<TSelf> : IErrorExtension
```

### Type Parameters
#### `TSelf`
The type that implements the interface: a class that implements `IErrorExtension<TSelf>` (`where TSelf : class, IErrorExtension<TSelf>`).

Derived [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md)

Implements [IErrorExtension](../IErrorExtension/IErrorExtension.md)

## Examples
An item with a format of its own is shown in [IErrorExtension.Write()](../IErrorExtension/IErrorExtension_Write.md#examples). An item that is written as JSON is shown in [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md#examples).

## Remarks
An error holds **at most one item of a type**. Add an item with [Error.With&lt;T&gt;(T)](../Error/Error_With.md) or [ErrorBuilder.Set&lt;T&gt;(T)](../ErrorBuilder/ErrorBuilder_Set.md), and read it with [Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md).

* **An item that implements only this interface is internal:** it stays in the error for the code of the service, and no response carries it. An item that a response may carry implements [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md).
* **The type is a sealed class or record:** an item is stored and found by `TSelf`, not by the type of the instance.
* **The name of the type, with its namespace, identifies the item between .NET processes** ([ErrorExtensionCollection.GetTypeName&lt;T&gt;()](../ErrorExtensionCollection/ErrorExtensionCollection_GetTypeName.md)). Renaming the type or moving it to another namespace breaks the reading of the items that were written before.

Choose the interface by what the item is for:

| The item | Implements | To write |
| -------- | ---------- | -------- |
| stays in the service | [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md) | `Write`, `TryRead` |
| may be carried by a response | [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md) | `Write`, `TryRead`, `MemberName`, `GetValue`, `TryReadValue` |

## Methods
| Name | Description |
| ---- | ----------- |
| [TryRead(String, TSelf)](IErrorExtensionT_TryRead.md) | Creates an item from the text that [Write()](../IErrorExtension/IErrorExtension_Write.md) returned. |
| [Write()](../IErrorExtension/IErrorExtension_Write.md) | Returns the value of the item as a text, in a format that the item chooses. (Inherited from [IErrorExtension](../IErrorExtension/IErrorExtension.md)) |

## See Also
* [IErrorExtension](../IErrorExtension/IErrorExtension.md)
* [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md)
* [Error.Extensions](../Error/Error_Extensions.md)
