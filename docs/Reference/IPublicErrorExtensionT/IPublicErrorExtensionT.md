# IPublicErrorExtension&lt;TSelf&gt; Interface
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/IPublicErrorExtension.cs" target="_blank">IPublicErrorExtension.cs</a>

An extension item of an [Error](../Error/Error.md) of the type `TSelf` that the output of a service may carry, which can be read back from its value.

```csharp
public interface IPublicErrorExtension<TSelf> : IPublicErrorExtension, IErrorExtension<TSelf>
```

### Type Parameters
#### `TSelf`
The type that implements the interface: a class that implements `IPublicErrorExtension<TSelf>` (`where TSelf : class, IPublicErrorExtension<TSelf>`).

Implements [IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md), [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md), [IErrorExtension](../IErrorExtension/IErrorExtension.md)

## Examples
An item whose text and value are its JSON. The type information comes from a source-generated context, so the item works in a trimmed and in a Native AOT application:

```csharp
public sealed record QuotaDetails(int Limit, int Remaining) : IPublicErrorExtension<QuotaDetails>
{
    public static string MemberName => "quota";

    public object? GetValue()
    {
        return JsonSerializer.SerializeToElement(this, AppJsonContext.Default.QuotaDetails);
    }

    public static bool TryRead(string? value, [NotNullWhen(true)] out QuotaDetails? item)
    {
        item = null;
        if (string.IsNullOrWhiteSpace(value))
            return false;

        try
        {
            item = JsonSerializer.Deserialize(value, AppJsonContext.Default.QuotaDetails);
        }
        catch (JsonException)
        {
            // Not the JSON of the item: reading does not throw.
        }

        return item is not null;
    }

    public static bool TryReadValue(object? value, [NotNullWhen(true)] out QuotaDetails? item)
    {
        item = null;
        if (value is not JsonElement element)
            return false;

        try
        {
            item = element.Deserialize(AppJsonContext.Default.QuotaDetails);
        }
        catch (JsonException)
        {
            // Not the JSON of the item: reading does not throw.
        }

        return item is not null;
    }

    public string Write()
    {
        return JsonSerializer.Serialize(this, AppJsonContext.Default.QuotaDetails);
    }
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

The names inside the value are those of the type information of the item, not of the options of the host: `Limit` and `Remaining`, unless the context sets a naming policy (e.g., `[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]`).

An item whose value is a number, with a text of its own, is shown in [IPublicErrorExtension.GetValue()](../IPublicErrorExtension/IPublicErrorExtension_GetValue.md#examples).

## Remarks
The item has two representations, each with its way back:

| For | Written by | Read by |
| --- | ---------- | ------- |
| an output (e.g., problem details) | [MemberName](IPublicErrorExtensionT_MemberName.md) and [GetValue()](../IPublicErrorExtension/IPublicErrorExtension_GetValue.md) | [TryReadValue(Object, TSelf)](IPublicErrorExtensionT_TryReadValue.md) |
| another .NET process | [Write()](../IErrorExtension/IErrorExtension_Write.md) | [TryRead(String, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryRead.md) |

**The name is declared once, as a static property.** A library that builds an output reads it from the item ([IPublicErrorExtension.MemberName](../IPublicErrorExtension/IPublicErrorExtension_MemberName.md), which this interface implements). The code that reads a response uses it before an item exists: [Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md) hands the item the value of the raw member that has its name.

## Properties
| Name | Description |
| ---- | ----------- |
| [MemberName](IPublicErrorExtensionT_MemberName.md) | Gets the name that the items of the type suggest for their value. |

## Methods
| Name | Description |
| ---- | ----------- |
| [GetValue()](../IPublicErrorExtension/IPublicErrorExtension_GetValue.md) | Returns the value of the item. (Inherited from [IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md)) |
| [TryRead(String, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryRead.md) | Creates an item from the text that [Write()](../IErrorExtension/IErrorExtension_Write.md) returned. (Inherited from [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md)) |
| [TryReadValue(Object, TSelf)](IPublicErrorExtensionT_TryReadValue.md) | Creates an item from the value that [GetValue()](../IPublicErrorExtension/IPublicErrorExtension_GetValue.md) returned. |
| [Write()](../IErrorExtension/IErrorExtension_Write.md) | Returns the value of the item as a text, in a format that the item chooses. (Inherited from [IErrorExtension](../IErrorExtension/IErrorExtension.md)) |

## See Also
* [IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md)
* [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md)
