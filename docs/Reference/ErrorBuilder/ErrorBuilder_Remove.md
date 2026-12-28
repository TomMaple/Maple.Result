# ErrorBuilder.Remove&lt;T&gt;() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.7/src/Maple.Result/ErrorBuilder.cs#L363" target="_blank">ErrorBuilder.cs</a>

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
An unresolved entry with the name of the type (an item that was read from another process and not asked for yet) is removed too, and so are the [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md) that the item is read from:

* **A public item:** the member that has its name ([MemberName](../IPublicErrorExtensionT/IPublicErrorExtensionT_MemberName.md)), also when the item cannot read its value. [Metadata](../Metadata/Metadata.md) is read from every raw member, so the value is no longer in the metadata either. A [Metadata](../Metadata/Metadata.md) item that was added or changed (e.g., with [WithMetadata](../MetadataExtensions/MetadataExtensions_WithMetadata.md)) has its own copy of the values and keeps it.
* **[Metadata](../Metadata/Metadata.md):** all of them, and with them every other item that is only read from a raw member (e.g., the [ErrorDetails](../ErrorDetails/ErrorDetails.md) of a response).
* **An item that is not public:** none, as it is never read from a raw member.

An absent item is not an error: the builder is not changed.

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
