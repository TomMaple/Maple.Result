# Error Record
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.7/src/Maple.Result/Error.cs" target="_blank">Error.cs</a>

Represents an error in a [Result](../Result/Result.md): its category, the members of RFC 9457, and extension items of types of their own.

```csharp
public sealed record Error
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → Error

## Examples
```csharp
public Result DeleteUser(int userId)
{
    if (!UserExists(userId))
    {
        return Error.NotFound(
            ErrorUri.Tag("tag:example.com,2026:errors:example-app/users/not-found"),
            "User has not been found.",
            "User with the specified ID does not exist in the system.",
            ErrorUri.Locator("https://api.example.com/error/e-1234-5678-9012-345678901234/details"),
            new TemplatedMessage("errors-user-notfound", ("userId", userId)));
    }

    // Proceed with user deletion

    return Result.Success();
}
```

## Remarks
It follows the [RFC 9457](https://datatracker.ietf.org/doc/html/rfc9457) standard for error responses.

### Equality
[Error](Error.md) provides value-based equality: two instances are equal when all of their properties are equal, including the [Extensions](Error_Extensions.md), which are compared **by content** rather than by reference: two extension items of one type are equal when their written values are equal, and the order of the items does not matter. See [Equals(Error)](Error_Equals.md) and [GetHashCode()](Error_GetHashCode.md).

### Immutability
[Error](Error.md) is immutable: all its properties are get-only, and the [Extensions](Error_Extensions.md) collection is immutable. It has no public constructor. Create it with:
* one of the factory methods named after the categories (e.g., [Validation](Error_Validation.md)), or
* an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md), when the error is assembled step by step (e.g., with several extension items).

[With&lt;T&gt;(T)](Error_With.md) and [Without&lt;T&gt;()](Error_Without.md) return a changed copy. To change any other member, or several at once, use [ToBuilder()](Error_ToBuilder.md) and [ErrorBuilder.Build()](../ErrorBuilder/ErrorBuilder_Build.md).

An [Error](Error.md) is not validated again after it is created: the title is never `null` or blank, and the category is always a defined [ErrorCategory](../ErrorCategory.md) value.

### Serialization
The default serializers (*System.Text.Json* and *Newtonsoft.Json*) can write an [Error](Error.md) as JSON. Reading it back requires a dedicated converter, because the type has no public constructor or setters.

### Extension items
[Extensions](Error_Extensions.md) holds the data that the error carries besides its category and the members of RFC 9457: objects of types of their own, at most one of a type (e.g., the details of a quota that was exceeded).

* An item that implements [IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md) may be written to a response, as *extension members* of RFC 9457; any other item stays in the service.
* Use [With&lt;T&gt;(T)](Error_With.md) and [Without&lt;T&gt;()](Error_Without.md) to obtain a changed copy, and [TryGet&lt;T&gt;(T)](Error_TryGet.md) to read an item.
* Adding an item never throws because of what it writes: a conflict between the members of two items is resolved by the package that writes the response.

The library has three items of its own, each with extension methods that read and change it (see [Extension Methods](#extension-methods)):

| Item | Holds | Written to a response |
| ---- | ----- | --------------------- |
| [ErrorDetails](../ErrorDetails/ErrorDetails.md) | the occurrences of the error, e.g., one for each property that failed a validation (`error.WithErrorDetail(…)`, `error.GetErrorDetails()`) | yes, as the member `errors` |
| [Metadata](../Metadata/Metadata.md) | values under keys of the application (`error.WithMetadata("limit", 100)`, `error.TryGetMetadata<int>("limit", out var limit)`) | yes, each value as a member |
| [InternalMetadata](../InternalMetadata/InternalMetadata.md) | values for the code and the logs of the application (`error.WithInternalMetadata(…)`) | never |

To write an item type, see [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md).

### Text representation
`ToString()` writes all members, including the entries of the [Extensions](Error_Extensions.md) (the name of the type and the written value of each) and their raw members, e.g., `Error { Category = NotFound, TypeUri = about:blank, Title = Missing, …, Extensions = [], RawMembers = {} }`. It writes the value of every item, also of those that no response carries, so the text is for the logs of the service and not for its clients. The texts are written as they are, also a line break in the title of an error that another service sent: see [Errors of other services](../../guides/errors.md#errors-of-other-services).

The debugger shows a short form instead: the category, the title and the number of extension items, if there are any (e.g., `Validation "Invalid request" (2 extensions)`).

## Properties
| Name | Description |
| ---- | ----------- |
| [Category](Error_Category.md) | Gets the category of the error. |
| [Detail](Error_Detail.md) | Gets a human-readable explanation of the specific occurrence of the problem. |
| [DetailTemplated](Error_DetailTemplated.md) | Gets a templated explanation of the specific occurrence of the problem. |
| [Extensions](Error_Extensions.md) | Gets the extension items of the error. |
| [InstanceUri](Error_InstanceUri.md) | Gets a *URI* that identifies the specific occurrence of the problem. |
| [Title](Error_Title.md) | Gets a short, human-readable summary of the problem type. |
| [TypeUri](Error_TypeUri.md) | Gets a *URI* that identifies the type of the problem. |

## Methods
| Name | Description |
| ---- | ----------- |
| [Conflict(ErrorUri, String, String, Nullable&lt;ErrorUri&gt;, TemplatedMessage)](Error_Conflict.md) | Creates a new conflict error with specified parameters. |
| [Critical(ErrorUri, String, String, Nullable&lt;ErrorUri&gt;, TemplatedMessage)](Error_Critical.md) | Creates a new critical error with specified parameters. |
| [Equals(Error)](Error_Equals.md) | Determines whether the specified error is equal to the current one, comparing the extension items by content. |
| [Failure(ErrorUri, String, String, Nullable&lt;ErrorUri&gt;, TemplatedMessage)](Error_Failure.md) | Creates a new failure error with specified parameters. |
| [GetHashCode()](Error_GetHashCode.md) | Returns a hash code consistent with [Equals(Error)](Error_Equals.md), incorporating the content of the extension items. |
| [Has&lt;T&gt;()](Error_Has.md) | Determines whether the error has an extension item of the specified type that can be read. |
| [LimitExceeded(ErrorUri, String, String, Nullable&lt;ErrorUri&gt;, TemplatedMessage)](Error_LimitExceeded.md) | Creates a new limit exceeded error with specified parameters. |
| [NotFound(ErrorUri, String, String, Nullable&lt;ErrorUri&gt;, TemplatedMessage)](Error_NotFound.md) | Creates a new not found error with specified parameters. |
| [NotImplemented(ErrorUri, String, String, Nullable&lt;ErrorUri&gt;, TemplatedMessage)](Error_NotImplemented.md) | Creates a new not implemented error with specified parameters. |
| [PermissionDenied(ErrorUri, String, String, Nullable&lt;ErrorUri&gt;, TemplatedMessage)](Error_PermissionDenied.md) | Creates a new permission denied error with specified parameters. |
| [Timeout(ErrorUri, String, String, Nullable&lt;ErrorUri&gt;, TemplatedMessage)](Error_Timeout.md) | Creates a new timeout error with specified parameters. |
| [ToBuilder()](Error_ToBuilder.md) | Returns a new [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) initialized with the members of the current error. |
| [TryGet&lt;T&gt;(T)](Error_TryGet.md) | Gets the extension item of the specified type. |
| [Unauthenticated(ErrorUri, String, String, Nullable&lt;ErrorUri&gt;, TemplatedMessage)](Error_Unauthenticated.md) | Creates a new unauthenticated error with specified parameters. |
| [Unavailable(ErrorUri, String, String, Nullable&lt;ErrorUri&gt;, TemplatedMessage)](Error_Unavailable.md) | Creates a new unavailable error with specified parameters. |
| [Validation(ErrorUri, String, String, Nullable&lt;ErrorUri&gt;, TemplatedMessage)](Error_Validation.md) | Creates a new validation error with specified parameters. |
| [With&lt;T&gt;(T)](Error_With.md) | Returns a copy of the error with the specified extension item. |
| [Without&lt;T&gt;()](Error_Without.md) | Returns a copy of the error without the extension item of the specified type. |

## Extension Methods
| Name | Description |
| ---- | ----------- |
| [GetErrorDetails(Error)](../ErrorDetailsExtensions/ErrorDetailsExtensions_GetErrorDetails.md) | Gets the error details of the error. |
| [GetInternalMetadata(Error)](../InternalMetadataExtensions/InternalMetadataExtensions_GetInternalMetadata.md) | Gets the internal metadata of the error. |
| [GetMetadata(Error)](../MetadataExtensions/MetadataExtensions_GetMetadata.md) | Gets the metadata of the error. |
| [TryGetInternalMetadata&lt;T&gt;(Error, String, T)](../InternalMetadataExtensions/InternalMetadataExtensions_TryGetInternalMetadata.md) | Reads the value of a key of the internal metadata as the specified type. |
| [TryGetMetadata&lt;T&gt;(Error, String, T)](../MetadataExtensions/MetadataExtensions_TryGetMetadata.md) | Reads the value of a key of the metadata as the specified type. |
| [WithErrorDetail(Error, ErrorDetail)](../ErrorDetailsExtensions/ErrorDetailsExtensions_WithErrorDetail.md#witherrordetailerror-errordetail) | Returns a copy of the error with the specified error detail added. |
| [WithErrorDetail(Error, String, String, String, ReadOnlySpan&lt;(String, Object)&gt;)](../ErrorDetailsExtensions/ErrorDetailsExtensions_WithErrorDetail.md#witherrordetailerror-string-string-string-readonlyspanstring-object) | Returns a copy of the error with a new error detail added. |
| [WithInternalMetadata(Error, IEnumerable&lt;KeyValuePair&lt;String, Object&gt;&gt;)](../InternalMetadataExtensions/InternalMetadataExtensions_WithInternalMetadata.md#withinternalmetadataerror-ienumerablekeyvaluepairstring-object) | Returns a copy of the error with the values of a sequence in its internal metadata. |
| [WithInternalMetadata(Error, ReadOnlySpan&lt;(String, Object)&gt;)](../InternalMetadataExtensions/InternalMetadataExtensions_WithInternalMetadata.md#withinternalmetadataerror-readonlyspanstring-object) | Returns a copy of the error with several values in its internal metadata. |
| [WithInternalMetadata(Error, String, Object)](../InternalMetadataExtensions/InternalMetadataExtensions_WithInternalMetadata.md#withinternalmetadataerror-string-object) | Returns a copy of the error with a value in its internal metadata. |
| [WithMetadata(Error, IEnumerable&lt;KeyValuePair&lt;String, Object&gt;&gt;)](../MetadataExtensions/MetadataExtensions_WithMetadata.md#withmetadataerror-ienumerablekeyvaluepairstring-object) | Returns a copy of the error with the values of a sequence in its metadata. |
| [WithMetadata(Error, ReadOnlySpan&lt;(String, Object)&gt;)](../MetadataExtensions/MetadataExtensions_WithMetadata.md#withmetadataerror-readonlyspanstring-object) | Returns a copy of the error with several values in its metadata. |
| [WithMetadata(Error, String, Object)](../MetadataExtensions/MetadataExtensions_WithMetadata.md#withmetadataerror-string-object) | Returns a copy of the error with a value in its metadata. |
| [WithoutErrorDetails(Error)](../ErrorDetailsExtensions/ErrorDetailsExtensions_WithoutErrorDetails.md#withouterrordetailserror) | Returns a copy of the error without error details. |
| [WithoutInternalMetadata(Error, String)](../InternalMetadataExtensions/InternalMetadataExtensions_WithoutInternalMetadata.md#withoutinternalmetadataerror-string) | Returns a copy of the error without the value of a key. |
| [WithoutInternalMetadata(Error)](../InternalMetadataExtensions/InternalMetadataExtensions_WithoutInternalMetadata.md#withoutinternalmetadataerror) | Returns a copy of the error without internal metadata. |
| [WithoutMetadata(Error, String)](../MetadataExtensions/MetadataExtensions_WithoutMetadata.md#withoutmetadataerror-string) | Returns a copy of the error without the value of a key. |
| [WithoutMetadata(Error)](../MetadataExtensions/MetadataExtensions_WithoutMetadata.md#withoutmetadataerror) | Returns a copy of the error without metadata. |

## See Also
* [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)
* [ErrorCategory](../ErrorCategory.md)
* [ErrorExtensionCollection](../ErrorExtensionCollection/ErrorExtensionCollection.md)
* [ErrorDetails](../ErrorDetails/ErrorDetails.md)
* [Metadata](../Metadata/Metadata.md)
* [InternalMetadata](../InternalMetadata/InternalMetadata.md)
* [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md)
* [RFC 9457: Problem Details for HTTP APIs](https://datatracker.ietf.org/doc/html/rfc9457)
* [Problem Details for HTTP APIs - RFC 7807 is dead, long live RFC 9457](https://blog.frankel.ch/problem-details-http-apis/)
