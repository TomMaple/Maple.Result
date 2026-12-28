# ErrorDetailsExtensions.WithoutErrorDetails Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Removes the error details from an [Error](../Error/Error.md), or from the error that an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) builds.

## Overloads
| Name | Description |
| ---- | ----------- |
| [WithoutErrorDetails(Error)](#withouterrordetailserror) | Returns a copy of the error without error details. |
| [WithoutErrorDetails(ErrorBuilder)](#withouterrordetailserrorbuilder) | Removes the error details. |


## WithoutErrorDetails(Error)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.7/src/Maple.Result/ErrorExtensions/Items/ErrorDetailsExtensions.cs#L122" target="_blank">ErrorDetailsExtensions.cs</a>

Returns a copy of the error without error details: without its [ErrorDetails](../ErrorDetails/ErrorDetails.md) item.

```csharp
public static Error WithoutErrorDetails(this Error error);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

### Returns
[Error](../Error/Error.md)

A new error without error details.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `error` is `null`.


## WithoutErrorDetails(ErrorBuilder)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.7/src/Maple.Result/ErrorExtensions/Items/ErrorDetailsExtensions.cs#L202" target="_blank">ErrorDetailsExtensions.cs</a>

Removes the error details: the [ErrorDetails](../ErrorDetails/ErrorDetails.md) item.

```csharp
public static ErrorBuilder WithoutErrorDetails(this ErrorBuilder builder);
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

## Remarks
The overload of an [Error](../Error/Error.md) **does not modify** it; it returns a new error, which is equal to an error that never had error details.

The error details of an error that was read from a response are read from the member `errors` of its [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md) when there is no item, so that member is removed too.

## See Also
* [ErrorDetailsExtensions](ErrorDetailsExtensions.md)
* [ErrorDetails](../ErrorDetails/ErrorDetails.md)
* [ErrorDetail](../ErrorDetail/ErrorDetail.md)
