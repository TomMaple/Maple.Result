# ErrorDetails.With(ErrorDetail) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/ErrorDetails.cs#L154" target="_blank">ErrorDetails.cs</a>

Returns a copy of the item with an error detail at the end.

```csharp
public ErrorDetails With(ErrorDetail errorDetail);
```

### Parameters
#### `errorDetail` [ErrorDetail](../ErrorDetail/ErrorDetail.md)
The error detail to add.

### Returns
[ErrorDetails](../ErrorDetails/ErrorDetails.md)

A new item with the error detail.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `errorDetail` is `null`.

## Remarks
The current item is not changed. To add an error detail to an error, use `error.WithErrorDetail(…)` ([ErrorDetailsExtensions.WithErrorDetail](../ErrorDetailsExtensions/ErrorDetailsExtensions_WithErrorDetail.md)), which does this for the item of the error.

## See Also
* [ErrorDetails](ErrorDetails.md)
* [ErrorDetailsExtensions](../ErrorDetailsExtensions/ErrorDetailsExtensions.md)
