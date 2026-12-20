# IPublicErrorExtension Interface
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/IPublicErrorExtension.cs" target="_blank">IPublicErrorExtension.cs</a>

An extension item of an [Error](../Error/Error.md) that the output of a service may carry: it gives a suggested name and a value, and the library that builds the output decides where they go.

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

    WriteMember(publicItem.MemberName, publicItem.GetValue());
}
```

## Remarks
A library that builds an output from an error (e.g., a problem details response, RFC 9457, or the error of another protocol) reads every item that implements this interface, **without knowing its type**. An item that does not implement it never reaches an output this way.

**The item does not decide what the output looks like.** It hands over one value and suggests a name for it. The library may write the value under that name, under a name of its own, or in the place that its format has for it: a package that writes problem details writes the values of [Metadata](../Metadata/Metadata.md) as members of their own, and may write the [ErrorDetails](../ErrorDetails/ErrorDetails.md) in another shape, which it builds from the typed members of the item.

An item type does not implement this interface directly, but [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md) or [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md).

## Properties
| Name | Description |
| ---- | ----------- |
| [MemberName](IPublicErrorExtension_MemberName.md) | Gets the name that the item suggests for its value. |

## Methods
| Name | Description |
| ---- | ----------- |
| [GetValue()](IPublicErrorExtension_GetValue.md) | Returns the value of the item. |
| [Write()](../IErrorExtension/IErrorExtension_Write.md) | Returns the value of the item as a text, in a format that the item chooses. (Inherited from [IErrorExtension](../IErrorExtension/IErrorExtension.md)) |

## See Also
* [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md)
* [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md)
* [Extension items of problem details](../../problem-details.md#extension-items-extension-members)
