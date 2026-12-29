# Metadata.GetValue Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Returns the values as plain values, for a library that builds an output (e.g., a response).

## Overloads
| Name | Description |
| ---- | ----------- |
| [GetValue()](#getvalue) | Returns the values as plain values, each under its key. |
| [GetValue(MetadataTypeRegistry, JsonSerializerOptions)](#getvaluemetadatatyperegistry-jsonserializeroptions) | Returns the values as plain values, also those of the registered types. |


## GetValue()
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/Metadata.cs#L178" target="_blank">Metadata.cs</a>

Returns the values as plain values, each under its key. A value of a type that is not written is left out.

```csharp
[EditorBrowsable(EditorBrowsableState.Never)]
public IReadOnlyDictionary<string, object?> GetValue();
```

### Returns
[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;

The values. A value is `null`, a `Boolean`, a `String`, a number (an `Int64`, or the first of `UInt64`, `Decimal` and `Double` that holds it), a read-only list or a read-only dictionary of such values. A `Char`, a date, a time, a `TimeSpan` and a `Guid` are a `String` in one invariant format, and an enum is its number.

### Remarks
It is the value of the item for a library that builds an output. One that does not know the type of the item calls [IPublicErrorExtension.GetValue()](../IPublicErrorExtension/IPublicErrorExtension_GetValue.md) and gets the same dictionary as an `Object`, which it writes under the suggested name ([MemberName](Metadata_MemberName.md)). **A package that writes problem details knows the type and writes each entry as a member of the response.**

A value of a type that is not written (an object of a type of the application) is left out, and so is a list or a dictionary that throws while it is enumerated, see [Metadata](Metadata.md#values). Every other value is returned, also one under a key that a response cannot have (e.g., a blank key, or the name of a standard member such as `type`): the package that writes the response leaves that member out. See [Problem Details Format](../../problem-details.md).


## GetValue(MetadataTypeRegistry, JsonSerializerOptions)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/Metadata.cs#L205" target="_blank">Metadata.cs</a>

Returns the values as plain values, each under its key, also those of the registered types.

```csharp
[EditorBrowsable(EditorBrowsableState.Never)]
public IReadOnlyDictionary<string, object?> GetValue(MetadataTypeRegistry registry, JsonSerializerOptions? options = null);
```

### Parameters
#### `registry` [MetadataTypeRegistry](../MetadataTypeRegistry/MetadataTypeRegistry.md)
The registered types. The registry becomes read-only (see [IsReadOnly](../MetadataTypeRegistry/MetadataTypeRegistry_IsReadOnly.md)).

#### `options` [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions)
The options of the host that writes the response, which an enum is written with; `null` to write its number.

### Returns
[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;

The values, as [GetValue()](#getvalue) returns them.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `registry` is `null`.

### Remarks
* **A value of a type that was registered with its JSON type information** is the plain value of its JSON, e.g., a read-only dictionary for an object.
* **A value of any other registered type** is its text.
* **An enum** is written as the `options` say: its number by default, or a text with a [JsonStringEnumConverter](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonstringenumconverter), in the naming policy of the converter. When the `options` have no information for the type of the enum (e.g., under Native AOT), it is its number. Options without a [TypeInfoResolver](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions.typeinforesolver) get the default one and become read-only, as when a [JsonSerializer](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializer) uses them. [WriteEnumsAsNumbers](../MetadataTypeRegistry/MetadataTypeRegistry_WriteEnumsAsNumbers.md) does not count here.
* **A value of a type that is neither built in nor registered** is left out, and so is a value whose function or converter throws.

### Examples
```csharp
var registry = new MetadataTypeRegistry()
    .Register<Version>(version => version.ToString(), Version.Parse);
var options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
{
    Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
};
var item = Metadata.Empty
    .With("version", new Version(1, 2))
    .With("day", DayOfWeek.Friday);

var values = item.GetValue(registry, options);
Console.WriteLine(values["version"]); // 1.2
Console.WriteLine(values["day"]);     // friday
```

## See Also
* [Metadata](Metadata.md)
* [MetadataExtensions](../MetadataExtensions/MetadataExtensions.md)
