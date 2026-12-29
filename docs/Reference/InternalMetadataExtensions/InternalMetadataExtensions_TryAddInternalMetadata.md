# InternalMetadataExtensions.TryAddInternalMetadata(ErrorBuilder, String, Object) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L221" target="_blank">InternalMetadataExtensions.cs</a>

Adds a value to the internal metadata of the error that an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) builds, unless the internal metadata has the key.

```csharp
public static bool TryAddInternalMetadata(this ErrorBuilder builder, string key, object? value);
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

`true` if the value was added; `false` if the internal metadata has the key, and then nothing is changed.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `builder` or the `key` is `null`.

## Remarks
Use it for a default that must not replace what another layer has set. It returns a value instead of the builder, so it ends a chain of calls. To set a value whether the key is there or not, use [WithInternalMetadata](InternalMetadataExtensions_WithInternalMetadata.md#withinternalmetadataerrorbuilder-string-object).

A key whose value is `null` is there too, so its value is kept. The internal metadata is never read from the [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md), so a raw member with the name of the key does not matter, and it is kept.

## Examples
```csharp
var builder = error.ToBuilder();

// Keeps the status that the code closer to the call has set, if there is one.
builder.TryAddInternalMetadata("upstreamStatus", 502);

var result = builder.Build();
```

## See Also
* [InternalMetadataExtensions](InternalMetadataExtensions.md)
* [WithInternalMetadata](InternalMetadataExtensions_WithInternalMetadata.md)
* [MetadataExtensions.TryAddMetadata](../MetadataExtensions/MetadataExtensions_TryAddMetadata.md)
