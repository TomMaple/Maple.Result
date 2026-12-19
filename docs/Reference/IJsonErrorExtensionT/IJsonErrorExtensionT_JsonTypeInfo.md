# IJsonErrorExtension&lt;TSelf&gt;.JsonTypeInfo Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/IJsonErrorExtension.cs#L48" target="_blank">IJsonErrorExtension.cs</a>

Gets the JSON type information of the item.

```csharp
public static abstract JsonTypeInfo<TSelf> JsonTypeInfo { get; }
```

### Property Value
[JsonTypeInfo](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.metadata.jsontypeinfo-1)&lt;TSelf&gt;

The type information with which the item is written and read, e.g., `AppJsonContext.Default.AuditNote`.

## Remarks
Return the property of a source-generated [JsonSerializerContext](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonserializercontext), which is one cached instance. The names and the converters of the JSON are those of the context, not of the options of the host: the JSON of an item is the same in every service that uses the type.

## Examples
See [IJsonErrorExtension&lt;TSelf&gt;](IJsonErrorExtensionT.md#examples).

## See Also
* [IJsonErrorExtension&lt;TSelf&gt;](../IJsonErrorExtensionT/IJsonErrorExtensionT.md)
* [Source generation in System.Text.Json](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/source-generation)
