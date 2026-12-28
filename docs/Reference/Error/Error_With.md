# Error.With&lt;T&gt;(T) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.7/src/Maple.Result/Error.cs#L256" target="_blank">Error.cs</a>

Returns a copy of the [Error](Error.md) with the specified extension item, which replaces the item of its type if there is one.

```csharp
public Error With<T>(T item)
    where T : class, IErrorExtension<T>;
```

### Type Parameters
#### `T`
The type of the extension item.

### Parameters
#### `item` T
The item to add.

### Returns
[Error](Error.md)

A new instance of the [Error](Error.md) record with the item. The other members are unchanged, and the current instance is not modified.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `item` is `null`.

## Remarks
* **An item of the type that already exists is never an error:** it is replaced. Code that receives an error from another layer can set an item without checking first.
* **The item is the last one of the copy,** also when it replaces another.
* **The item is not checked against the other items.** Two items that write a member of the same name are both kept, and so is an item whose member is named like a standard member (e.g., `title`): the package that writes the response decides what is written. An error is often built while a failure is being handled, and an exception there would replace the failure.
* **A public item takes the place of the raw member that has its name** ([MemberName](../IPublicErrorExtensionT/IPublicErrorExtensionT_MemberName.md)), which is removed from the [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md), so the error does not keep the value that was replaced. A [Metadata](../Metadata/Metadata.md) item leaves the raw members as they are, as other items are read from them too.

To add several items, use [ToBuilder()](Error_ToBuilder.md) and [ErrorBuilder.Set&lt;T&gt;(T)](../ErrorBuilder/ErrorBuilder_Set.md), which does not copy the error for each one. To add an item only when there is none of its type, or to change the one that is there, use [ErrorBuilder.TryAdd&lt;T&gt;(T)](../ErrorBuilder/ErrorBuilder_TryAdd.md) or [ErrorBuilder.Update&lt;T&gt;(Func&lt;T, T&gt;)](../ErrorBuilder/ErrorBuilder_Update.md).

## Examples
```csharp
var error = Error.LimitExceeded(
        ErrorUri.Tag("tag:example.com,2026:errors:api/reports/limit-exceeded"),
        "Cannot generate the report.",
        "The monthly limit of 100 reports has been reached.")
    .With(new QuotaDetails(Limit: 100, Remaining: 0));
```

## See Also
* [Extensions](Error_Extensions.md)
* [Without&lt;T&gt;()](Error_Without.md)
* [TryGet&lt;T&gt;(T)](Error_TryGet.md)
* [ErrorBuilder.Set&lt;T&gt;(T)](../ErrorBuilder/ErrorBuilder_Set.md)
