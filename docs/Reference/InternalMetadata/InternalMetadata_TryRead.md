# InternalMetadata.TryRead Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Reads an item from its written text.

## Overloads
| Name | Description |
| ---- | ----------- |
| [TryRead(String, InternalMetadata)](#tryreadstring-internalmetadata) | Reads an item from its written text. |
| [TryRead(String, MetadataTypeRegistry, InternalMetadata)](#tryreadstring-metadatatyperegistry-internalmetadata) | Reads an item from its written text, with the values of the registered types. |


## TryRead(String, InternalMetadata)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.cs#L184" target="_blank">InternalMetadata.cs</a>

Reads an item from the text that [Write()](InternalMetadata_Write.md#write) returned.

```csharp
[EditorBrowsable(EditorBrowsableState.Never)]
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

### Remarks
It is the method of [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md) that [Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md) calls for an item that another .NET process wrote. Application code rarely calls it.

A value that was written with its type is read as that type: an `Int32` as an `Int32`, and a `DateOnly` as a `DateOnly`. A list is read as a read-only list (`IReadOnlyList<Object>`) and a dictionary as a read-only dictionary (`IReadOnlyDictionary<String, Object>`), whatever the collection was.

A text of plain JSON is read too:

* **A number without a type** is an `Int64`, or the first of `UInt64`, `Decimal` and `Double` that holds it.
* **A value with the name of a type that is not known** (e.g., `{"$type":"Acme.Plan","$text":"basic"}`, or an enum), **or with a text that its type cannot read,** is an [UnresolvedMetadataValue](../UnresolvedMetadataValue/UnresolvedMetadataValue.md), which keeps the name and the text and is written back unchanged.

[TryGetInternalMetadata](../InternalMetadataExtensions/InternalMetadataExtensions_TryGetInternalMetadata.md) reads a value as the type that the caller asks for, so the code that reads a value does not depend on where the error came from.

A text that is not JSON, or JSON that is not an object (e.g., an array), is not read. Neither is JSON with a text or a name that is not valid Unicode (e.g., the escape of a lone surrogate, `\ud800`).


## TryRead(String, MetadataTypeRegistry, InternalMetadata)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.cs#L209" target="_blank">InternalMetadata.cs</a>

Reads an item from the text that [Write(MetadataTypeRegistry)](InternalMetadata_Write.md#writemetadatatyperegistry) returned, with the values of the registered types.

```csharp
[EditorBrowsable(EditorBrowsableState.Never)]
public static bool TryRead(string? value, MetadataTypeRegistry registry, out InternalMetadata? item);
```

### Parameters
#### `value` [String](https://learn.microsoft.com/dotnet/api/system.string)
The written text: a JSON object.

#### `registry` [MetadataTypeRegistry](../MetadataTypeRegistry/MetadataTypeRegistry.md)
The registered types. The registry becomes read-only (see [IsReadOnly](../MetadataTypeRegistry/MetadataTypeRegistry_IsReadOnly.md)).

#### `item` [InternalMetadata](../InternalMetadata/InternalMetadata.md)
When this method returns, the item; `null` if the `value` is not a JSON object, or is nested deeper than an item writes.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the item was read; otherwise, `false`.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `registry` is `null`.

### Remarks
A value of a registered type is read as that type. The other values are read as [TryRead(String, InternalMetadata)](#tryreadstring-internalmetadata) reads them: a value whose type is not known, or whose text its type cannot read, is an [UnresolvedMetadataValue](../UnresolvedMetadataValue/UnresolvedMetadataValue.md). A function of the registry that throws gives such a value too.

A serializer calls this method with the registry of its options, instead of leaving the entry of the item unresolved.

## See Also
* [InternalMetadata](InternalMetadata.md)
* [InternalMetadataExtensions](../InternalMetadataExtensions/InternalMetadataExtensions.md)
