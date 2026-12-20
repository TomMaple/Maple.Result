# IPublicErrorExtension&lt;TSelf&gt; Interface
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/IPublicErrorExtension.cs" target="_blank">IPublicErrorExtension.cs</a>

An extension item of an [Error](../Error/Error.md) of the type `TSelf` that the output of a service may carry, which can be read back from its value.

```csharp
public interface IPublicErrorExtension<TSelf> : IPublicErrorExtension, IErrorExtension<TSelf>
```

### Type Parameters
#### `TSelf`
The type that implements the interface: a class that implements `IPublicErrorExtension<TSelf>` (`where TSelf : class, IPublicErrorExtension<TSelf>`).

Derived [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md)

Implements [IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md), [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md), [IErrorExtension](../IErrorExtension/IErrorExtension.md)

## Examples
An item with a value and a format of its own is shown in [IPublicErrorExtension.GetValue()](../IPublicErrorExtension/IPublicErrorExtension_GetValue.md#examples). An item whose value is its JSON implements [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md) instead, which needs no code.

## Remarks
The item has two representations, each with its way back:

| For | Written by | Read by |
| --- | ---------- | ------- |
| an output (e.g., problem details) | [MemberName](IPublicErrorExtensionT_MemberName.md) and [GetValue()](../IPublicErrorExtension/IPublicErrorExtension_GetValue.md) | [TryReadValue(Object, TSelf)](IPublicErrorExtensionT_TryReadValue.md) |
| another .NET process | [Write()](../IErrorExtension/IErrorExtension_Write.md) | [TryRead(String, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryRead.md) |

**The name is declared once, as a static property.** A library that builds an output reads it from the item ([IPublicErrorExtension.MemberName](../IPublicErrorExtension/IPublicErrorExtension_MemberName.md), which this interface implements). The code that reads a response uses it before an item exists: [Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md) hands the item the value of the raw member that has its name.

## Properties
| Name | Description |
| ---- | ----------- |
| [MemberName](IPublicErrorExtensionT_MemberName.md) | Gets the name that the items of the type suggest for their value. |

## Methods
| Name | Description |
| ---- | ----------- |
| [GetValue()](../IPublicErrorExtension/IPublicErrorExtension_GetValue.md) | Returns the value of the item. (Inherited from [IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md)) |
| [TryRead(String, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryRead.md) | Creates an item from the text that [Write()](../IErrorExtension/IErrorExtension_Write.md) returned. (Inherited from [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md)) |
| [TryReadValue(Object, TSelf)](IPublicErrorExtensionT_TryReadValue.md) | Creates an item from the value that [GetValue()](../IPublicErrorExtension/IPublicErrorExtension_GetValue.md) returned. |
| [Write()](../IErrorExtension/IErrorExtension_Write.md) | Returns the value of the item as a text, in a format that the item chooses. (Inherited from [IErrorExtension](../IErrorExtension/IErrorExtension.md)) |

## See Also
* [IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md)
* [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md)
* [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md)
