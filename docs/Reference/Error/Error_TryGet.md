# Error.TryGet&lt;T&gt;(T) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/Error.cs#L230" target="_blank">Error.cs</a>

Gets the extension item of the type `T`.

```csharp
public bool TryGet<T>(out T? item)
    where T : class, IErrorExtension<T>;
```

### Type Parameters
#### `T`
The type of the extension item.

### Parameters
#### `item` T
When this method returns, the item if the error has one of the type; otherwise, `null`. It is not `null` when the method returns `true`.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the error has an item of the type; otherwise, `false`.

## Remarks
The item is found by the type `T` itself, not by a base type or an interface: an error holds at most one item of a type.

* An item that was **added in this process** is returned as the same instance; nothing is parsed.
* An item of an error that was **read from another process or from a response** is read when this method is called, from its written value or from the members of the response. It is read again on every call, so keep the item rather than asking for it again.

A value that cannot be read gives `false`: this method does not throw for it. The steps are described in [ErrorExtensionCollection.TryGet&lt;T&gt;(T)](../ErrorExtensionCollection/ErrorExtensionCollection_TryGet.md).

## Examples
```csharp
if (error.TryGet<QuotaDetails>(out var quota))
    Console.WriteLine($"{quota.Remaining} of {quota.Limit} reports are left.");
```

## See Also
* [Extensions](Error_Extensions.md)
* [Has&lt;T&gt;()](Error_Has.md)
* [With&lt;T&gt;(T)](Error_With.md)
* [ErrorExtensionCollection.TryGet&lt;T&gt;(T)](../ErrorExtensionCollection/ErrorExtensionCollection_TryGet.md)
