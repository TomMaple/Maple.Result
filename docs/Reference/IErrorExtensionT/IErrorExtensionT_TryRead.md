# IErrorExtension&lt;TSelf&gt;.TryRead(String, TSelf) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/IErrorExtension.cs#L76" target="_blank">IErrorExtension.cs</a>

Creates an item from the text that [Write()](../IErrorExtension/IErrorExtension_Write.md) returned.

```csharp
public static abstract bool TryRead(string? value, out TSelf? item);
```

### Parameters
#### `value` [String](https://learn.microsoft.com/dotnet/api/system.string)
The written value of an item, e.g., one that another process wrote. It can be `null`, damaged, or of another version of the item.

#### `item` TSelf
When this method returns, the item if the `value` was read; otherwise, `null`. It is not `null` when the method returns `true`.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the item was read; otherwise, `false`.

## Remarks
[Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md) calls it for an item that was read from another .NET process, when the code asks for the item.

**This method does not throw:** the value comes from outside the process, and reading an error must not fail because of one item. A value that cannot be read gives `false`, and the error keeps the entry as it is.

An item that is written as JSON gets this method from [IJsonErrorExtension&lt;TSelf&gt;](../IJsonErrorExtensionT/IJsonErrorExtensionT.md).

## Examples
See [IErrorExtension.Write()](../IErrorExtension/IErrorExtension_Write.md#examples).

## See Also
* [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md)
* [IErrorExtension.Write()](../IErrorExtension/IErrorExtension_Write.md)
* [ErrorExtensionCollection.TryGet&lt;T&gt;(T)](../ErrorExtensionCollection/ErrorExtensionCollection_TryGet.md)
