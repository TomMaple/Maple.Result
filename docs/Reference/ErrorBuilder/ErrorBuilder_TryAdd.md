# ErrorBuilder.TryAdd&lt;T&gt;(T) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.7/src/Maple.Result/ErrorBuilder.cs#L477" target="_blank">ErrorBuilder.cs</a>

Adds the specified extension item to the [Extensions](../Error/Error_Extensions.md) of the error to build, unless they have an item or an entry of its type.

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

An item that is read from the [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md), as [Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md) does, is an item of the type too:

* **A public item** is kept when it can be read from the raw member that has its name ([MemberName](../IPublicErrorExtensionT/IPublicErrorExtensionT_MemberName.md)). A raw member that the item cannot read is removed, as the added item takes its place.
* **[Metadata](../Metadata/Metadata.md)** is read from every raw member, so it is not added to an error that has any, whatever its name: with the raw member `orderId`, an item that has only the key `limit` is not added either. To add a value unless its key is there, use [TryAddMetadata](../MetadataExtensions/MetadataExtensions_TryAddMetadata.md).

## Examples
```csharp
var builder = error.ToBuilder();

// Keeps the quota that the downstream service reported, if there is one.
builder.TryAdd(new QuotaDetails(Limit: 100, Remaining: 0));

var result = builder.Build();
```

A default for one value of the metadata, which keeps the other values:
```csharp
builder.TryAddMetadata("limit", 100);
```

## See Also
* [ErrorBuilder](ErrorBuilder.md)
* [Set&lt;T&gt;(T)](ErrorBuilder_Set.md)
* [MetadataExtensions.TryAddMetadata](../MetadataExtensions/MetadataExtensions_TryAddMetadata.md)
* [Update&lt;T&gt;(Func&lt;T, T&gt;)](ErrorBuilder_Update.md)
