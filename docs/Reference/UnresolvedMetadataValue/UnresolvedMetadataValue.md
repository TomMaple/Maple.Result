# UnresolvedMetadataValue Record
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/UnresolvedMetadataValue.cs" target="_blank">UnresolvedMetadataValue.cs</a>

A metadata value of an [Error](../Error/Error.md) that was read from another .NET process and whose type is not known here, or whose text its type cannot read.

```csharp
public sealed record UnresolvedMetadataValue
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → UnresolvedMetadataValue

## Examples
```csharp
var text = """{"plan":{"$type":"Acme.Plan","$text":"basic"}}""";
Metadata.TryRead(text, out var metadata);

var value = (UnresolvedMetadataValue)metadata!.Values["plan"]!;
Console.WriteLine(value.TypeName);             // Acme.Plan
Console.WriteLine(value.Text);                 // basic
Console.WriteLine(metadata.Write() == text);   // True
```

## Remarks
The value is kept as it was read and is written back unchanged, so a service passes on what it does not understand. Register the type in a [MetadataTypeRegistry](../MetadataTypeRegistry/MetadataTypeRegistry.md) to read the value as its type.

[TryGetMetadata](../MetadataExtensions/MetadataExtensions_TryGetMetadata.md) reads the value as its text, e.g., as a `String` or an enum. In a response, the value is its text.

The record is immutable and has no public constructor.

## Properties
| Name | Description |
| ---- | ----------- |
| [Text](UnresolvedMetadataValue_Text.md) | Gets the text of the value, as its type wrote it. |
| [TypeName](UnresolvedMetadataValue_TypeName.md) | Gets the name of the type of the value, with its namespace. |

## See Also
* [MetadataTypeRegistry](../MetadataTypeRegistry/MetadataTypeRegistry.md)
* [Metadata](../Metadata/Metadata.md)
* [InternalMetadata](../InternalMetadata/InternalMetadata.md)
