# IPublicErrorExtension&lt;TSelf&gt; Interface
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/IPublicErrorExtension.cs" target="_blank">IPublicErrorExtension.cs</a>

An extension item of an [Error](../Error/Error.md) of the type `TSelf` that a response may carry, which can be read back from its members.

```csharp
public interface IPublicErrorExtension<TSelf> : IPublicErrorExtension, IErrorExtension<TSelf>
```

### Type Parameters
#### `TSelf`
The type that implements the interface: a class that implements `IPublicErrorExtension<TSelf>` (`where TSelf : class, IPublicErrorExtension<TSelf>`).

Derived [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md)

Implements [IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md), [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md), [IErrorExtension](../IErrorExtension/IErrorExtension.md)

## Examples
An item with members and a format of its own is shown in [IPublicErrorExtension.GetMembers()](../IPublicErrorExtension/IPublicErrorExtension_GetMembers.md#examples). An item whose members are its JSON implements [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md) instead, which needs no code.

## Remarks
The item has two representations, each with its way back:

| For | Written by | Read by |
| --- | ---------- | ------- |
| a response (e.g., problem details) | [GetMembers()](../IPublicErrorExtension/IPublicErrorExtension_GetMembers.md) | [TryReadMembers(IReadOnlyDictionary&lt;String, Object&gt;, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryReadMembers.md) |
| another .NET process | [Write()](../IErrorExtension/IErrorExtension_Write.md) | [TryRead(String, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryRead.md) |

**The interface makes `TryReadMembers` mandatory:** [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md) has an implementation that reads nothing, and a public item has to read the members that it writes, so the type does not compile without the method. The values that it gets come from another service: a value can be missing or of another type (e.g., a [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) where the item wrote a number), and the method does not throw.

## Methods
| Name | Description |
| ---- | ----------- |
| [GetMembers()](../IPublicErrorExtension/IPublicErrorExtension_GetMembers.md) | Returns the members that are written for the item, by their names. (Inherited from [IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md)) |
| [TryRead(String, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryRead.md) | Creates an item from the text that [Write()](../IErrorExtension/IErrorExtension_Write.md) returned. (Inherited from [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md)) |
| [TryReadMembers(IReadOnlyDictionary&lt;String, Object&gt;, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryReadMembers.md) | Creates an item from the members that [GetMembers()](../IPublicErrorExtension/IPublicErrorExtension_GetMembers.md) returned. (Declared by [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md); abstract in this interface) |
| [Write()](../IErrorExtension/IErrorExtension_Write.md) | Returns the value of the item as a text, in a format that the item chooses. (Inherited from [IErrorExtension](../IErrorExtension/IErrorExtension.md)) |

## See Also
* [IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md)
* [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md)
* [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md)
