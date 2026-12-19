# IErrorExtension&lt;TSelf&gt;.TryReadMembers(IReadOnlyDictionary&lt;String, Object&gt;, TSelf) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/IErrorExtension.cs#L88" target="_blank">IErrorExtension.cs</a>

Creates an item from the members of a problem details object that no item has claimed.

```csharp
public static virtual bool TryReadMembers(IReadOnlyDictionary<string, object?> members, out TSelf? item);
```

### Parameters
#### `members` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;
The members, by their names; e.g., those of the body of a response of another service ([ErrorExtensionCollection.RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md)).

#### `item` TSelf
When this method returns, the item if the `members` hold it; otherwise, `null`. It is not `null` when the method returns `true`.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the item was read; otherwise, `false`.

## Remarks
[Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md) calls it for an error that has raw members and no entry of the type.

* **The implementation of this interface returns `false`:** an item that is not public writes no members, so it reads none.
* **A public item implements it** ([IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md)): it reads the members that its [GetMembers()](../IPublicErrorExtension/IPublicErrorExtension_GetMembers.md) returns. An item that is written as JSON gets it from [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md).
* **This method does not throw:** the values come from another service, so a value can be missing or of another type.

## See Also
* [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md)
* [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md)
* [IPublicErrorExtension.GetMembers()](../IPublicErrorExtension/IPublicErrorExtension_GetMembers.md)
* [ErrorBuilder.SetRawMember(String, Object)](../ErrorBuilder/ErrorBuilder_SetRawMember.md)
