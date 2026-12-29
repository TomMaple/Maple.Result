# Metadata Class
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.7/src/Maple.Result/ErrorExtensions/Items/Metadata.cs" target="_blank">Metadata.cs</a><br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.7/src/Maple.Result/ErrorExtensions/Items/Metadata.Internal.cs" target="_blank">Metadata.Internal.cs</a>


The metadata of an [Error](../Error/Error.md): values that an application adds under keys of its choice, and that are part of the response that tells a client about the error.

```csharp
public sealed class Metadata : IPublicErrorExtension<Metadata>, IEquatable<Metadata>
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → Metadata

Implements [IPublicErrorExtension](../IPublicErrorExtensionT/IPublicErrorExtensionT.md)&lt;[Metadata](Metadata.md)&gt;, [IEquatable](https://learn.microsoft.com/dotnet/api/system.iequatable-1)&lt;[Metadata](Metadata.md)&gt;

## Examples
```csharp
var error = Error.LimitExceeded(
        ErrorUri.Tag("tag:example.com,2026:errors:quota-exceeded"),
        "Quota exceeded",
        "The monthly quota of reports is used up.")
    .WithMetadata("limit", 100)
    .WithMetadata("unit", "reports");

if (error.TryGetMetadata<int>("limit", out var limit))
    Console.WriteLine($"The limit is {limit}.");

// The item itself, as any other extension item:
if (error.TryGet<Metadata>(out var metadata))
    Console.WriteLine(metadata.Values.Count); // 2
