# ErrorExtensionEntry Class
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/ErrorExtensionEntry.cs" target="_blank">ErrorExtensionEntry.cs</a>

An entry of an [ErrorExtensionCollection](../ErrorExtensionCollection/ErrorExtensionCollection.md): an extension item with the name of its type and its written value, or an unresolved entry, which has only the name and the value that were read.

```csharp
public sealed class ErrorExtensionEntry
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → ErrorExtensionEntry

## Remarks
An entry is what the code that sends an error to another .NET process (e.g., a JSON converter) writes for an item, and what it reads:

* an item that was added in this process has an entry with the [Item](ErrorExtensionEntry_Item.md), and its [Value](ErrorExtensionEntry_Value.md) is written when it is first read;
* an item that was read from another process stays an **unresolved** entry until the code asks for it by its type ([Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md)), and an entry whose type the process does not know is kept and written back as it is.

An entry is immutable and has no public constructor: [ErrorBuilder.Set&lt;T&gt;(T)](../ErrorBuilder/ErrorBuilder_Set.md) and [ErrorBuilder.SetUnresolved(String, String)](../ErrorBuilder/ErrorBuilder_SetUnresolved.md) create it.

## Properties
| Name | Description |
| ---- | ----------- |
| [IsUnresolved](ErrorExtensionEntry_IsUnresolved.md) | Gets a value indicating whether the entry has no item. |
| [Item](ErrorExtensionEntry_Item.md) | Gets the item of the entry. |
| [TypeName](ErrorExtensionEntry_TypeName.md) | Gets the name of the type of the item, with its namespace. |
| [Value](ErrorExtensionEntry_Value.md) | Gets the written value of the item. |

## See Also
* [ErrorExtensionCollection.Entries](../ErrorExtensionCollection/ErrorExtensionCollection_Entries.md)
* [IErrorExtension](../IErrorExtension/IErrorExtension.md)
