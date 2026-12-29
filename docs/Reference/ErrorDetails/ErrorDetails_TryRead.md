# ErrorDetails.TryRead(String, ErrorDetails) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/ErrorDetails.cs#L146" target="_blank">ErrorDetails.cs</a>

Reads an item from the text that [Write()](ErrorDetails_Write.md) returned.

```csharp
[EditorBrowsable(EditorBrowsableState.Never)]
public static bool TryRead(string? value, out ErrorDetails? item);
```

### Parameters
#### `value` [String](https://learn.microsoft.com/dotnet/api/system.string)
The written text: a JSON array.

#### `item` [ErrorDetails](../ErrorDetails/ErrorDetails.md)
When this method returns, the item; `null` if the `value` is not a JSON array of error details.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the item was read; otherwise, `false`. This method never throws.

## Remarks
It is the method of [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md) that [Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md) calls for an item that another .NET process wrote. Application code rarely calls it.

The text has to be what [Write()](ErrorDetails_Write.md) writes: one entry that is not an error detail (e.g., without a `detail`, or with a `pointer` that is not a JSON Pointer) makes the whole text unreadable. So does a text that is not valid Unicode (e.g., the escape of a lone surrogate, `\ud800`). The member of a response is read with more tolerance, see [TryReadValue](ErrorDetails_TryReadValue.md).

## See Also
* [ErrorDetails](ErrorDetails.md)
* [ErrorDetailsExtensions](../ErrorDetailsExtensions/ErrorDetailsExtensions.md)
