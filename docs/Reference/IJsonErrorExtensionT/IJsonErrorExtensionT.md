# IJsonErrorExtension&lt;TSelf&gt; Interface
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/IJsonErrorExtension.cs" target="_blank">IJsonErrorExtension.cs</a>

An extension item of an [Error](../Error/Error.md) of the type `TSelf` whose written value is its JSON: the item names its type information, and the interface writes and reads it.

```csharp
public interface IJsonErrorExtension<TSelf> : IErrorExtension<TSelf>
```

### Type Parameters
#### `TSelf`
The type that implements the interface: a class that implements `IJsonErrorExtension<TSelf>` (`where TSelf : class, IJsonErrorExtension<TSelf>`).

Derived [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md)

Implements [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md), [IErrorExtension](../IErrorExtension/IErrorExtension.md)

## Examples
```csharp
public sealed record AuditNote(string Text) : IJsonErrorExtension<AuditNote>
{
    public static JsonTypeInfo<AuditNote> JsonTypeInfo => AppJsonContext.Default.AuditNote;
}

[JsonSerializable(typeof(AuditNote))]
internal sealed partial class AppJsonContext : JsonSerializerContext;
```

```csharp
var error = Error.Failure(ErrorUri.None, "The report was not generated.")
    .With(new AuditNote("The tenant was notified."));

if (error.TryGet<AuditNote>(out var note))
    logger.LogInformation("{Note}", note.Text);
```

## Remarks
The item has one member to write, [JsonTypeInfo](IJsonErrorExtensionT_JsonTypeInfo.md). The interface implements the rest with it:

| Member | Implementation |
| ------ | -------------- |
| [Write()](../IErrorExtension/IErrorExtension_Write.md) | Returns the JSON text of the item. |
| [TryRead(String, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryRead.md) | Reads the item from its JSON text. A value that is `null`, is not JSON, or is not the JSON of the item (also the JSON `null`) gives `false`. |

* **The type information comes from a source-generated [JsonSerializerContext](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonserializercontext),** so the item works in a trimmed and in a Native AOT application, and its JSON does not depend on the options of the host.
* **An item that implements only this interface is internal:** no response carries it. An item that a response may carry implements [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md).
* **The JSON is the written value of the item,** by which two items are compared: the type information has to write the same text for the same item (it does, unless a custom converter depends on something else).

An item type can still write `Write` or `TryRead` itself, e.g., to read the value of an earlier version; its method is used instead.

## Properties
| Name | Description |
| ---- | ----------- |
| [JsonTypeInfo](IJsonErrorExtensionT_JsonTypeInfo.md) | Gets the JSON type information of the item. |

## Methods
| Name | Description |
| ---- | ----------- |
| [TryRead(String, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryRead.md) | Creates an item from its JSON text. (Implements [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md)) |
| [TryReadMembers(IReadOnlyDictionary&lt;String, Object&gt;, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryReadMembers.md) | Creates an item from the members of a problem details object that no item has claimed. (Inherited from [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md)) |
| [Write()](../IErrorExtension/IErrorExtension_Write.md) | Returns the JSON text of the item. (Implements [IErrorExtension](../IErrorExtension/IErrorExtension.md)) |

## See Also
* [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md)
* [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md)
* [Source generation in System.Text.Json](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/source-generation)
