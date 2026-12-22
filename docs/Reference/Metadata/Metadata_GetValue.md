# Metadata.GetValue() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/Metadata.cs#L139" target="_blank">Metadata.cs</a>

Returns the values as plain values, each under its key. A value of a type that is not written is left out.

```csharp
public IReadOnlyDictionary<string, object?> GetValue();
```

### Returns
[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;

The values. A value is `null`, a `Boolean`, a `String`, a number (an `Int64`, or the first of `UInt64`, `Decimal` and `Double` that holds it), a read-only list or a read-only dictionary of such values. A `Char`, a date, a time, a `TimeSpan` and a `Guid` are a `String` in one invariant format.

## Remarks
It is the value of the item for a library that builds an output. One that does not know the type of the item calls [IPublicErrorExtension.GetValue()](../IPublicErrorExtension/IPublicErrorExtension_GetValue.md) and gets the same dictionary as an `Object`, which it writes under the suggested name ([MemberName](Metadata_MemberName.md)). **A package that writes problem details knows the type and writes each entry as a member of the response.**

A value of a type that is not written (e.g., an enum, or an object of a type of the application) is left out, see [Metadata](Metadata.md#values). Every other value is returned, also one under a key that a response cannot have (e.g., a blank key, or the name of a standard member such as `type`): the package that writes the response leaves that member out. See [Problem Details Format](../../problem-details.md).

## See Also
* [Metadata](Metadata.md)
* [MetadataExtensions](../MetadataExtensions/MetadataExtensions.md)
