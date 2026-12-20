# IPublicErrorExtension.GetValue() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/IPublicErrorExtension.cs#L52" target="_blank">IPublicErrorExtension.cs</a>

Returns the value of the item.

```csharp
public object? GetValue();
```

### Returns
[Object](https://learn.microsoft.com/dotnet/api/system.object)

A plain value.

## Remarks
The value is one of these, so that every library that builds an output can convert it for its host:

* `null`, a `bool`, a `string` or a number;
* a read-only list of such values (e.g., `IReadOnlyList<object?>`);
* a read-only dictionary with string keys of such values (e.g., `IReadOnlyDictionary<string, object?>`);
* a [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement).

An item that is written as JSON gets this method from [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md): the value is the JSON of the item.

An item type may also return its value with its type, for the code that knows the type: [ErrorDetails.GetValue()](../ErrorDetails/ErrorDetails_GetValue.md) returns a list, and [Metadata.GetValue()](../Metadata/Metadata_GetValue.md) a dictionary.

## Examples
```csharp
public sealed record RetryHint(int Seconds) : IPublicErrorExtension<RetryHint>
{
    public static string MemberName => "retryAfterSeconds";

    public object? GetValue()
    {
        return Seconds;
    }

    public static bool TryReadValue(object? value, [NotNullWhen(true)] out RetryHint? item)
    {
        // The value is as the reader of the response read it.
        int? seconds = value switch
        {
            int number => number,
            JsonElement { ValueKind: JsonValueKind.Number } element when element.TryGetInt32(out var number) => number,
            _ => null
        };

        item = seconds is null
            ? null
            : new RetryHint(seconds.Value);

        return item is not null;
    }

    public string Write()
    {
        return Seconds.ToString(CultureInfo.InvariantCulture);
    }

    public static bool TryRead(string? value, [NotNullWhen(true)] out RetryHint? item)
    {
        var isRead = int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seconds);
        item = isRead
            ? new RetryHint(seconds)
            : null;

        return isRead;
    }
}
```

## See Also
* [IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md)
* [MemberName](IPublicErrorExtension_MemberName.md)
* [IPublicErrorExtension&lt;TSelf&gt;.TryReadValue(Object, TSelf)](../IPublicErrorExtensionT/IPublicErrorExtensionT_TryReadValue.md)
* [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md)
