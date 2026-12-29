# ErrorDetailsExtensions.WithErrorDetail Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Returns a copy of an [Error](../Error/Error.md) with an individual occurrence of the error added to its error details.

## Overloads
| Name | Description |
| ---- | ----------- |
| [WithErrorDetail(Error, ErrorDetail)](#witherrordetailerror-errordetail) | Returns a copy of the error with the specified error detail added. |
| [WithErrorDetail(Error, String, String, String, ReadOnlySpan&lt;(String, Object)&gt;)](#witherrordetailerror-string-string-string-readonlyspanstring-object) | Returns a copy of the error with a new error detail added. |


## WithErrorDetail(Error, ErrorDetail)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/ErrorDetailsExtensions.cs#L64" target="_blank">ErrorDetailsExtensions.cs</a>

Returns a copy of the error with an error detail added to its error details.

```csharp
public static Error WithErrorDetail(this Error error, ErrorDetail errorDetail);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

#### `errorDetail` [ErrorDetail](../ErrorDetail/ErrorDetail.md)
The error detail to add.

### Returns
[Error](../Error/Error.md)

A new error with the error detail at the end of its error details.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `error` or the `errorDetail` is `null`.

### Examples
```csharp
var errorDetail = new ErrorDetail("/username", "The username is already taken.");

var error = Error.Validation(
        ErrorUri.Tag("tag:example.com,2026:errors:example-app/users/invalid-data"),
        "Invalid data to register a new user.")
    .WithErrorDetail(errorDetail);
```


## WithErrorDetail(Error, String, String, String, ReadOnlySpan&lt;(String, Object)&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/ErrorDetailsExtensions.cs#L102" target="_blank">ErrorDetailsExtensions.cs</a>

Returns a copy of the error with an error detail, created from its parts, added to its error details.

```csharp
public static Error WithErrorDetail(
        this Error error,
        string? propertyPointer,
        string detail,
        string? detailTemplateId = null,
        params ReadOnlySpan<(string Key, object? Value)> detailParameters);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

#### `propertyPointer` [String](https://learn.microsoft.com/dotnet/api/system.string)
An optional [JSON Pointer](https://datatracker.ietf.org/doc/html/rfc6901) to the part of the request that the error detail is about: `null`, empty (the whole input), a pointer that starts with `/` (e.g., `/email`), or its URI fragment form (e.g., `#/email`). [ErrorDetail.Pointer](../ErrorDetail/ErrorDetail_Pointer.md) builds one from its segments. See [PropertyPointer](../ErrorDetail/ErrorDetail_PropertyPointer.md).

#### `detail` [String](https://learn.microsoft.com/dotnet/api/system.string)
The text that explains the occurrence of the error.

#### `detailTemplateId` [String](https://learn.microsoft.com/dotnet/api/system.string)
An optional identifier of the template of the `detail`, for a localized message. When it is `null`, the error detail has no [DetailTemplated](../ErrorDetail/ErrorDetail_DetailTemplated.md).

#### `detailParameters` [ReadOnlySpan](https://learn.microsoft.com/dotnet/api/system.readonlyspan-1)&lt;([String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object))&gt;
Optional parameters of the template, by their names (inline, an array or a collection expression). A value can be `null`; the names must be unique. They need a `detailTemplateId`.

### Returns
[Error](../Error/Error.md)

A new error with the error detail at the end of its error details.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `error`, the `detail` or a name in `detailParameters` is `null`.

[ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception)

The `propertyPointer` is not a *JSON Pointer* (e.g., `Email` or `Items[0].Name`), the `detail` is empty or consists only of white-space characters, the `detailTemplateId` is empty, consists only of white-space characters or starts or ends with white space, a name in `detailParameters` is empty, starts or ends with white space, is repeated, or differs only in case from another name (e.g., `Min` and `min`), or `detailParameters` are passed without a `detailTemplateId`.

### Examples
```csharp
var error = Error.Validation(
        ErrorUri.Tag("tag:example.com,2026:errors:example-app/users/invalid-data"),
        "Invalid data to register a new user.")
    .WithErrorDetail(
        "/username",
        "The username is already taken.",
        "error:user:create:username-taken",
        ("username", "john_doe"));
```

## Remarks
These methods **do not modify** the current error; they return a new one. The other members, the other extension items and the error details that the error already has are kept.

**Each call copies the error and the error details that it has so far.** That is fine for a detail or two. To add several error details, e.g., one for each invalid property, use an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) ([Error.ToBuilder()](../Error/Error_ToBuilder.md)) and [AddErrorDetail](ErrorDetailsExtensions_AddErrorDetail.md), which adds them in place and builds the error once. A call for each detail, e.g., in a loop, copies everything that the calls before it added.

The member `errors` of the [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md) is removed, as the item takes its place. The error details that can be read from it are kept, before the new one; what cannot be read is not (see [ErrorDetails.TryReadValue](../ErrorDetails/ErrorDetails_TryReadValue.md)).

## See Also
* [ErrorDetailsExtensions](ErrorDetailsExtensions.md)
* [ErrorDetails](../ErrorDetails/ErrorDetails.md)
* [ErrorDetail](../ErrorDetail/ErrorDetail.md)
* [AddErrorDetail](ErrorDetailsExtensions_AddErrorDetail.md)
* [JSON Pointer](https://datatracker.ietf.org/doc/html/rfc6901)
