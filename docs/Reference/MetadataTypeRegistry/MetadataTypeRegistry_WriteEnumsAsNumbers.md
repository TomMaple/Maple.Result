# MetadataTypeRegistry.WriteEnumsAsNumbers Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/MetadataTypeRegistry.cs#L68" target="_blank">MetadataTypeRegistry.cs</a>

Gets or sets a value indicating whether an enum is written for another .NET process by its number instead of its name.

```csharp
public bool WriteEnumsAsNumbers { get; set; }
```

### Property Value
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` to write the number; `false` to write the name. The default is `false`.

### Exceptions
[InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception)

The property is set when the registry is read-only.

## Remarks
A name is readable in a log and stays right when the members are numbered again; a number stays right when a member is renamed. [TryGetMetadata](../MetadataExtensions/MetadataExtensions_TryGetMetadata.md) reads both.

A response is not affected: there, an enum is written as the JSON options of the host say, see [Metadata.GetValue(MetadataTypeRegistry, JsonSerializerOptions)](../Metadata/Metadata_GetValue.md#getvaluemetadatatyperegistry-jsonserializeroptions).

## See Also
* [MetadataTypeRegistry](MetadataTypeRegistry.md)
