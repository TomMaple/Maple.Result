# ErrorDetailsExtensions.AddErrorDetail Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Adds an individual occurrence of the error to the error details of the error that an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) builds.

## Overloads
| Name | Description |
| ---- | ----------- |
| [AddErrorDetail(ErrorBuilder, ErrorDetail)](#adderrordetailerrorbuilder-errordetail) | Adds the specified error detail. |
| [AddErrorDetail(ErrorBuilder, String, String, String, ReadOnlySpan&lt;(String, Object)&gt;)](#adderrordetailerrorbuilder-string-string-string-readonlyspanstring-object) | Adds a new error detail. |


## AddErrorDetail(ErrorBuilder, ErrorDetail)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/ErrorDetailsExtensions.cs#L148" target="_blank">ErrorDetailsExtensions.cs</a>

Adds an error detail to the error details.

```csharp
public static ErrorBuilder AddErrorDetail(this ErrorBuilder builder, ErrorDetail errorDetail);
```

### Parameters
#### `builder` [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)
The builder.

#### `errorDetail` [ErrorDetail](../ErrorDetail/ErrorDetail.md)
The error detail to add.

### Returns
[ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)

The current instance of the [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) class.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `builder` or the `errorDetail` is `null`.


## AddErrorDetail(ErrorBuilder, String, String, String, ReadOnlySpan&lt;(String, Object)&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/ErrorDetailsExtensions.cs#L182" target="_blank">ErrorDetailsExtensions.cs</a>

Adds an error detail, created from its parts, to the error details.

```csharp
public static ErrorBuilder AddErrorDetail(
        this ErrorBuilder builder,
        string? propertyPointer,
        string detail,
        string? detailTemplateId = null,
        params ReadOnlySpan<(string Key, object? Value)> detailParameters);
```

### Parameters
#### `builder` [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)
The builder.

#### `propertyPointer` [String](https://learn.microsoft.com/dotnet/api/system.string)
An optional [JSON Pointer](https://datatracker.ietf.org/doc/html/rfc6901) to the part of the request that the error detail is about: `null`, empty (the whole input), a pointer that starts with `/` (e.g., `/email`), or its URI fragment form (e.g., `#/email`). [ErrorDetail.Pointer](../ErrorDetail/ErrorDetail_Pointer.md) builds one from its segments. See [PropertyPointer](../ErrorDetail/ErrorDetail_PropertyPointer.md).

#### `detail` [String](https://learn.microsoft.com/dotnet/api/system.string)
The text that explains the occurrence of the error.

#### `detailTemplateId` [String](https://learn.microsoft.com/dotnet/api/system.string)
An optional identifier of the template of the `detail`, for a localized message. When it is `null`, the error detail has no [DetailTemplated](../ErrorDetail/ErrorDetail_DetailTemplated.md).

#### `detailParameters` [ReadOnlySpan](https://learn.microsoft.com/dotnet/api/system.readonlyspan-1)&lt;([String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object))&gt;
Optional parameters of the template, by their names (inline, an array or a collection expression). A value can be `null`; the names must be unique. They need a `detailTemplateId`.

### Returns
[ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)

The current instance of the [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) class.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `builder`, the `detail` or a name in `detailParameters` is `null`.

[ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception)

The `propertyPointer` is not a *JSON Pointer* (e.g., `Email` or `Items[0].Name`), the `detail` is empty or consists only of white-space characters, the `detailTemplateId` is empty, consists only of white-space characters or starts or ends with white space, a name in `detailParameters` is empty, starts or ends with white space, is repeated, or differs only in case from another name (e.g., `Min` and `min`), or `detailParameters` are passed without a `detailTemplateId`.

### Examples
```csharp
var builder = new ErrorBuilder(
    ErrorCategory.Validation,
    ErrorUri.Tag("tag:example.com,2026:errors:example-app/users/invalid-data"),
    "Invalid data to register a new user.");

foreach (var failure in failures)
    builder.AddErrorDetail(ErrorDetail.Pointer(failure.PropertyName), failure.Message);

var error = builder.Build();
```

## Remarks
The error details are added in place, in the order of the calls, so adding many of them one by one stays fast. An error that the builder has already built is not changed.

The member `errors` of the [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md) is removed, as the item takes its place. The error details that can be read from it are kept, before the new one; what cannot be read is not (see [ErrorDetails.TryReadValue](../ErrorDetails/ErrorDetails_TryReadValue.md)).

## See Also
* [ErrorDetailsExtensions](ErrorDetailsExtensions.md)
* [ErrorDetails](../ErrorDetails/ErrorDetails.md)
* [ErrorDetail](../ErrorDetail/ErrorDetail.md)
* [WithErrorDetail](ErrorDetailsExtensions_WithErrorDetail.md)
* [JSON Pointer](https://datatracker.ietf.org/doc/html/rfc6901)
