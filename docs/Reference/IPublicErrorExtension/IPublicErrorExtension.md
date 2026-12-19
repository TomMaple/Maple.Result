# IPublicErrorExtension Interface
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/IPublicErrorExtension.cs" target="_blank">IPublicErrorExtension.cs</a>

An extension item of an [Error](../Error/Error.md) that a response may carry: it gives the members that are written for it.

```csharp
public interface IPublicErrorExtension : IErrorExtension
```

Derived [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md)

Implements [IErrorExtension](../IErrorExtension/IErrorExtension.md)

## Examples
```csharp
foreach (var item in error.Extensions)
{
    if (item is not IPublicErrorExtension publicItem)
        continue;

    foreach (var (name, value) in publicItem.GetMembers())
        WriteMember(name, value);
}
```

## Remarks
A package that writes a response (e.g., problem details, RFC 9457) writes the members of every item that implements this interface, **without knowing its type**. An item that does not implement it never reaches a response this way.

An item type does not implement this interface directly, but [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md) or [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md).

## Methods
| Name | Description |
| ---- | ----------- |
| [GetMembers()](IPublicErrorExtension_GetMembers.md) | Returns the members that are written for the item, by their names. |
| [Write()](../IErrorExtension/IErrorExtension_Write.md) | Returns the value of the item as a text, in a format that the item chooses. (Inherited from [IErrorExtension](../IErrorExtension/IErrorExtension.md)) |

## See Also
* [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md)
* [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md)
* [Extension items of problem details](../../problem-details.md#extension-items-extension-members)
