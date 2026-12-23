# ErrorDetailsExtensions Class
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/ErrorDetailsExtensions.cs" target="_blank">ErrorDetailsExtensions.cs</a>


Extension methods of [Error](../Error/Error.md) and [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) that read and change the error details of an error: its [ErrorDetails](../ErrorDetails/ErrorDetails.md) item.

```csharp
public static class ErrorDetailsExtensions
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → ErrorDetailsExtensions

## Examples
```csharp
var error = Error.Validation(
        ErrorUri.Tag("tag:example.com,2026:errors:invalid-order"),
        "Invalid order",
        "The order is not valid.")
    .WithErrorDetail("/email", "The email is required.")
    .WithErrorDetail(ErrorDetail.Pointer("lines", 0, "quantity"), "The quantity must be positive.");

foreach (var errorDetail in error.GetErrorDetails())
    Console.WriteLine($"{errorDetail.PropertyPointer}: {errorDetail.Detail}");
```

## Remarks
An error detail is an occurrence of the error, e.g., one for each property that failed a validation. A package that writes a response writes the error details as the member `errors`; see [Error details](../../problem-details.md#error-details-errors).

The methods are in the namespace of [Error](../Error/Error.md), so they need no `using` directive of their own.

The members are declared in C# 14 extension blocks (`extension(Error error)` and `extension(ErrorBuilder builder)`). They compile to the static extension methods shown on their pages, which every C# version and other .NET languages can call.

## Methods
| Name | Description |
| ---- | ----------- |
| [AddErrorDetail(ErrorBuilder, ErrorDetail)](ErrorDetailsExtensions_AddErrorDetail.md#adderrordetailerrorbuilder-errordetail) | Adds the specified error detail. |
| [AddErrorDetail(ErrorBuilder, String, String, String, ReadOnlySpan&lt;(String, Object)&gt;)](ErrorDetailsExtensions_AddErrorDetail.md#adderrordetailerrorbuilder-string-string-string-readonlyspanstring-object) | Adds a new error detail. |
| [GetErrorDetails(Error)](ErrorDetailsExtensions_GetErrorDetails.md) | Gets the error details of the error. |
| [WithErrorDetail(Error, ErrorDetail)](ErrorDetailsExtensions_WithErrorDetail.md#witherrordetailerror-errordetail) | Returns a copy of the error with the specified error detail added. |
| [WithErrorDetail(Error, String, String, String, ReadOnlySpan&lt;(String, Object)&gt;)](ErrorDetailsExtensions_WithErrorDetail.md#witherrordetailerror-string-string-string-readonlyspanstring-object) | Returns a copy of the error with a new error detail added. |
| [WithoutErrorDetails(Error)](ErrorDetailsExtensions_WithoutErrorDetails.md#withouterrordetailserror) | Returns a copy of the error without error details. |
| [WithoutErrorDetails(ErrorBuilder)](ErrorDetailsExtensions_WithoutErrorDetails.md#withouterrordetailserrorbuilder) | Removes the error details. |

## See Also
* [ErrorDetails](../ErrorDetails/ErrorDetails.md)
* [ErrorDetail](../ErrorDetail/ErrorDetail.md)
* [Error](../Error/Error.md)
* [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)
* [Problem Details Format](../../problem-details.md)
