# Metadata.TryReadMembers(IReadOnlyDictionary&lt;String, Object&gt;, Metadata) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/Metadata.cs#L172" target="_blank">Metadata.cs</a>

Reads an item from the members of a response that no other code has read: each member becomes a plain value.

```csharp
public static bool TryReadMembers(IReadOnlyDictionary<string, object?> members, out Metadata? item);
```

### Parameters
#### `members` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;
The members, with plain values or JSON elements.

#### `item` [Metadata](../Metadata/Metadata.md)
When this method returns, the item; `null` if no member was read.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if at least one member was read; otherwise, `false`.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `members` is `null`.

## Remarks
It is the method of [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md) that [Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md) calls for an error that was read from a response (e.g., by *Maple.Result.Extensions.HttpClient*): the members that no item has claimed are the [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md) of the error, and this item reads all of them.

A number, a text, a boolean, a list, a dictionary and a [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) are read, as the plain values that [TryRead(String, Metadata)](Metadata_TryRead.md) gives. A member whose value is of a type that is not written (an object of another type) is left out.

## See Also
* [Metadata](Metadata.md)
* [MetadataExtensions](../MetadataExtensions/MetadataExtensions.md)
