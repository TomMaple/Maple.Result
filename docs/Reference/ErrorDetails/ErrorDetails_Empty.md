# ErrorDetails.Empty Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/ErrorDetails.cs#L67" target="_blank">ErrorDetails.cs</a>

Gets the item without error details.

```csharp
public static ErrorDetails Empty { get; }
```

### Property Value
[ErrorDetails](../ErrorDetails/ErrorDetails.md)

The item without error details. It is one shared instance.

## Remarks
It is the start of an item that is built by hand, e.g., `ErrorDetails.Empty.With(errorDetail)`. An error that has no error details has no item at all, not this one.

## See Also
* [ErrorDetails](ErrorDetails.md)
* [ErrorDetailsExtensions](../ErrorDetailsExtensions/ErrorDetailsExtensions.md)
