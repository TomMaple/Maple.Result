# ErrorBuilder.Remove&lt;T&gt;() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorBuilder.cs#L353" target="_blank">ErrorBuilder.cs</a>

Removes the extension item of the type `T` from the [Extensions](../Error/Error_Extensions.md) of the error to build.

```csharp
public ErrorBuilder Remove<T>()
    where T : class, IErrorExtension<T>;
```

### Type Parameters
#### `T`
The type of the extension item.

### Returns
[ErrorBuilder](ErrorBuilder.md)

The current instance of the [ErrorBuilder](ErrorBuilder.md) class.

## Remarks
An unresolved entry with the name of the type (an item that was read from another process and not asked for yet) is removed too. An absent item is not an error: the builder is not changed.

An [Error](../Error/Error.md) built earlier, and the error that the builder was created from with [Error.ToBuilder()](../Error/Error_ToBuilder.md), keep their items.

## Examples
```csharp
// Removes the details of the downstream service before the error is returned to the client.
var publicError = downstreamError.ToBuilder()
    .Remove<QuotaDetails>()
    .WithDetail("The service is busy. Try again later.")
    .Build();
```

## See Also
* [ErrorBuilder](ErrorBuilder.md)
* [Set&lt;T&gt;(T)](ErrorBuilder_Set.md)
* [Error.Without&lt;T&gt;()](../Error/Error_Without.md)
