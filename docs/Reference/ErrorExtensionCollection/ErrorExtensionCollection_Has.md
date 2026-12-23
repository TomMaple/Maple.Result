# ErrorExtensionCollection.Has&lt;T&gt;() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/ErrorExtensionCollection.cs#L212" target="_blank">ErrorExtensionCollection.cs</a>

Determines whether [TryGet&lt;T&gt;(T)](ErrorExtensionCollection_TryGet.md) returns an item of the type `T`.

```csharp
public bool Has<T>()
    where T : class, IErrorExtension<T>;
```

### Type Parameters
#### `T`
The type of the extension item.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the collection has an item of the type that can be read; otherwise, `false`.

## Remarks
It is the same check as [TryGet&lt;T&gt;(T)](ErrorExtensionCollection_TryGet.md) without the item: an unresolved entry or the raw members are read to give the answer. To use the item, call [TryGet&lt;T&gt;(T)](ErrorExtensionCollection_TryGet.md) instead of both.

## See Also
* [ErrorExtensionCollection](ErrorExtensionCollection.md)
* [TryGet&lt;T&gt;(T)](ErrorExtensionCollection_TryGet.md)
* [Error.Has&lt;T&gt;()](../Error/Error_Has.md)
