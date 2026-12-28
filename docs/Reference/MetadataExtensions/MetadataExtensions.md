# MetadataExtensions Class
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs" target="_blank">MetadataExtensions.cs</a>


Extension methods of [Error](../Error/Error.md) and [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) that read and change the metadata of an error: the values of its [Metadata](../Metadata/Metadata.md) item.

```csharp
public static class MetadataExtensions
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → MetadataExtensions

## Examples
```csharp
var error = Error.LimitExceeded(
        ErrorUri.Tag("tag:example.com,2026:errors:quota-exceeded"),
        "Quota exceeded",
        "The monthly quota of reports is used up.")
    .WithMetadata("limit", 100)
    .WithMetadata("resetsAt", new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero));

if (error.TryGetMetadata<int>("limit", out var limit))
    Console.WriteLine($"The limit is {limit}.");
```

## Remarks
Every value of the metadata is part of the response that tells a client about the error. A value that must stay inside the service goes to the internal metadata, with the methods of [InternalMetadataExtensions](../InternalMetadataExtensions/InternalMetadataExtensions.md).

The methods are in the namespace of [Error](../Error/Error.md), so they need no `using` directive of their own.

The members are declared in C# 14 extension blocks (`extension(Error error)` and `extension(ErrorBuilder builder)`). They compile to the static extension methods shown on their pages, which every C# version and other .NET languages can call.

## Methods
| Name | Description |
| ---- | ----------- |
| [GetMetadata(Error)](MetadataExtensions_GetMetadata.md) | Gets the metadata of the error. |
| [TryAddMetadata(ErrorBuilder, String, Object)](MetadataExtensions_TryAddMetadata.md) | Adds a value to the metadata, unless it has the key. |
| [TryGetMetadata&lt;T&gt;(Error, String, T)](MetadataExtensions_TryGetMetadata.md) | Reads the value of a key of the metadata as the specified type. |
| [WithMetadata(Error, IEnumerable&lt;KeyValuePair&lt;String, Object&gt;&gt;)](MetadataExtensions_WithMetadata.md#withmetadataerror-ienumerablekeyvaluepairstring-object) | Returns a copy of the error with the values of a sequence in its metadata. |
| [WithMetadata(Error, ReadOnlySpan&lt;(String, Object)&gt;)](MetadataExtensions_WithMetadata.md#withmetadataerror-readonlyspanstring-object) | Returns a copy of the error with several values in its metadata. |
| [WithMetadata(Error, String, Object)](MetadataExtensions_WithMetadata.md#withmetadataerror-string-object) | Returns a copy of the error with a value in its metadata. |
| [WithMetadata(ErrorBuilder, IEnumerable&lt;KeyValuePair&lt;String, Object&gt;&gt;)](MetadataExtensions_WithMetadata.md#withmetadataerrorbuilder-ienumerablekeyvaluepairstring-object) | Sets the values of a sequence in the metadata. |
| [WithMetadata(ErrorBuilder, ReadOnlySpan&lt;(String, Object)&gt;)](MetadataExtensions_WithMetadata.md#withmetadataerrorbuilder-readonlyspanstring-object) | Sets several values in the metadata. |
| [WithMetadata(ErrorBuilder, String, Object)](MetadataExtensions_WithMetadata.md#withmetadataerrorbuilder-string-object) | Sets a value in the metadata. |
| [WithoutMetadata(Error, String)](MetadataExtensions_WithoutMetadata.md#withoutmetadataerror-string) | Returns a copy of the error without the value of a key. |
| [WithoutMetadata(Error)](MetadataExtensions_WithoutMetadata.md#withoutmetadataerror) | Returns a copy of the error without metadata. |
| [WithoutMetadata(ErrorBuilder, String)](MetadataExtensions_WithoutMetadata.md#withoutmetadataerrorbuilder-string) | Removes the value of a key. |
| [WithoutMetadata(ErrorBuilder)](MetadataExtensions_WithoutMetadata.md#withoutmetadataerrorbuilder) | Removes the metadata. |

## See Also
* [Metadata](../Metadata/Metadata.md)
* [InternalMetadataExtensions](../InternalMetadataExtensions/InternalMetadataExtensions.md)
* [Error](../Error/Error.md)
* [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)
* [Problem Details Format](../../problem-details.md)
