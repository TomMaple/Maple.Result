# Metadata.GetMembers() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/Metadata.cs#L122" target="_blank">Metadata.cs</a>

Returns the values as the members of a response: each value under its key, as a plain value. A value of a type that is not written is left out.

```csharp
public IReadOnlyDictionary<string, object?> GetMembers();
```

### Returns
[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;

The members. A value is `null`, a `Boolean`, a `String`, a number (an `Int64`, or the first of `UInt64`, `Decimal` and `Double` that holds it), a read-only list or a read-only dictionary of such values. A `Char`, a date, a time, a `TimeSpan` and a `Guid` are a `String` in one invariant format.

## Remarks
It is the method of [IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md) that a package which writes a response calls, without knowing the type of the item.

A value of a type that is not written (e.g., an enum, or an object of a type of the application) is left out, see [Metadata](Metadata.md#values). Every other value is returned, also one under a key that a response cannot have (e.g., a blank key, or the name of a standard member such as `type`): the package that writes the response leaves that member out. See [Problem Details Format](../../problem-details.md).

## See Also
* [Metadata](Metadata.md)
* [MetadataExtensions](../MetadataExtensions/MetadataExtensions.md)
