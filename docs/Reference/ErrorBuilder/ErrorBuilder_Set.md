# ErrorBuilder.Set&lt;T&gt;(T) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorBuilder.cs#L399" target="_blank">ErrorBuilder.cs</a>

Adds the specified extension item to the [Extensions](../Error/Error_Extensions.md) of the error to build, or replaces the item of its type if there is one.

```csharp
public ErrorBuilder Set<T>(T item)
    where T : class, IErrorExtension<T>;
```

### Type Parameters
#### `T`
The type of the extension item.

### Parameters
#### `item` T
The item to add.

### Returns
[ErrorBuilder](ErrorBuilder.md)

The current instance of the [ErrorBuilder](ErrorBuilder.md) class.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `item` is `null`.

## Remarks
* **An item of the type that already exists is never an error:** it is replaced, and so is an unresolved entry with the name of the type.
* **The item becomes the last one,** also when it replaces another. [Update&lt;T&gt;(Func&lt;T, T&gt;)](ErrorBuilder_Update.md) keeps the position instead.
* **The item is not checked against the other items.** Two items that write a member of the same name are both kept, and so is an item whose member is named like a standard member (e.g., `title`): the package that writes the response decides what is written.
* **A public item takes the place of the raw member that has its name** ([MemberName](../IPublicErrorExtensionT/IPublicErrorExtensionT_MemberName.md)), which is removed from the [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md), so the error does not keep the value that was replaced. A [Metadata](../Metadata/Metadata.md) item leaves the raw members as they are, as other items are read from them too.

To add an item only when there is none of its type, use [TryAdd&lt;T&gt;(T)](ErrorBuilder_TryAdd.md).

## Examples
```csharp
var error = ErrorBuilder.LimitExceeded(
        ErrorUri.Tag("tag:example.com,2026:errors:api/reports/limit-exceeded"),
        "Cannot generate the report.")
    .Set(new QuotaDetails(Limit: 100, Remaining: 0))
    .Set(new AuditNote("The tenant was notified."))
    .Build();
```

## See Also
* [ErrorBuilder](ErrorBuilder.md)
* [TryAdd&lt;T&gt;(T)](ErrorBuilder_TryAdd.md)
* [Update&lt;T&gt;(Func&lt;T, T&gt;)](ErrorBuilder_Update.md)
* [Remove&lt;T&gt;()](ErrorBuilder_Remove.md)
* [Error.With&lt;T&gt;(T)](../Error/Error_With.md)
