# ErrorExtensionCollection.RawMembers Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.7/src/Maple.Result/ErrorExtensions/ErrorExtensionCollection.cs#L104" target="_blank">ErrorExtensionCollection.cs</a>

Gets the members of a problem details object that are not standard members, as they were read, by their names.

```csharp
public IReadOnlyDictionary<string, object?> RawMembers { get; }
```

### Property Value
[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;

The raw members of the collection. Never `null`; empty by default.

## Remarks
A reader of problem details (e.g., of the body of a response of another service) keeps the members that are not standard members here, with their values as it read them; see [ErrorBuilder.SetRawMember(String, Object)](../ErrorBuilder/ErrorBuilder_SetRawMember.md). A response does not tell which item a member belongs to, so an item is read from the members when the code asks for it, and the members stay here.

### What is read from the raw members
An item that is added in the code, e.g., with [Error.With&lt;T&gt;(T)](../Error/Error_With.md), is never here: it is in the [Entries](ErrorExtensionCollection_Entries.md). An item without an entry is read from the raw members, if it is public:

| Item | Read from |
| ---- | --------- |
| [Metadata](../Metadata/Metadata.md) | all the members |
| [ErrorDetails](../ErrorDetails/ErrorDetails.md) | the member `errors` |
| Another public item ([IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md)) | the member that has its name ([MemberName](../IPublicErrorExtensionT/IPublicErrorExtensionT_MemberName.md)) |
| [InternalMetadata](../InternalMetadata/InternalMetadata.md), and any other item that is not public | never |

So one member can be both a metadata value and another item.

### When a member is removed
* **Adding a public item,** e.g., with [Error.With&lt;T&gt;(T)](../Error/Error_With.md), removes the member that has its name, and setting a metadata value ([WithMetadata](../MetadataExtensions/MetadataExtensions_WithMetadata.md)) the member that has the name of its key. Adding a whole [Metadata](../Metadata/Metadata.md) item removes none.
* **Removing an item or a metadata value,** e.g., with [Error.Without&lt;T&gt;()](../Error/Error_Without.md) or [WithoutMetadata(Error, String)](../MetadataExtensions/MetadataExtensions_WithoutMetadata.md#withoutmetadataerror-string), removes the members that it is read from.

[MetadataExtensions](../MetadataExtensions/MetadataExtensions.md#a-key-that-is-in-the-raw-members) shows what each method that changes the metadata does to a raw member with its key.

### Names and values
* **Names are compared ignoring case:** the lookups of the dictionary (the indexer, `ContainsKey`, `TryGetValue`) find a name in any case. The stored spelling is the one that is enumerated.
* **The values are as they were read:** their types depend on the reader (e.g., a [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)). A value can be `null`.
* The dictionary is read-only and cannot be modified, also through a cast (modifying methods of `IDictionary<string, object?>` throw a [NotSupportedException](https://learn.microsoft.com/dotnet/api/system.notsupportedexception)). The order of the members is not defined.

## Examples
A service answers with this body:
```json
{
  "type": "https://example.com/limit-exceeded",
  "title": "Cannot generate the report.",
  "status": 429,
  "traceId": "abc",
  "orderId": 7,
  "quota": { "Limit": 100, "Remaining": 0 }
}
```

The raw members of the error that is read from it are `traceId`, `orderId` and `quota`:
```csharp
// The item of the application whose MemberName is "quota" is read from that member only.
if (error.TryGet<QuotaDetails>(out var quota))
    Console.WriteLine(quota.Remaining);  // 0

// The metadata has all of them, also the quota.
foreach (var (key, value) in error.GetMetadata())
    Console.WriteLine($"{key}: {value}");
```

## See Also
* [ErrorExtensionCollection](ErrorExtensionCollection.md)
* [ErrorBuilder.SetRawMember(String, Object)](../ErrorBuilder/ErrorBuilder_SetRawMember.md)
* [IPublicErrorExtension&lt;TSelf&gt;.TryReadValue(Object, TSelf)](../IPublicErrorExtensionT/IPublicErrorExtensionT_TryReadValue.md)
