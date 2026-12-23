# ErrorExtensionCollection.TryGet&lt;T&gt;(T) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/ErrorExtensionCollection.cs#L246" target="_blank">ErrorExtensionCollection.cs</a>

Gets the item of the type `T`.

```csharp
public bool TryGet<T>(out T? item)
    where T : class, IErrorExtension<T>;
```

### Type Parameters
#### `T`
The type of the extension item.

### Parameters
#### `item` T
When this method returns, the item if the collection has one of the type; otherwise, `null`. It is not `null` when the method returns `true`.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the collection has an item of the type; otherwise, `false`.

## Remarks
The item is looked for in this order:

1. **An item that was added in this process:** the same instance is returned, and nothing is parsed.
1. **An unresolved entry with the name of the type** ([GetTypeName&lt;T&gt;()](ErrorExtensionCollection_GetTypeName.md)): [TryRead(String, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryRead.md) of `T` reads its written value. A value that cannot be read gives `false`: the raw members are not read when there is an entry of the type.
1. **The [RawMembers](ErrorExtensionCollection_RawMembers.md),** if there are any and there is no entry of the type: a public item is read from the member that has its name, with [TryReadValue(Object, TSelf)](../IPublicErrorExtensionT/IPublicErrorExtensionT_TryReadValue.md) of `T`, and [Metadata](../Metadata/Metadata.md) from all of them. An item that is not public is not read from them.

An entry stays unresolved, and the raw members stay as they are: the item is read again on every call, so keep it rather than asking for it again.

A value that cannot be read gives `false`; this method does not throw for it. An exception that the reading method of an item type throws is not caught.

## See Also
* [ErrorExtensionCollection](ErrorExtensionCollection.md)
* [Has&lt;T&gt;()](ErrorExtensionCollection_Has.md)
* [Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md)
