# ErrorDetailsExtensions.GetErrorDetails(Error) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/ErrorDetailsExtensions.cs#L37" target="_blank">ErrorDetailsExtensions.cs</a>

Gets the error details of the error: the occurrences of the error, e.g., one for each property that failed a validation.

```csharp
public static IReadOnlyList<ErrorDetail> GetErrorDetails(this Error error);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

### Returns
[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)&lt;[ErrorDetail](../ErrorDetail/ErrorDetail.md)&gt;

The error details of the [ErrorDetails](../ErrorDetails/ErrorDetails.md) item of the error, in the order in which they were added; an empty list if the error has none.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `error` is `null`.

## Remarks
It is a method, not a property: the error details are read from the extension items of the error ([Error.Extensions](../Error/Error_Extensions.md)), which may have to be read from their written form first, e.g., after the error came from another process.

For an error that was read from a response (e.g., by *Maple.Result.Extensions.HttpClient*), the error details are read from the member `errors` of the response.

## Examples
```csharp
foreach (var errorDetail in error.GetErrorDetails())
    Console.WriteLine($"{errorDetail.PropertyPointer}: {errorDetail.Detail}");
```

## See Also
* [ErrorDetailsExtensions](ErrorDetailsExtensions.md)
* [ErrorDetails](../ErrorDetails/ErrorDetails.md)
* [ErrorDetail](../ErrorDetail/ErrorDetail.md)
