# InternalMetadata.Write() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadata.cs#L125" target="_blank">InternalMetadata.cs</a>

Writes the item as a text: a JSON object of the values, in the ordinal order of their keys.

```csharp
public string Write();
```

### Returns
[String](https://learn.microsoft.com/dotnet/api/system.string)

The text, which [TryRead(String, InternalMetadata)](InternalMetadata_TryRead.md) reads back.

## Remarks
It is the method of [IErrorExtension](../IErrorExtension/IErrorExtension.md) that a serializer calls to write the item for another .NET process, and that the equality of an [Error](../Error/Error.md) compares.

Items with the same keys (in the same spelling) and values write the same text, whatever the order in which the values were added, so they are equal as extension items of an error. Items whose keys differ in case are not equal.

## Examples
```csharp
var item = InternalMetadata.Empty
    .With("unit", "reports")
    .With("limit", 100);

Console.WriteLine(item.Write()); // {"limit":100,"unit":"reports"}
```

## See Also
* [InternalMetadata](InternalMetadata.md)
* [InternalMetadataExtensions](../InternalMetadataExtensions/InternalMetadataExtensions.md)
