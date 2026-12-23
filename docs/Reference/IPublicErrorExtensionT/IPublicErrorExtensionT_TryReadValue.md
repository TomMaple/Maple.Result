# IPublicErrorExtension&lt;TSelf&gt;.TryReadValue(Object, TSelf) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/IPublicErrorExtension.cs#L92" target="_blank">IPublicErrorExtension.cs</a>

Creates an item from the value that [GetValue()](../IPublicErrorExtension/IPublicErrorExtension_GetValue.md) returned, e.g., the one of a member of the response of another service.

```csharp
public static abstract bool TryReadValue(object? value, out TSelf? item);
```

### Parameters
#### `value` [Object](https://learn.microsoft.com/dotnet/api/system.object)
The value: a plain value or a [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement).

#### `item` `TSelf`
When this method returns, the item; `null` if the `value` does not hold it.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the item was read; otherwise, `false`.

## Remarks
[Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md) calls it for an error that was read from a response (e.g., by *Maple.Result.Extensions.HttpClient*) and has no entry of the type: the item gets the value of the [raw member](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md) that has its [MemberName](IPublicErrorExtensionT_MemberName.md).

The value comes from another service: it can be of another type than the item gave (e.g., a [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) where the item gave a number), and the form depends on the reader of the response. **This method does not throw:** a value that the item cannot read gives `false`.

## Examples
See [IPublicErrorExtension.GetValue()](../IPublicErrorExtension/IPublicErrorExtension_GetValue.md#examples).

## See Also
* [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md)
* [IPublicErrorExtension.GetValue()](../IPublicErrorExtension/IPublicErrorExtension_GetValue.md)
* [ErrorExtensionCollection.RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md)
