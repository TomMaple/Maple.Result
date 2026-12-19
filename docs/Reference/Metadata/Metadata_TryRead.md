# Metadata.TryRead(String, Metadata) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/Metadata.cs#L84" target="_blank">Metadata.cs</a>

Reads an item from the text that [Write()](Metadata_Write.md) returned.

```csharp
public static bool TryRead(string? value, out Metadata? item);
```

### Parameters
#### `value` [String](https://learn.microsoft.com/dotnet/api/system.string)
The written text: a JSON object.

#### `item` [Metadata](../Metadata/Metadata.md)
When this method returns, the item; `null` if the `value` is not a JSON object.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the item was read; otherwise, `false`. This method never throws.

## Remarks
It is the method of [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md) that [Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md) calls for an item that another .NET process wrote. Application code rarely calls it.

A member of the object is read as the [MetadataValue](../MetadataValue/MetadataValue.md) of its JSON kind. A text that is not JSON, or JSON that is not an object (e.g., an array), is not read.

## See Also
* [Metadata](Metadata.md)
* [MetadataExtensions](../MetadataExtensions/MetadataExtensions.md)
