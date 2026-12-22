# InternalMetadata.TryRead(String, InternalMetadata) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.cs#L136" target="_blank">InternalMetadata.cs</a>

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

A value that was written with its type is read as that type: an `Int32` as an `Int32`, and a `DateOnly` as a `DateOnly`. A list is read as a read-only list (`IReadOnlyList<Object>`) and a dictionary as a read-only dictionary (`IReadOnlyDictionary<String, Object>`), whatever the collection was.

A text of plain JSON is read too:

* **A number without a type** is an `Int64`, or the first of `UInt64`, `Decimal` and `Double` that holds it.
* **A value with the name of a type that is not written with its type** (e.g., `{"$type":"Acme.Plan","$text":"basic"}`), **or with a text that its type cannot read,** is read as that text, a `String`.

[TryGetInternalMetadata](../InternalMetadataExtensions/InternalMetadataExtensions_TryGetInternalMetadata.md) reads a value as the type that the caller asks for, so the code that reads a value does not depend on where the error came from.

A text that is not JSON, or JSON that is not an object (e.g., an array), is not read.

## See Also
* [InternalMetadata](InternalMetadata.md)
* [InternalMetadataExtensions](../InternalMetadataExtensions/InternalMetadataExtensions.md)
