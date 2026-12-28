# MetadataExtensions.GetMetadata(Error) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L42" target="_blank">MetadataExtensions.cs</a>

Gets the metadata of the error: the values of its [Metadata](../Metadata/Metadata.md) item by their keys.

```csharp
public static IReadOnlyDictionary<string, object?> GetMetadata(this Error error);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

### Returns
[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;

The values as they were given, in which a key is found whatever its case; an empty dictionary if the error has none.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `error` is `null`.

## Remarks
It is a method, not a property: the values are read from the extension items of the error ([Error.Extensions](../Error/Error_Extensions.md)), which may have to be read from their written form first, e.g., after the error came from another process. To read one value as a type, use [TryGetMetadata](MetadataExtensions_TryGetMetadata.md).

### Metadata of a response
The values are those of the [Metadata](../Metadata/Metadata.md) item. Only an error without such an item (e.g., one that was read from a response) gives all its [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md) instead: the members of the response that are not standard members, also those that another item is read from. The two are not combined when the metadata is read:

| The error has | The method returns |
| ------------- | ------------------ |
| neither an item nor raw members | an empty dictionary |
| the raw members `orderId` and `traceId` | `orderId` and `traceId` |
| the raw member `orderId`, and then `limit` was added with [WithMetadata](MetadataExtensions_WithMetadata.md) | `orderId` and `limit`: the new item got a copy of the raw members |
| `limit` in the item, and then the raw member `orderId` was set with [ErrorBuilder.SetRawMember(String, Object)](../ErrorBuilder/ErrorBuilder_SetRawMember.md) | `limit` |
| the raw member `orderId`, and an unresolved entry of the item that cannot be read | an empty dictionary |
| the raw member `orderId`, and [InternalMetadata](../InternalMetadata/InternalMetadata.md) | `orderId` |

A value that was added has the type that it was given. A JSON value of a raw member is read as a plain value: e.g., a whole number is an `Int64`, and a date is its text. [TryGetMetadata](MetadataExtensions_TryGetMetadata.md) reads it as the type that is asked for.

## Examples
```csharp
foreach (var (key, value) in error.GetMetadata())
    Console.WriteLine($"{key} = {value}");
```

## See Also
* [MetadataExtensions](MetadataExtensions.md)
* [Metadata](../Metadata/Metadata.md)
