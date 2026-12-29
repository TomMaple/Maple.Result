# InternalMetadata Class
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.7/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.cs" target="_blank">InternalMetadata.cs</a><br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.7/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.Internal.cs" target="_blank">InternalMetadata.Internal.cs</a>


The internal metadata of an [Error](../Error/Error.md): values that an application adds under keys of its choice for its own code and its logs, and that never reach a response.

```csharp
public sealed class InternalMetadata : IErrorExtension<InternalMetadata>, IEquatable<InternalMetadata>
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → InternalMetadata

Implements [IErrorExtension](../IErrorExtensionT/IErrorExtensionT.md)&lt;[InternalMetadata](InternalMetadata.md)&gt;, [IEquatable](https://learn.microsoft.com/dotnet/api/system.iequatable-1)&lt;[InternalMetadata](InternalMetadata.md)&gt;

## Examples
```csharp
var error = Error.Unavailable(
        ErrorUri.Tag("tag:example.com,2026:errors:payments-unavailable"),
        "Payments unavailable",
        "The payment could not be processed. Try again later.")
    .WithInternalMetadata("upstreamStatus", 502)
    .WithInternalMetadata("upstreamHost", "payments.internal");

if (error.TryGetInternalMetadata<int>("upstreamStatus", out var status))
    logger.LogWarning("The payment service answered {Status}.", status);
```

## Remarks
This is an extension item (see [IErrorExtension](../IErrorExtension/IErrorExtension.md)): an error has at most one, which holds all the values. Because it is not a public item ([IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md)), no package writes it to a response. A value that a client may see goes to [Metadata](../Metadata/Metadata.md) instead.

The extension methods of [InternalMetadataExtensions](../InternalMetadataExtensions/InternalMetadataExtensions.md) read and change the item of an error, so the item is rarely named in application code.

### Keys
A key is found whatever its case, and a key that differs only in case from a stored one replaces it, with its spelling. No key is rejected, so that adding a value never throws while a failure is handled.

### Values
A value is stored as it is given, whatever its type: the item neither copies nor converts it, and it is the caller who keeps it unchanged. [TryGetInternalMetadata](../InternalMetadataExtensions/InternalMetadataExtensions_TryGetInternalMetadata.md) returns it as its own type.

These types are written, to the text of the item ([Write()](InternalMetadata_Write.md#write)): `null`, a `String`, a `Boolean`, a `Char`, the numeric types, `DateTimeOffset`, `DateTime`, `DateOnly`, `TimeOnly`, `TimeSpan`, `Guid`, a [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement), and a list or a dictionary with text keys of such values (any `IEnumerable` or `IDictionary`, e.g., an array or a `Dictionary<String, Int32>`, which is enumerated when the item is written). An enum is written too: by its name to the text of the item. A value of another type (e.g., an object of a type of the application) is written when its type is in the [MetadataTypeRegistry](../MetadataTypeRegistry/MetadataTypeRegistry.md) that the writer passes. Otherwise it stays in the process: it is left out when the item is written, and so is a list or a dictionary that holds one, that is nested deeper than 64 levels, or that throws while it is enumerated (e.g., a lazy sequence whose source is closed). Nothing throws, except for a `JsonElement` of a disposed [JsonDocument](https://learn.microsoft.com/dotnet/api/system.text.json.jsondocument), which is a mistake of the calling code: it throws an [ObjectDisposedException](https://learn.microsoft.com/dotnet/api/system.objectdisposedexception).

The text of the item has the type of each value, so another .NET process reads a value as the type that it had (an `Int32` as an `Int32`), a list as a read-only list and a dictionary as a read-only dictionary; see [Write()](InternalMetadata_Write.md#write).

### Equality
Two items are equal when they have equal values under the same keys, in the same spelling and in any order. Values are compared with `Object.Equals`, so the `Int32` `100` is not equal to the `Int64` `100`. Collections are compared by their content: lists (any `ICollection`, e.g., an array or a `List<T>`) by their count and then element by element in their order, and dictionaries (any `IDictionary`) by their count and then by the value of each key. The keys of a dictionary are compared with `Object.Equals` too, whatever its comparer, so a key in another case is another key, also in a dictionary that ignores case. A sequence that cannot tell its count is not enumerated: it is compared with `Object.Equals`.

The equality of an [Error](../Error/Error.md) compares two items like this; see [Equals](InternalMetadata_Equals.md).

### Between processes
A serializer of the *Maple.Result.Serialization* packages writes the item with the error, as it writes every extension item, so the values reach another .NET process that reads the error (e.g., from a queue). They are left out only where an error becomes a response for a client.

### Immutability
The item is immutable: [With](InternalMetadata_With.md) and [Without](InternalMetadata_Without.md) return a new one.

## Properties
| Name | Description |
| ---- | ----------- |
| [Empty](InternalMetadata_Empty.md) | Gets the item without values. |
| [Values](InternalMetadata_Values.md) | Gets the values by their keys, as they were given. |

## Methods
| Name | Description |
| ---- | ----------- |
| [Equals(InternalMetadata)](InternalMetadata_Equals.md#equalsinternalmetadata) | Determines whether the specified item has equal values under the same keys. |
| [Equals(Object)](InternalMetadata_Equals.md#equalsobject) | Determines whether the specified object is an item that is equal to the current one. |
| [GetHashCode()](InternalMetadata_GetHashCode.md) | Returns a hash code consistent with [Equals(InternalMetadata)](InternalMetadata_Equals.md#equalsinternalmetadata). |
| [TryRead(String, InternalMetadata)](InternalMetadata_TryRead.md#tryreadstring-internalmetadata) | Reads an item from its written text. |
| [TryRead(String, MetadataTypeRegistry, InternalMetadata)](InternalMetadata_TryRead.md#tryreadstring-metadatatyperegistry-internalmetadata) | Reads an item from its written text, with the values of the registered types. |
| [With(String, Object)](InternalMetadata_With.md) | Returns a copy of the item with a value under a key. |
| [Without(String)](InternalMetadata_Without.md) | Returns a copy of the item without the value of a key. |
| [Write()](InternalMetadata_Write.md#write) | Writes the item as a text. |
| [Write(MetadataTypeRegistry)](InternalMetadata_Write.md#writemetadatatyperegistry) | Writes the item as a text, also with the values of the registered types. |

## See Also
* [InternalMetadataExtensions](../InternalMetadataExtensions/InternalMetadataExtensions.md)
* [Metadata](../Metadata/Metadata.md)
* [Error.Extensions](../Error/Error_Extensions.md)
