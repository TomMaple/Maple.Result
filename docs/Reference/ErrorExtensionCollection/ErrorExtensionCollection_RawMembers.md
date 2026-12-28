# ErrorExtensionCollection.RawMembers Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/ErrorExtensionCollection.cs#L98" target="_blank">ErrorExtensionCollection.cs</a>

Gets the members of a problem details object that no item has claimed, by their names.

```csharp
public IReadOnlyDictionary<string, object?> RawMembers { get; }
```

### Property Value
[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;

The raw members of the collection. Never `null`; empty by default.

## Remarks
A reader of problem details (e.g., of the body of a response of another service) keeps the members that are not standard members here, with their values as it read them; see [ErrorBuilder.SetRawMember(String, Object)](../ErrorBuilder/ErrorBuilder_SetRawMember.md). [TryGet&lt;T&gt;(T)](ErrorExtensionCollection_TryGet.md) reads a public item from the member that has its name, and [Metadata](../Metadata/Metadata.md) from all of them.

A member is removed when something takes its place or removes it:

* **Adding a public item,** e.g., with [Error.With&lt;T&gt;(T)](../Error/Error_With.md), removes the member that has its name, and setting a metadata value ([WithMetadata](../MetadataExtensions/MetadataExtensions_WithMetadata.md)) the member that has the name of its key. Adding a whole [Metadata](../Metadata/Metadata.md) item removes none.
* **Removing an item or a metadata value,** e.g., with [Error.Without&lt;T&gt;()](../Error/Error_Without.md) or [WithoutMetadata(Error, String)](../MetadataExtensions/MetadataExtensions_WithoutMetadata.md#withoutmetadataerror-string), removes the members that it is read from.

* **Names are compared ignoring case:** the lookups of the dictionary (the indexer, `ContainsKey`, `TryGetValue`) find a name in any case. The stored spelling is the one that is enumerated.
* **The values are as they were read:** their types depend on the reader (e.g., a [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)). A value can be `null`.
* The dictionary is read-only and cannot be modified, also through a cast (modifying methods of `IDictionary<string, object?>` throw a [NotSupportedException](https://learn.microsoft.com/dotnet/api/system.notsupportedexception)). The order of the members is not defined.

## See Also
* [ErrorExtensionCollection](ErrorExtensionCollection.md)
* [ErrorBuilder.SetRawMember(String, Object)](../ErrorBuilder/ErrorBuilder_SetRawMember.md)
* [IPublicErrorExtension&lt;TSelf&gt;.TryReadValue(Object, TSelf)](../IPublicErrorExtensionT/IPublicErrorExtensionT_TryReadValue.md)