```

## Remarks
This is an extension item (see [IErrorExtension](../IErrorExtension/IErrorExtension.md)): an error has at most one, which holds all the values. It is a public item ([IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md)): a package that writes problem details writes each value as a member of the response, under its key. A value that must stay inside the service goes to [InternalMetadata](../InternalMetadata/InternalMetadata.md) instead.

The extension methods of [MetadataExtensions](../MetadataExtensions/MetadataExtensions.md) read and change the item of an error, so the item is rarely named in application code.

### Keys
A key is found whatever its case, and a key that differs only in case from a stored one replaces it, with its spelling. No key is rejected, so that adding a value never throws while a failure is handled: a package that writes a response leaves out a member that the response cannot have (e.g., a blank key, or the name of a standard member such as `type`).

### Values
A value is stored as it is given, whatever its type: the item neither copies nor converts it, and it is the caller who keeps it unchanged. [TryGetMetadata](../MetadataExtensions/MetadataExtensions_TryGetMetadata.md) returns it as its own type.

These types are written, to a response and to the text of the item ([Write()](Metadata_Write.md#write)): `null`, a `String`, a `Boolean`, a `Char`, the numeric types, `DateTimeOffset`, `DateTime`, `DateOnly`, `TimeOnly`, `TimeSpan`, `Guid`, a [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement), and a list or a dictionary with text keys of such values (any `IEnumerable` or `IDictionary`, e.g., an array or a `Dictionary<String, Int32>`, which is enumerated when the item is written). An enum is written too: by its name to the text of the item, and in a response as the JSON options of the host say (see [GetValue(MetadataTypeRegistry, JsonSerializerOptions)](Metadata_GetValue.md#getvaluemetadatatyperegistry-jsonserializeroptions)). A value of another type (e.g., an object of a type of the application) is written when its type is in the [MetadataTypeRegistry](../MetadataTypeRegistry/MetadataTypeRegistry.md) that the writer passes. Otherwise it stays in the process: it is left out when the item is written, and so is a list or a dictionary that holds one, that is nested deeper than 64 levels, or that throws while it is enumerated (e.g., a lazy sequence whose source is closed). Nothing throws, except for a `JsonElement` of a disposed [JsonDocument](https://learn.microsoft.com/dotnet/api/system.text.json.jsondocument), which is a mistake of the calling code: it throws an [ObjectDisposedException](https://learn.microsoft.com/dotnet/api/system.objectdisposedexception).

The text of the item has the type of each value, so another .NET process reads a value as the type that it had (an `Int32` as an `Int32`), a list as a read-only list and a dictionary as a read-only dictionary; see [Write()](Metadata_Write.md#write). A response has no types: a value that is read from one is a plain value, see [TryReadValue](Metadata_TryReadValue.md).

### Equality
Two items are equal when they have equal values under the same keys, in the same spelling and in any order. Values are compared with `Object.Equals`, so the `Int32` `100` is not equal to the `Int64` `100`. Collections are compared by their content: lists (any `ICollection`, e.g., an array or a `List<T>`) by their count and then element by element in their order, and dictionaries (any `IDictionary`) by their count and then by the value of each key. The keys of a dictionary are compared with `Object.Equals` too, whatever its comparer, so a key in another case is another key, also in a dictionary that ignores case. A sequence that cannot tell its count is not enumerated: it is compared with `Object.Equals`.

The equality of an [Error](../Error/Error.md) compares two items like this; see [Equals](Metadata_Equals.md).

### In a response
A package that writes problem details (e.g., *Maple.Result.Extensions.AspNetCore*) writes the error above with the members `"limit": 100` and `"unit": "reports"`, next to `type`, `title` and the other standard members. An error that is read from a response gets its metadata back from the members that no other code has read (the [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md) of the error). See [Problem Details Format](../../problem-details.md).

The item suggests the name `metadata` ([MemberName](Metadata_MemberName.md)) for a library that does not know its type, which then writes the values as one dictionary; see [GetValue()](Metadata_GetValue.md#getvalue).

### Immutability
The item is immutable: [With](Metadata_With.md) and [Without](Metadata_Without.md) return a new one.

## Properties
| Name | Description |
| ---- | ----------- |
| [Empty](Metadata_Empty.md) | Gets the item without values. |
| [MemberName](Metadata_MemberName.md) | Gets the name that the item suggests for its value: `metadata`. |
| [Values](Metadata_Values.md) | Gets the values by their keys, as they were given. |

## Methods
| Name | Description |
| ---- | ----------- |
| [Equals(Metadata)](Metadata_Equals.md#equalsmetadata) | Determines whether the specified item has equal values under the same keys. |
| [Equals(Object)](Metadata_Equals.md#equalsobject) | Determines whether the specified object is an item that is equal to the current one. |
| [GetHashCode()](Metadata_GetHashCode.md) | Returns a hash code consistent with [Equals(Metadata)](Metadata_Equals.md#equalsmetadata). |
| [GetValue()](Metadata_GetValue.md#getvalue) | Returns the values as plain values, each under its key. |
| [GetValue(MetadataTypeRegistry, JsonSerializerOptions)](Metadata_GetValue.md#getvaluemetadatatyperegistry-jsonserializeroptions) | Returns the values as plain values, also those of the registered types. |
| [TryRead(String, Metadata)](Metadata_TryRead.md#tryreadstring-metadata) | Reads an item from its written text. |
| [TryRead(String, MetadataTypeRegistry, Metadata)](Metadata_TryRead.md#tryreadstring-metadatatyperegistry-metadata) | Reads an item from its written text, with the values of the registered types. |
| [TryReadValue(Object, Metadata)](Metadata_TryReadValue.md) | Reads an item from its value. |
| [With(String, Object)](Metadata_With.md) | Returns a copy of the item with a value under a key. |
| [Without(String)](Metadata_Without.md) | Returns a copy of the item without the value of a key. |
| [Write()](Metadata_Write.md#write) | Writes the item as a text. |
| [Write(MetadataTypeRegistry)](Metadata_Write.md#writemetadatatyperegistry) | Writes the item as a text, also with the values of the registered types. |

## See Also
* [MetadataExtensions](../MetadataExtensions/MetadataExtensions.md)
* [InternalMetadata](../InternalMetadata/InternalMetadata.md)
* [Error.Extensions](../Error/Error_Extensions.md)
* [Problem Details Format](../../problem-details.md)
