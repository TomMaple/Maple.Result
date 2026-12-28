# ErrorBuilder Class
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorBuilder.cs" target="_blank">ErrorBuilder.cs</a>

A mutable builder of an immutable [Error](../Error/Error.md).

```csharp
public sealed class ErrorBuilder
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → ErrorBuilder

## Examples
```csharp
public Result<Report> CreateReport(ReportRequest request)
{
    var quota = _quotas.Get(request.TenantId);
    if (quota.Remaining == 0)
    {
        return ErrorBuilder.LimitExceeded(
                ErrorUri.Tag("tag:example.com,2026:errors:api/reports/limit-exceeded"),
                "Cannot generate the report.")
            .WithDetail($"The monthly limit of {quota.Limit} reports has been reached.")
            .Set(new QuotaDetails(quota.Limit, quota.Remaining))
            .Set(new AuditNote("The tenant was notified."))
            .Build();
    }

    // Proceed with the report

    return GenerateReport(request);
}
```

```csharp
// A changed copy of an existing error
var publicError = error.ToBuilder()
    .WithTitle("The report is not available.")
    .Remove<AuditNote>()
    .Build();
```

## Remarks
[Error](../Error/Error.md) is immutable. Use an [ErrorBuilder](ErrorBuilder.md) to assemble an error step by step—for example, setting several extension items—and call [Build()](ErrorBuilder_Build.md) to get the [Error](../Error/Error.md).

Create a builder with:
* the [constructor](ErrorBuilder_constructors.md),
* one of the static methods named after the categories (e.g., [Validation](ErrorBuilder_Validation.md)), or
* [Error.ToBuilder()](../Error/Error_ToBuilder.md), to change an existing error.

### Validation
Every argument is validated when it is passed, so [Build()](ErrorBuilder_Build.md) never throws:
* the category must be a defined [ErrorCategory](../ErrorCategory.md) value,
* the title must not be `null`, empty or white-space only,
* an extension item must not be `null`. It is not checked against the other items: see [Set&lt;T&gt;(T)](ErrorBuilder_Set.md);
* an error detail must have a text and a valid pointer, and a metadata key must not be `null`. Any other key is stored: see [WithMetadata](../MetadataExtensions/MetadataExtensions_WithMetadata.md).

A method that throws leaves the builder unchanged.

### Chaining and snapshots
Every method returns the same builder instance, so calls can be chained. [Build()](ErrorBuilder_Build.md) takes a snapshot: later changes to the builder do not affect an [Error](../Error/Error.md) already built, and the builder can still be used to build more errors.

A builder created by [Error.ToBuilder()](../Error/Error_ToBuilder.md) shares the [Extensions](../Error/Error_Extensions.md) of the source error until the first change to them.

### Error details and metadata
The error details and the metadata are extension items too ([ErrorDetails](../ErrorDetails/ErrorDetails.md), [Metadata](../Metadata/Metadata.md) and [InternalMetadata](../InternalMetadata/InternalMetadata.md)), with [extension methods](#extension-methods) of the builder that change them in place: [AddErrorDetail](../ErrorDetailsExtensions/ErrorDetailsExtensions_AddErrorDetail.md), [WithMetadata](../MetadataExtensions/MetadataExtensions_WithMetadata.md) and [WithInternalMetadata](../InternalMetadataExtensions/InternalMetadataExtensions_WithInternalMetadata.md). Adding many error details or values one by one copies nothing until [Build()](ErrorBuilder_Build.md).

### Thread safety
The builder is not thread-safe. Use one builder per thread, or synchronize access to it.

## Constructors
| Name | Description |
| ---- | ----------- |
| [ErrorBuilder(ErrorCategory, ErrorUri, String)](ErrorBuilder_constructors.md) | Initializes a new instance of the [ErrorBuilder](ErrorBuilder.md) class with the mandatory members of an error. |

## Methods
| Name | Description |
| ---- | ----------- |
| [Build()](ErrorBuilder_Build.md) | Returns a new [Error](../Error/Error.md) with the current members of the builder. |
| [Conflict(ErrorUri, String)](ErrorBuilder_Conflict.md) | Returns a new builder of the *Conflict* category. |
| [Critical(ErrorUri, String)](ErrorBuilder_Critical.md) | Returns a new builder of the *Critical* category. |
| [Failure(ErrorUri, String)](ErrorBuilder_Failure.md) | Returns a new builder of the *Failure* category. |
| [LimitExceeded(ErrorUri, String)](ErrorBuilder_LimitExceeded.md) | Returns a new builder of the *LimitExceeded* category. |
| [NotFound(ErrorUri, String)](ErrorBuilder_NotFound.md) | Returns a new builder of the *NotFound* category. |
| [NotImplemented(ErrorUri, String)](ErrorBuilder_NotImplemented.md) | Returns a new builder of the *NotImplemented* category. |
| [PermissionDenied(ErrorUri, String)](ErrorBuilder_PermissionDenied.md) | Returns a new builder of the *PermissionDenied* category. |
| [Remove&lt;T&gt;()](ErrorBuilder_Remove.md) | Removes the extension item of the specified type. |
| [Set&lt;T&gt;(T)](ErrorBuilder_Set.md) | Adds the specified extension item, or replaces the item of its type. |
| [SetRawMember(String, Object)](ErrorBuilder_SetRawMember.md) | Adds or replaces a member of a problem details object that is not a standard member. |
| [SetUnresolved(String, String)](ErrorBuilder_SetUnresolved.md) | Adds or replaces an extension item as it was read: the name of its type and its written value. |
| [Timeout(ErrorUri, String)](ErrorBuilder_Timeout.md) | Returns a new builder of the *Timeout* category. |
| [TryAdd&lt;T&gt;(T)](ErrorBuilder_TryAdd.md) | Adds the specified extension item, unless there is an item or an entry of its type. |
| [Unauthenticated(ErrorUri, String)](ErrorBuilder_Unauthenticated.md) | Returns a new builder of the *Unauthenticated* category. |
| [Unavailable(ErrorUri, String)](ErrorBuilder_Unavailable.md) | Returns a new builder of the *Unavailable* category. |
| [Update&lt;T&gt;(Func&lt;T, T&gt;)](ErrorBuilder_Update.md) | Replaces the extension item of the specified type with the one that the function builds from it. |
| [Validation(ErrorUri, String)](ErrorBuilder_Validation.md) | Returns a new builder of the *Validation* category. |
| [WithCategory(ErrorCategory)](ErrorBuilder_WithCategory.md) | Sets the category. |
| [WithDetail(String)](ErrorBuilder_WithDetail.md) | Sets the human-readable explanation of the problem occurrence. |
| [WithDetailTemplated(String, ReadOnlySpan&lt;(String, Object)&gt;)](ErrorBuilder_WithDetailTemplated.md#withdetailtemplatedstring-readonlyspanstring-object) | Sets the templated explanation from a template identifier and parameters. |
| [WithDetailTemplated(TemplatedMessage)](ErrorBuilder_WithDetailTemplated.md#withdetailtemplatedtemplatedmessage) | Sets the templated explanation of the problem occurrence. |
| [WithInstanceUri(Nullable&lt;ErrorUri&gt;)](ErrorBuilder_WithInstanceUri.md) | Sets the *URI* that identifies the problem occurrence. |
| [WithTitle(String)](ErrorBuilder_WithTitle.md) | Sets the short, human-readable summary of the problem type. |
| [WithTypeUri(ErrorUri)](ErrorBuilder_WithTypeUri.md) | Sets the *URI* that identifies the problem type. |

## Extension Methods
| Name | Description |
| ---- | ----------- |
| [AddErrorDetail(ErrorBuilder, ErrorDetail)](../ErrorDetailsExtensions/ErrorDetailsExtensions_AddErrorDetail.md#adderrordetailerrorbuilder-errordetail) | Adds the specified error detail. |
| [AddErrorDetail(ErrorBuilder, String, String, String, ReadOnlySpan&lt;(String, Object)&gt;)](../ErrorDetailsExtensions/ErrorDetailsExtensions_AddErrorDetail.md#adderrordetailerrorbuilder-string-string-string-readonlyspanstring-object) | Adds a new error detail. |
| [TryAddInternalMetadata(ErrorBuilder, String, Object)](../InternalMetadataExtensions/InternalMetadataExtensions_TryAddInternalMetadata.md) | Adds a value to the internal metadata, unless it has the key. |
| [TryAddMetadata(ErrorBuilder, String, Object)](../MetadataExtensions/MetadataExtensions_TryAddMetadata.md) | Adds a value to the metadata, unless it has the key. |
| [WithInternalMetadata(ErrorBuilder, IEnumerable&lt;KeyValuePair&lt;String, Object&gt;&gt;)](../InternalMetadataExtensions/InternalMetadataExtensions_WithInternalMetadata.md#withinternalmetadataerrorbuilder-ienumerablekeyvaluepairstring-object) | Sets the values of a sequence in the internal metadata. |
| [WithInternalMetadata(ErrorBuilder, ReadOnlySpan&lt;(String, Object)&gt;)](../InternalMetadataExtensions/InternalMetadataExtensions_WithInternalMetadata.md#withinternalmetadataerrorbuilder-readonlyspanstring-object) | Sets several values in the internal metadata. |
| [WithInternalMetadata(ErrorBuilder, String, Object)](../InternalMetadataExtensions/InternalMetadataExtensions_WithInternalMetadata.md#withinternalmetadataerrorbuilder-string-object) | Sets a value in the internal metadata. |
| [WithMetadata(ErrorBuilder, IEnumerable&lt;KeyValuePair&lt;String, Object&gt;&gt;)](../MetadataExtensions/MetadataExtensions_WithMetadata.md#withmetadataerrorbuilder-ienumerablekeyvaluepairstring-object) | Sets the values of a sequence in the metadata. |
| [WithMetadata(ErrorBuilder, ReadOnlySpan&lt;(String, Object)&gt;)](../MetadataExtensions/MetadataExtensions_WithMetadata.md#withmetadataerrorbuilder-readonlyspanstring-object) | Sets several values in the metadata. |
| [WithMetadata(ErrorBuilder, String, Object)](../MetadataExtensions/MetadataExtensions_WithMetadata.md#withmetadataerrorbuilder-string-object) | Sets a value in the metadata. |
| [WithoutErrorDetails(ErrorBuilder)](../ErrorDetailsExtensions/ErrorDetailsExtensions_WithoutErrorDetails.md#withouterrordetailserrorbuilder) | Removes the error details. |
| [WithoutInternalMetadata(ErrorBuilder, String)](../InternalMetadataExtensions/InternalMetadataExtensions_WithoutInternalMetadata.md#withoutinternalmetadataerrorbuilder-string) | Removes the value of a key. |
| [WithoutInternalMetadata(ErrorBuilder)](../InternalMetadataExtensions/InternalMetadataExtensions_WithoutInternalMetadata.md#withoutinternalmetadataerrorbuilder) | Removes the internal metadata. |
| [WithoutMetadata(ErrorBuilder, String)](../MetadataExtensions/MetadataExtensions_WithoutMetadata.md#withoutmetadataerrorbuilder-string) | Removes the value of a key. |
| [WithoutMetadata(ErrorBuilder)](../MetadataExtensions/MetadataExtensions_WithoutMetadata.md#withoutmetadataerrorbuilder) | Removes the metadata. |

## See Also
* [Error](../Error/Error.md)
* [Error.ToBuilder()](../Error/Error_ToBuilder.md)
* [ErrorCategory](../ErrorCategory.md)
* [RFC 9457: Problem Details for HTTP APIs](https://datatracker.ietf.org/doc/html/rfc9457)
