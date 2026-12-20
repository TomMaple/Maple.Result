# InternalMetadata.TryRead(String, InternalMetadata) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.cs#L125" target="_blank">InternalMetadata.cs</a>

Reads an item from the text that [Write()](InternalMetadata_Write.md) returned.

```csharp
public static bool TryRead(string? value, out InternalMetadata? item);
```

### Parameters
#### `value` [String](https://learn.microsoft.com/dotnet/api/system.string)
The written text: a JSON object.

#### `item` [InternalMetadata](../InternalMetadata/InternalMetadata.md)
When this method returns, the item; `null` if the `value` is not a JSON object, or is nested deeper than an item writes.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the item was read; otherwise, `false`. This method never throws.

## Remarks
It is the method of [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md) that [Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md) calls for an item that another .NET process wrote. Application code rarely calls it.

A member of the object is read as a plain value: `null`, a `Boolean`, a `String`, a number (an `Int64`, or the first of `UInt64`, `Decimal` and `Double` that holds it), a read-only list (`IReadOnlyList<Object>`) or a read-only dictionary (`IReadOnlyDictionary<String, Object>`) of such values. The type that a value had before it was written is not kept: an `Int32` is read as an `Int64`, and a `DateOnly` as its text. [TryGetInternalMetadata](../InternalMetadataExtensions/InternalMetadataExtensions_TryGetInternalMetadata.md) reads such a value as the type that the caller asks for, so the code that reads a value does not depend on where the error came from.

A text that is not JSON, or JSON that is not an object (e.g., an array), is not read.

## See Also
* [InternalMetadata](InternalMetadata.md)
* [InternalMetadataExtensions](../InternalMetadataExtensions/InternalMetadataExtensions.md)
