# ErrorExtensionCollection.Entries Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/ErrorExtensionCollection.cs#L78" target="_blank">ErrorExtensionCollection.cs</a>

Gets every entry of the collection, in the order of addition: the items, and the unresolved entries.

```csharp
public IReadOnlyList<ErrorExtensionEntry> Entries { get; }
```

### Property Value
[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)&lt;[ErrorExtensionEntry](../ErrorExtensionEntry/ErrorExtensionEntry.md)&gt;

The entries of the collection. Never `null`; empty by default.

## Remarks
An entry has the name of the type of an item and its written value. Use it in the code that sends an error to another .NET process (e.g., a JSON converter), which writes each entry, the unresolved ones unchanged. To read an item, use [TryGet&lt;T&gt;(T)](ErrorExtensionCollection_TryGet.md); to handle every item, enumerate the collection.

The list has at most one entry of a type name. It is read-only and cannot be modified, also through a cast.

## Examples
```csharp
foreach (var entry in error.Extensions.Entries)
    Console.WriteLine($"{entry.TypeName}: {entry.Value} (unresolved: {entry.IsUnresolved})");
```

## See Also
* [ErrorExtensionCollection](ErrorExtensionCollection.md)
* [ErrorExtensionEntry](../ErrorExtensionEntry/ErrorExtensionEntry.md)
* [ErrorBuilder.SetUnresolved(String, String)](../ErrorBuilder/ErrorBuilder_SetUnresolved.md)
