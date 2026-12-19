# Metadata Class
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/Metadata.cs" target="_blank">Metadata.cs</a><br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/Metadata.Item.cs" target="_blank">Metadata.Item.cs</a>


The metadata of an [Error](../Error/Error.md): values that an application adds under keys of its choice, and that are part of the response that tells a client about the error.

```csharp
public sealed class Metadata : IPublicErrorExtension<Metadata>
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → Metadata

Implements [IPublicErrorExtension](../IPublicErrorExtensionT/IPublicErrorExtensionT.md)&lt;[Metadata](Metadata.md)&gt;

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
This is an extension item (see [IErrorExtension](../IErrorExtension/IErrorExtension.md)): an error has at most one, which holds all the values. Because it is a public item ([IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md)), any package that writes a response writes each value as a member of the response. A value that must stay inside the service goes to [InternalMetadata](../InternalMetadata/InternalMetadata.md) instead.

The extension methods of [MetadataExtensions](../MetadataExtensions/MetadataExtensions.md) read and change the item of an error, so the item is rarely named in application code.

### Keys
A key is found whatever its case, and a key that differs only in case from a stored one replaces it, with its spelling. No key is rejected, so that adding a value never throws while a failure is handled: a package that writes a response leaves out a member that the response cannot have (e.g., a blank key, or the name of a standard member such as `type`).

### Values
A value is a [MetadataValue](../MetadataValue/MetadataValue.md): a text, a boolean, a number, a date, a time, a list or an object. It is the same before and after the error is written and read.

### In a response
A package that writes problem details (e.g., *Maple.Result.Extensions.AspNetCore*) writes the error above with the members `"limit": 100` and `"unit": "reports"`, next to `type`, `title` and the other standard members. An error that is read from a response gets its metadata back from the members that no other item has claimed, see [TryReadMembers](Metadata_TryReadMembers.md). See [Problem Details Format](../../problem-details.md).

### Immutability
The item is immutable: [With](Metadata_With.md) and [Without](Metadata_Without.md) return a new one.

## Properties
| Name | Description |
| ---- | ----------- |
| [Empty](Metadata_Empty.md) | Gets the item without values. |
| [Values](Metadata_Values.md) | Gets the values by their keys. |

## Methods
| Name | Description |
| ---- | ----------- |
| [GetMembers()](Metadata_GetMembers.md) | Returns the values as the members of a response. |
| [TryRead(String, Metadata)](Metadata_TryRead.md) | Reads an item from its written text. |
| [TryReadMembers(IReadOnlyDictionary&lt;String, Object&gt;, Metadata)](Metadata_TryReadMembers.md) | Reads an item from the members of a response. |
| [With(String, MetadataValue)](Metadata_With.md) | Returns a copy of the item with a value under a key. |
| [Without(String)](Metadata_Without.md) | Returns a copy of the item without the value of a key. |
| [Write()](Metadata_Write.md) | Writes the item as a text. |

## See Also
* [MetadataExtensions](../MetadataExtensions/MetadataExtensions.md)
* [MetadataValue](../MetadataValue/MetadataValue.md)
* [InternalMetadata](../InternalMetadata/InternalMetadata.md)
* [Error.Extensions](../Error/Error_Extensions.md)
* [Problem Details Format](../../problem-details.md)
