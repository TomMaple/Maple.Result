# ErrorBuilder.Update&lt;T&gt;(Func&lt;T, T&gt;) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorBuilder.cs#L522" target="_blank">ErrorBuilder.cs</a>

Replaces the extension item of the type `T` with the one that the function builds from it, or adds that item if there is none.

```csharp
public ErrorBuilder Update<T>(Func<T?, T> update)
    where T : class, IErrorExtension<T>;
```

### Type Parameters
#### `T`
The type of the extension item.

### Parameters
#### `update` [Func](https://learn.microsoft.com/dotnet/api/system.func-2)&lt;T, T&gt;
The function that returns the new item. Its argument is the current item, as [Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md) would return it, or `null` if there is none or it cannot be read.

### Returns
[ErrorBuilder](ErrorBuilder.md)

The current instance of the [ErrorBuilder](ErrorBuilder.md) class.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `update` is `null`.

[InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception)

The `update` returns `null`.

## Remarks
Use it for an item that collects values, e.g., to add one value to a list that the item holds: an item is immutable, so the function returns a new one.

Unlike [Set&lt;T&gt;(T)](ErrorBuilder_Set.md), it keeps the position of an item that it replaces; an item that it adds becomes the last one. An exception that the function throws is not caught, and the builder is not changed.

A public item takes the place of the raw member that has its name ([MemberName](../IPublicErrorExtensionT/IPublicErrorExtensionT_MemberName.md)), which is removed from the [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md).

## Examples
```csharp
// An item of the application that holds a list.
public sealed record Warnings(ImmutableArray<string> Messages) : IErrorExtension<Warnings>
{
    // Write() and TryRead(), see IErrorExtension<TSelf>.
}

var result = error.ToBuilder()
    .Update<Warnings>(current => new Warnings((current?.Messages ?? []).Add("The cache was skipped.")))
    .Build();
```

## See Also
* [ErrorBuilder](ErrorBuilder.md)
* [Set&lt;T&gt;(T)](ErrorBuilder_Set.md)
* [TryAdd&lt;T&gt;(T)](ErrorBuilder_TryAdd.md)
