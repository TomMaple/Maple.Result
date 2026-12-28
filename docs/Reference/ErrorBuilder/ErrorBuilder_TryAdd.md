# ErrorBuilder.TryAdd&lt;T&gt;(T) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorBuilder.cs#L477" target="_blank">ErrorBuilder.cs</a>

Adds the specified extension item to the [Extensions](../Error/Error_Extensions.md) of the error to build, unless they have an entry of its type.

```csharp
public bool TryAdd<T>(T item)
    where T : class, IErrorExtension<T>;
```

### Type Parameters
#### `T`
The type of the extension item.

### Parameters
#### `item` T
The item to add.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the item was added; `false` if there is an item of the type, or an unresolved entry with the name of the type, which is kept.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `item` is `null`.

## Remarks
Use it for a default that must not replace what another layer has set. It returns a value instead of the builder, so it ends a chain of calls. To replace the item, use [Set&lt;T&gt;(T)](ErrorBuilder_Set.md).

A public item takes the place of the raw member that has its name ([MemberName](../IPublicErrorExtensionT/IPublicErrorExtensionT_MemberName.md)), which is removed from the [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md). An item that is only in that member does not count as an item of the type, so ask for it with [Error.Has&lt;T&gt;()](../Error/Error_Has.md) first if it must be kept.

## Examples
```csharp
var builder = error.ToBuilder();

// Keeps the quota that the downstream service reported, if there is one, also when it is only in the raw members.
if (!error.Has<QuotaDetails>())
    builder.TryAdd(new QuotaDetails(Limit: 100, Remaining: 0));

var result = builder.Build();
```

## See Also
* [ErrorBuilder](ErrorBuilder.md)
* [Set&lt;T&gt;(T)](ErrorBuilder_Set.md)
* [Update&lt;T&gt;(Func&lt;T, T&gt;)](ErrorBuilder_Update.md)
