# InternalMetadata Class
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.cs" target="_blank">InternalMetadata.cs</a><br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.Item.cs" target="_blank">InternalMetadata.Item.cs</a>


The internal metadata of an [Error](../Error/Error.md): values that an application adds under keys of its choice for its own code and its logs, and that never reach a response.

```csharp
public sealed class InternalMetadata : IErrorExtension<InternalMetadata>
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → InternalMetadata

Implements [IErrorExtension](../IErrorExtensionT/IErrorExtensionT.md)&lt;[InternalMetadata](InternalMetadata.md)&gt;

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
A value is a [MetadataValue](../MetadataValue/MetadataValue.md): a text, a boolean, a number, a date, a time, a list or an object. It is the same before and after the error is written and read.

### Between processes
A serializer of the *Maple.Result.Serialization* packages writes the item with the error, as it writes every extension item, so the values reach another .NET process that reads the error (e.g., from a queue). They are left out only where an error becomes a response for a client.

### Immutability
The item is immutable: [With](InternalMetadata_With.md) and [Without](InternalMetadata_Without.md) return a new one.

## Properties
| Name | Description |
| ---- | ----------- |
| [Empty](InternalMetadata_Empty.md) | Gets the item without values. |
| [Values](InternalMetadata_Values.md) | Gets the values by their keys. |

## Methods
| Name | Description |
| ---- | ----------- |
| [TryRead(String, InternalMetadata)](InternalMetadata_TryRead.md) | Reads an item from its written text. |
| [With(String, MetadataValue)](InternalMetadata_With.md) | Returns a copy of the item with a value under a key. |
| [Without(String)](InternalMetadata_Without.md) | Returns a copy of the item without the value of a key. |
| [Write()](InternalMetadata_Write.md) | Writes the item as a text. |

## See Also
* [InternalMetadataExtensions](../InternalMetadataExtensions/InternalMetadataExtensions.md)
* [MetadataValue](../MetadataValue/MetadataValue.md)
* [Metadata](../Metadata/Metadata.md)
* [Error.Extensions](../Error/Error_Extensions.md)
