# Error.Without&lt;T&gt;() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/Error.cs#L272" target="_blank">Error.cs</a>

Returns a copy of the [Error](Error.md) without the extension item of the type `T`.

```csharp
public Error Without<T>()
    where T : class, IErrorExtension<T>;
```

### Type Parameters
#### `T`
The type of the extension item.

### Returns
[Error](Error.md)

A new instance of the [Error](Error.md) record without the item. If the error has no item of the type, the returned copy is equal to the current instance, which is not modified.

## Remarks
An unresolved entry with the name of the type (an item that was read from another process and not asked for yet) is removed too. The [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md) are not changed.

To remove several items, use [ToBuilder()](Error_ToBuilder.md) and [ErrorBuilder.Remove&lt;T&gt;()](../ErrorBuilder/ErrorBuilder_Remove.md).

## Examples
```csharp
// Removes the details of the downstream service before the error is returned to the client.
var publicError = downstreamError.Without<QuotaDetails>();
```

## See Also
* [Extensions](Error_Extensions.md)
* [With&lt;T&gt;(T)](Error_With.md)
* [ErrorBuilder.Remove&lt;T&gt;()](../ErrorBuilder/ErrorBuilder_Remove.md)
