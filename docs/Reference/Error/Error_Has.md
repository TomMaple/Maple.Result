# Error.Has&lt;T&gt;() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/Error.cs#L210" target="_blank">Error.cs</a>

Determines whether [TryGet&lt;T&gt;(T)](Error_TryGet.md) returns an extension item of the type `T`.

```csharp
public bool Has<T>()
    where T : class, IErrorExtension<T>;
```

### Type Parameters
#### `T`
The type of the extension item.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the error has an item of the type that can be read; otherwise, `false`.

## Remarks
It is the same check as [TryGet&lt;T&gt;(T)](Error_TryGet.md) without the item: for an error that was read from another process or from a response, the item is read to give the answer, and an entry of the type whose value cannot be read gives `false`. To use the item, call [TryGet&lt;T&gt;(T)](Error_TryGet.md) instead of both.

## Examples
```csharp
if (error.Has<QuotaDetails>())
    logger.LogWarning("A quota was exceeded: {Title}", error.Title);
```

## See Also
* [Extensions](Error_Extensions.md)
* [TryGet&lt;T&gt;(T)](Error_TryGet.md)
* [ErrorExtensionCollection.Has&lt;T&gt;()](../ErrorExtensionCollection/ErrorExtensionCollection_Has.md)
