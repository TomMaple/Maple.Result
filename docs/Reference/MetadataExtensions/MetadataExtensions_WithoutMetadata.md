# MetadataExtensions.WithoutMetadata Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Removes the metadata, or one of its values, from an [Error](../Error/Error.md) or from the error that an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) builds.

## Overloads
| Name | Description |
| ---- | ----------- |
| [WithoutMetadata(Error)](#withoutmetadataerror) | Returns a copy of the error without metadata. |
| [WithoutMetadata(Error, String)](#withoutmetadataerror-string) | Returns a copy of the error without the value of a key. |
| [WithoutMetadata(ErrorBuilder)](#withoutmetadataerrorbuilder) | Removes the metadata. |
| [WithoutMetadata(ErrorBuilder, String)](#withoutmetadataerrorbuilder-string) | Removes the value of a key. |


## WithoutMetadata(Error)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.7/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L196" target="_blank">MetadataExtensions.cs</a>

Returns a copy of the error without metadata: without its [Metadata](../Metadata/Metadata.md) item.

```csharp
public static Error WithoutMetadata(this Error error);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

### Returns
[Error](../Error/Error.md)

A new error without metadata.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `error` is `null`.


## WithoutMetadata(Error, String)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.7/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L221" target="_blank">MetadataExtensions.cs</a>

Returns a copy of the error without the value of a key of its metadata.

```csharp
public static Error WithoutMetadata(this Error error, string key);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

#### `key` [String](https://learn.microsoft.com/dotnet/api/system.string)
The key, which is found whatever its case.

### Returns
[Error](../Error/Error.md)

A new error without the value; an equal error if the metadata has no value under the `key`.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `error` or the `key` is `null`.


## WithoutMetadata(ErrorBuilder)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.7/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L358" target="_blank">MetadataExtensions.cs</a>

Removes the metadata: the [Metadata](../Metadata/Metadata.md) item.

```csharp
public static ErrorBuilder WithoutMetadata(this ErrorBuilder builder);
```

### Parameters
#### `builder` [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)
The builder.

### Returns
[ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)

The current instance of the [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) class.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `builder` is `null`.


## WithoutMetadata(ErrorBuilder, String)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.7/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L377" target="_blank">MetadataExtensions.cs</a>

Removes the value of a key of the metadata.

```csharp
public static ErrorBuilder WithoutMetadata(this ErrorBuilder builder, string key);
```

### Parameters
#### `builder` [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)
The builder.

#### `key` [String](https://learn.microsoft.com/dotnet/api/system.string)
The key, which is found whatever its case.

### Returns
[ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)

The current instance of the [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) class.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `builder` or the `key` is `null`.

## Remarks
The overloads of an [Error](../Error/Error.md) **do not modify** it; they return a new error. When the last value is removed, the error has no [Metadata](../Metadata/Metadata.md) item any more, so it is equal to an error that never had metadata.

The metadata of an error that was read from a response is read from its [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md), so they are removed too: the one with the name of the `key`, or all of them when the metadata is removed.

**An item that was added stays,** e.g., the [ErrorDetails](../ErrorDetails/ErrorDetails.md) that were added with [WithErrorDetail](../ErrorDetailsExtensions/ErrorDetailsExtensions_WithErrorDetail.md) or [Error.With&lt;T&gt;(T)](../Error/Error_With.md): only the metadata and the raw members are removed. An item that was never added, and is only read from a raw member (e.g., the error details of a response, from the member `errors`), is removed with that member; reading it with [Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md) does not add it. To keep such an item, remove the metadata by its keys, or add the item to the new error (see the example).

Each call of an overload of an [Error](../Error/Error.md) copies the error and its metadata. To change several values, use an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) ([Error.ToBuilder()](../Error/Error_ToBuilder.md)), which changes them in place and builds the error once.

## Examples
Error details that were added are an item of their own, so they stay when the metadata is removed:
```csharp
var error = ErrorBuilder.Failure(ErrorUri.None, "Cannot create the order.")
    .AddErrorDetail(new ErrorDetail("#/name", "The name is required."))
    .WithMetadata("limit", 100)
    .Build();

var cleaned = error.WithoutMetadata();  // Has the error details, and no metadata.
```

Only error details that were read from a response, and not added since, have to be added to the new error to keep them:
```csharp
var cleaned = responseError.WithoutMetadata();

// Read from the original error, as the new one does not have the member "errors" any more.
if (responseError.TryGet<ErrorDetails>(out var details))
    cleaned = cleaned.With(details);
```

## See Also
* [MetadataExtensions](MetadataExtensions.md)
* [Metadata](../Metadata/Metadata.md)
