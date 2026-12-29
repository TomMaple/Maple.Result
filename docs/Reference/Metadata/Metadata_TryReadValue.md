# Metadata.TryReadValue(Object, Metadata) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/Metadata.cs#L304" target="_blank">Metadata.cs</a>

Reads an item from the value that [GetValue()](Metadata_GetValue.md#getvalue) returned: each entry becomes a plain value.

```csharp
[EditorBrowsable(EditorBrowsableState.Never)]
public static bool TryReadValue(object? value, out Metadata? item);
```

### Parameters
#### `value` [Object](https://learn.microsoft.com/dotnet/api/system.object)
A dictionary with text keys of plain values or JSON elements, or a [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) that is an object.

#### `item` [Metadata](../Metadata/Metadata.md)
When this method returns, the item; `null` if no entry was read.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if at least one entry was read; otherwise, `false`. This method throws only for an element of a disposed [JsonDocument](https://learn.microsoft.com/dotnet/api/system.text.json.jsondocument).

## Remarks
It is the method of [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md), for a value that a library wrote under the suggested name of the item.

A number, a text, a boolean, a list, a dictionary and a [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) are read, as the plain values that [TryRead(String, Metadata)](Metadata_TryRead.md#tryreadstring-metadata) gives for a text of plain JSON. An entry whose value is of a type that is not written (an object of another type), that has a text or a name that is not valid Unicode (e.g., the escape of a lone surrogate, `\ud800`), or that is a collection that throws while it is enumerated, is left out.

**An error that was read from a problem details response has no member of that name:** each value is a member of its own. For such an error, [Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md) reads the item from all the [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md) of the error, in the same way.

## See Also
* [Metadata](Metadata.md)
* [MetadataExtensions](../MetadataExtensions/MetadataExtensions.md)
