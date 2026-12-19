# IPublicJsonErrorExtension&lt;TSelf&gt; Interface
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/IPublicJsonErrorExtension.cs" target="_blank">IPublicJsonErrorExtension.cs</a>

An extension item of an [Error](../Error/Error.md) of the type `TSelf` that a response may carry as one member, whose value is the JSON of the item: the item names its type information and its member, and the interface writes and reads it.

```csharp
public interface IPublicJsonErrorExtension<TSelf> : IJsonErrorExtension<TSelf>, IPublicErrorExtension<TSelf>
```

### Type Parameters
#### `TSelf`
The type that implements the interface: a class that implements `IPublicJsonErrorExtension<TSelf>` (`where TSelf : class, IPublicJsonErrorExtension<TSelf>`).

Implements [IJsonErrorExtension&lt;TSelf&gt;](../IJsonErrorExtensionT/IJsonErrorExtensionT.md), [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md), [IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md), [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md), [IErrorExtension](../IErrorExtension/IErrorExtension.md)

## Examples
```csharp
public sealed record QuotaDetails(int Limit, int Remaining) : IPublicJsonErrorExtension<QuotaDetails>
{
    public static JsonTypeInfo<QuotaDetails> JsonTypeInfo => AppJsonContext.Default.QuotaDetails;

    public static string MemberName => "quota";
}

[JsonSerializable(typeof(QuotaDetails))]
internal sealed partial class AppJsonContext : JsonSerializerContext;
```

```csharp
var error = Error.LimitExceeded(
        ErrorUri.Tag("tag:example.com,2026:errors:api/reports/limit-exceeded"),
        "Cannot generate the report.")
    .With(new QuotaDetails(Limit: 100, Remaining: 0));
```

A package that writes problem details then writes the member `quota`:

```json
{
  "type": "tag:example.com,2026:errors:api/reports/limit-exceeded",
  "title": "Cannot generate the report.",
  "quota": { "Limit": 100, "Remaining": 0 }
}
```

## Remarks
The item has two members to write, [JsonTypeInfo](../IJsonErrorExtensionT/IJsonErrorExtensionT_JsonTypeInfo.md) and [MemberName](IPublicJsonErrorExtensionT_MemberName.md). The interface implements the rest with them:

| Member | Implementation |
| ------ | -------------- |
| [GetMembers()](../IPublicErrorExtension/IPublicErrorExtension_GetMembers.md) | Returns one member, named `MemberName`, whose value is the JSON of the item as a [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement). |
| [TryReadMembers(IReadOnlyDictionary&lt;String, Object&gt;, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryReadMembers.md) | Reads the item from the member named `MemberName` (in any case). It gives `false` if there is no such member, or its value is not a [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) with the JSON of the item. |
| [Write()](../IErrorExtension/IErrorExtension_Write.md), [TryRead(String, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryRead.md) | As in [IJsonErrorExtension&lt;TSelf&gt;](../IJsonErrorExtensionT/IJsonErrorExtensionT.md). |

* **The names inside the value are those of the type information of the item,** not of the options of the host: in the example, `Limit` and `Remaining`, unless the context sets a naming policy (e.g., `[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]`).
* **`TryReadMembers` reads a [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) only:** a reader of problem details that keeps the raw members in another form (e.g., `JsonNode`) has to convert them, or the item type writes the method itself.

## Properties
| Name | Description |
| ---- | ----------- |
| [JsonTypeInfo](../IJsonErrorExtensionT/IJsonErrorExtensionT_JsonTypeInfo.md) | Gets the JSON type information of the item. (Inherited from [IJsonErrorExtension&lt;TSelf&gt;](../IJsonErrorExtensionT/IJsonErrorExtensionT.md)) |
| [MemberName](IPublicJsonErrorExtensionT_MemberName.md) | Gets the name of the member that is written for the item. |

## Methods
| Name | Description |
| ---- | ----------- |
| [GetMembers()](../IPublicErrorExtension/IPublicErrorExtension_GetMembers.md) | Returns one member, whose value is the JSON of the item. (Implements [IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md)) |
| [TryRead(String, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryRead.md) | Creates an item from its JSON text. (Inherited from [IJsonErrorExtension&lt;TSelf&gt;](../IJsonErrorExtensionT/IJsonErrorExtensionT.md)) |
| [TryReadMembers(IReadOnlyDictionary&lt;String, Object&gt;, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryReadMembers.md) | Creates an item from the member named `MemberName`. (Implements [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md)) |
| [Write()](../IErrorExtension/IErrorExtension_Write.md) | Returns the JSON text of the item. (Inherited from [IJsonErrorExtension&lt;TSelf&gt;](../IJsonErrorExtensionT/IJsonErrorExtensionT.md)) |

## See Also
* [IJsonErrorExtension&lt;TSelf&gt;](../IJsonErrorExtensionT/IJsonErrorExtensionT.md)
* [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md)
* [Extension items of problem details](../../problem-details.md#extension-items-extension-members)
