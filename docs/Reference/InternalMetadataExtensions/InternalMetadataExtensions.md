# InternalMetadataExtensions Class
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs" target="_blank">InternalMetadataExtensions.cs</a>


Extension methods of [Error](../Error/Error.md) and [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) that read and change the internal metadata of an error: the values of its [InternalMetadata](../InternalMetadata/InternalMetadata.md) item, which never reach a response.

```csharp
public static class InternalMetadataExtensions
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → InternalMetadataExtensions

## Examples
```csharp
var error = Error.Unavailable(
        ErrorUri.Tag("tag:example.com,2026:errors:payments-unavailable"),
        "Payments unavailable",
        "The payment could not be processed. Try again later.")
    .WithInternalMetadata("upstreamStatus", 502);

if (error.TryGetInternalMetadata<int>("upstreamStatus", out var status))
    logger.LogWarning("The payment service answered {Status}.", status);
```

## Remarks
A value of the internal metadata is for the code and the logs of the application. A value that a client may see goes to the metadata, with the methods of [MetadataExtensions](../MetadataExtensions/MetadataExtensions.md).

The methods are in the namespace of [Error](../Error/Error.md), so they need no `using` directive of their own.

The members are declared in C# 14 extension blocks (`extension(Error error)` and `extension(ErrorBuilder builder)`). They compile to the static extension methods shown on their pages, which every C# version and other .NET languages can call.

## Methods
| Name | Description |
| ---- | ----------- |
| [GetInternalMetadata(Error)](InternalMetadataExtensions_GetInternalMetadata.md) | Gets the internal metadata of the error. |
| [TryGetInternalMetadata&lt;T&gt;(Error, String, T)](InternalMetadataExtensions_TryGetInternalMetadata.md) | Reads the value of a key of the internal metadata as the specified type. |
| [WithInternalMetadata(Error, IEnumerable&lt;KeyValuePair&lt;String, MetadataValue&gt;&gt;)](InternalMetadataExtensions_WithInternalMetadata.md#withinternalmetadataerror-ienumerablekeyvaluepairstring-metadatavalue) | Returns a copy of the error with the values of a sequence in its internal metadata. |
| [WithInternalMetadata(Error, ReadOnlySpan&lt;(String, MetadataValue)&gt;)](InternalMetadataExtensions_WithInternalMetadata.md#withinternalmetadataerror-readonlyspanstring-metadatavalue) | Returns a copy of the error with several values in its internal metadata. |
| [WithInternalMetadata(Error, String, MetadataValue)](InternalMetadataExtensions_WithInternalMetadata.md#withinternalmetadataerror-string-metadatavalue) | Returns a copy of the error with a value in its internal metadata. |
| [WithInternalMetadata(ErrorBuilder, IEnumerable&lt;KeyValuePair&lt;String, MetadataValue&gt;&gt;)](InternalMetadataExtensions_WithInternalMetadata.md#withinternalmetadataerrorbuilder-ienumerablekeyvaluepairstring-metadatavalue) | Sets the values of a sequence in the internal metadata. |
| [WithInternalMetadata(ErrorBuilder, ReadOnlySpan&lt;(String, MetadataValue)&gt;)](InternalMetadataExtensions_WithInternalMetadata.md#withinternalmetadataerrorbuilder-readonlyspanstring-metadatavalue) | Sets several values in the internal metadata. |
| [WithInternalMetadata(ErrorBuilder, String, MetadataValue)](InternalMetadataExtensions_WithInternalMetadata.md#withinternalmetadataerrorbuilder-string-metadatavalue) | Sets a value in the internal metadata. |
| [WithoutInternalMetadata(Error, String)](InternalMetadataExtensions_WithoutInternalMetadata.md#withoutinternalmetadataerror-string) | Returns a copy of the error without the value of a key. |
| [WithoutInternalMetadata(Error)](InternalMetadataExtensions_WithoutInternalMetadata.md#withoutinternalmetadataerror) | Returns a copy of the error without internal metadata. |
| [WithoutInternalMetadata(ErrorBuilder, String)](InternalMetadataExtensions_WithoutInternalMetadata.md#withoutinternalmetadataerrorbuilder-string) | Removes the value of a key. |
| [WithoutInternalMetadata(ErrorBuilder)](InternalMetadataExtensions_WithoutInternalMetadata.md#withoutinternalmetadataerrorbuilder) | Removes the internal metadata. |

## See Also
* [InternalMetadata](../InternalMetadata/InternalMetadata.md)
* [MetadataValue](../MetadataValue/MetadataValue.md)
* [MetadataExtensions](../MetadataExtensions/MetadataExtensions.md)
* [Error](../Error/Error.md)
* [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)
