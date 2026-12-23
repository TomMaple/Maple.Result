# ErrorDetails Class
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/ErrorDetails.cs" target="_blank">ErrorDetails.cs</a>


The error details of an [Error](../Error/Error.md): the occurrences of the error, e.g., one for each property that failed a validation.

```csharp
public sealed class ErrorDetails : IPublicErrorExtension<ErrorDetails>
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → ErrorDetails

Implements [IPublicErrorExtension](../IPublicErrorExtensionT/IPublicErrorExtensionT.md)&lt;[ErrorDetails](ErrorDetails.md)&gt;

## Examples
```csharp
var error = Error.Validation(
        ErrorUri.Tag("tag:example.com,2026:errors:invalid-order"),
        "Invalid order",
        "The order is not valid.")
    .WithErrorDetail("#/email", "The email is required.")
    .WithErrorDetail(ErrorDetail.Pointer("lines", 0, "quantity"), "The quantity must be positive.");

foreach (var errorDetail in error.GetErrorDetails())
    Console.WriteLine($"{errorDetail.PropertyPointer}: {errorDetail.Detail}");

// The item itself, as any other extension item:
if (error.TryGet<ErrorDetails>(out var details))
    Console.WriteLine(details.Items.Count); // 2
```

## Remarks
This is an extension item (see [IErrorExtension](../IErrorExtension/IErrorExtension.md)): an error has at most one, which holds the whole list of [ErrorDetail](../ErrorDetail/ErrorDetail.md) objects. It is a public item ([IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md)): a library that builds an output from an error gets the list as plain values under the suggested name `errors` ([ProblemDetailsMembers.Errors](../Http/ProblemDetailsMembers.md)), or reads [Items](ErrorDetails_Items.md) to build its own shape of them.

The extension methods of [ErrorDetailsExtensions](../ErrorDetailsExtensions/ErrorDetailsExtensions.md) read and change the item of an error, so the item is rarely named in application code.

### In a response
A package that writes problem details (e.g., *Maple.Result.Extensions.AspNetCore*) writes the error above with the member:

```json
"errors": [
  { "detail": "The email is required.", "pointer": "#/email" },
  { "detail": "The quantity must be positive.", "pointer": "/lines/0/quantity" }
]
```

An error that is read from a response gets its error details back from that member, see [TryReadValue](ErrorDetails_TryReadValue.md). See [`errors`](../../problem-details.md#error-details-errors).

### Immutability
The item is immutable: [With](ErrorDetails_With.md) returns a new one.

## Properties
| Name | Description |
| ---- | ----------- |
| [Empty](ErrorDetails_Empty.md) | Gets the item without error details. |
| [Items](ErrorDetails_Items.md) | Gets the error details, in the order in which they were added. |
| [MemberName](ErrorDetails_MemberName.md) | Gets the name that the item suggests for its value: `errors`. |

## Methods
| Name | Description |
| ---- | ----------- |
| [GetValue()](ErrorDetails_GetValue.md) | Returns the error details as plain values. |
| [TryRead(String, ErrorDetails)](ErrorDetails_TryRead.md) | Reads an item from its written text. |
| [TryReadValue(Object, ErrorDetails)](ErrorDetails_TryReadValue.md) | Reads an item from its value, e.g., the member `errors` of a response. |
| [With(ErrorDetail)](ErrorDetails_With.md) | Returns a copy of the item with an error detail at the end. |
| [Write()](ErrorDetails_Write.md) | Writes the item as a text. |

## See Also
* [ErrorDetailsExtensions](../ErrorDetailsExtensions/ErrorDetailsExtensions.md)
* [ErrorDetail](../ErrorDetail/ErrorDetail.md)
* [Error.Extensions](../Error/Error_Extensions.md)
* [Problem Details Format](../../problem-details.md)
