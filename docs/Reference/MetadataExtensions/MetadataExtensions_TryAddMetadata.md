# MetadataExtensions.TryAddMetadata(ErrorBuilder, String, Object) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.7/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L259" target="_blank">MetadataExtensions.cs</a>

Adds a value to the metadata of the error that an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) builds, unless the metadata has the key.

```csharp
public static bool TryAddMetadata(this ErrorBuilder builder, string key, object? value);
```

### Parameters
#### `builder` [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)
The builder.

#### `key` [String](https://learn.microsoft.com/dotnet/api/system.string)
The key, which is found whatever its case.

#### `value` [Object](https://learn.microsoft.com/dotnet/api/system.object)
The value, of any type. It is stored as it is.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the value was added; `false` if the metadata has the key, and then nothing is changed.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `builder` or the `key` is `null`.

## Remarks
Use it for a default that must not replace what another layer or another service has set. It returns a value instead of the builder, so it ends a chain of calls. To set a value whether the key is there or not, use [WithMetadata](MetadataExtensions_WithMetadata.md#withmetadataerrorbuilder-string-object).

The key is there when [GetMetadata](MetadataExtensions_GetMetadata.md) of the built error would have it. The table shows what `TryAddMetadata("limit", 100)` does:

| The error to build has | Returns | The metadata afterwards |
| ---------------------- | ------- | ----------------------- |
| no metadata | `true` | `limit` = 100 |
| `orderId`, in the [Metadata](../Metadata/Metadata.md) item or in the [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md) | `true` | `orderId`, and `limit` = 100 |
| `limit` or `LIMIT`, in the item or in the raw members | `false` | not changed |
| `limit` with the value `null` | `false` | not changed |
| `orderId` in the item, and the raw member `limit` that was set after it | `true` | `orderId`, and `limit` = 100: the item does not have the raw member, which is removed |

A value is added as [WithMetadata](MetadataExtensions_WithMetadata.md) adds it: any key is stored, and a package that writes a response leaves out a value whose key the response cannot have.

[ErrorBuilder.TryAdd&lt;T&gt;(T)](../ErrorBuilder/ErrorBuilder_TryAdd.md) with a [Metadata](../Metadata/Metadata.md) item is different: it adds the whole item, and only if the error has no metadata at all.

## Examples
```csharp
var builder = error.ToBuilder();

// Each default is added only if its key is missing, e.g., in the response that the error was read from.
builder.TryAddMetadata("limit", 100);
builder.TryAddMetadata("unit", "reports");

var result = builder.Build();
```

## See Also
* [MetadataExtensions](MetadataExtensions.md)
* [WithMetadata](MetadataExtensions_WithMetadata.md)
* [ErrorBuilder.TryAdd&lt;T&gt;(T)](../ErrorBuilder/ErrorBuilder_TryAdd.md)
* [InternalMetadataExtensions.TryAddInternalMetadata](../InternalMetadataExtensions/InternalMetadataExtensions_TryAddInternalMetadata.md)
