# ErrorExtensionCollection Class
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/ErrorExtensionCollection.cs" target="_blank">ErrorExtensionCollection.cs</a>

The extension items of an [Error](../Error/Error.md): at most one item of a type, in the order in which they were added.

```csharp
public sealed class ErrorExtensionCollection : IEnumerable<IErrorExtension>, IEquatable<ErrorExtensionCollection>
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → ErrorExtensionCollection

Implements [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)&lt;[IErrorExtension](../IErrorExtension/IErrorExtension.md)&gt;, [IEquatable](https://learn.microsoft.com/dotnet/api/system.iequatable-1)&lt;[ErrorExtensionCollection](ErrorExtensionCollection.md)&gt;

## Examples
A library that builds an output from an error reads the suggested name and the value of every public item, without knowing its type:

```csharp
foreach (var item in error.Extensions)
{
    if (item is not IPublicErrorExtension publicItem)
        continue;

    WriteMember(publicItem.MemberName, publicItem.GetValue());
}
```

## Remarks
It is the value of [Error.Extensions](../Error/Error_Extensions.md). It has no public constructor: an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) creates it.

### What it holds
* **Items:** the objects that the code added, each of a type that implements [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md). Enumerating the collection gives them, as [IErrorExtension](../IErrorExtension/IErrorExtension.md).
* **Unresolved entries:** the items that were read from another .NET process and that no code has asked for yet, or whose type this process does not know. Each has only the name of its type and its written value; see [Entries](ErrorExtensionCollection_Entries.md).
* **Raw members:** the members of a problem details object (e.g., the body of a response of another service) that are not standard members, as they were read; see [RawMembers](ErrorExtensionCollection_RawMembers.md).

[TryGet&lt;T&gt;(T)](ErrorExtensionCollection_TryGet.md) looks for an item in all three.

### Immutability
The collection is immutable. Use [Error.With&lt;T&gt;(T)](../Error/Error_With.md) and [Error.Without&lt;T&gt;()](../Error/Error_Without.md) to obtain an error with other items, or an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) to change several.

### Equality
Two collections are equal when they have entries of the same type names with the same written values, in any order, and equal raw members. See [Equals(ErrorExtensionCollection)](ErrorExtensionCollection_Equals.md#equalserrorextensioncollection).

## Properties
| Name | Description |
| ---- | ----------- |
| [Empty](ErrorExtensionCollection_Empty.md) | Gets the collection without any entry or raw member. |
| [Entries](ErrorExtensionCollection_Entries.md) | Gets every entry of the collection: the items and the unresolved entries. |
| [RawMembers](ErrorExtensionCollection_RawMembers.md) | Gets the members of a problem details object that are not standard members, as they were read. |

## Methods
| Name | Description |
| ---- | ----------- |
| [Equals(ErrorExtensionCollection)](ErrorExtensionCollection_Equals.md#equalserrorextensioncollection) | Determines whether the specified collection has the same entries and raw members as the current one. |
| [Equals(Object)](ErrorExtensionCollection_Equals.md#equalsobject) | Determines whether the specified object is a collection that is equal to the current one. |
| [GetEnumerator()](ErrorExtensionCollection_GetEnumerator.md) | Returns an enumerator of the items, in the order of addition. |
| [GetHashCode()](ErrorExtensionCollection_GetHashCode.md) | Returns a hash code consistent with [Equals(ErrorExtensionCollection)](ErrorExtensionCollection_Equals.md#equalserrorextensioncollection). |
| [GetTypeName&lt;T&gt;()](ErrorExtensionCollection_GetTypeName.md) | Returns the name that identifies an item type between .NET processes. |
| [Has&lt;T&gt;()](ErrorExtensionCollection_Has.md) | Determines whether the collection has an item of the specified type that can be read. |
| [TryGet&lt;T&gt;(T)](ErrorExtensionCollection_TryGet.md) | Gets the item of the specified type. |

## See Also
* [Error.Extensions](../Error/Error_Extensions.md)
* [ErrorExtensionEntry](../ErrorExtensionEntry/ErrorExtensionEntry.md)
* [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md)
* [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)
