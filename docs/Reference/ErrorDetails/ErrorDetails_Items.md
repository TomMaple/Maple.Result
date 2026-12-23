# ErrorDetails.Items Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/ErrorDetails.cs#L72" target="_blank">ErrorDetails.cs</a>

Gets the error details, in the order in which they were added.

```csharp
public IReadOnlyList<ErrorDetail> Items { get; }
```

### Property Value
[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)&lt;[ErrorDetail](../ErrorDetail/ErrorDetail.md)&gt;

The error details of the item.

## Remarks
`error.GetErrorDetails()` ([ErrorDetailsExtensions.GetErrorDetails](../ErrorDetailsExtensions/ErrorDetailsExtensions_GetErrorDetails.md)) returns this list for the item of an error, and an empty one for an error without the item.

## See Also
* [ErrorDetails](ErrorDetails.md)
* [ErrorDetailsExtensions](../ErrorDetailsExtensions/ErrorDetailsExtensions.md)
