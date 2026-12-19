# IPublicErrorExtension.GetMembers() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/IPublicErrorExtension.cs#L38" target="_blank">IPublicErrorExtension.cs</a>

Returns the members that are written for the item, by their names.

```csharp
public IReadOnlyDictionary<string, object?> GetMembers();
```

### Returns
[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;

The members of the item, as plain values.

## Remarks
### Values
A value is one of these, so that every package that writes a response can convert it for its host:

* `null`, a `bool`, a `string` or a number;
* a read-only list of such values (e.g., `IReadOnlyList<object?>`);
* a read-only dictionary with string keys of such values (e.g., `IReadOnlyDictionary<string, object?>`);
* a [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement).

### Names
The names are **not checked** when the item is added to an error. The package that writes the response decides what is written when two items give a member of the same name, or when a member is named like a standard member of the format (e.g., `title`); see [Names](../../problem-details.md#names).

A name is part of the contract with the clients. It should start with a letter, consist of letters, digits and `_`, and be at least 3 characters long ([RFC 9457, section 4](https://datatracker.ietf.org/doc/html/rfc9457#section-4)).

An item that is written as JSON gets this method from [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md): one member, whose value is the JSON of the item.

## Examples
```csharp
public sealed record RetryHint(int Seconds) : IPublicErrorExtension<RetryHint>
{
    private const string MemberName = "retryAfterSeconds";

    public IReadOnlyDictionary<string, object?> GetMembers()
    {
        return new Dictionary<string, object?> { [MemberName] = Seconds };
    }

    public static bool TryReadMembers(IReadOnlyDictionary<string, object?> members, [NotNullWhen(true)] out RetryHint? item)
    {
        item = null;

        if (!members.TryGetValue(MemberName, out var value))
            return false;

        // The value is as the reader of the response read it.
        int? seconds = value switch
        {
            int number => number,
            JsonElement { ValueKind: JsonValueKind.Number } element when element.TryGetInt32(out var number) => number,
            _ => null
        };

        if (seconds is null)
            return false;

        item = new RetryHint(seconds.Value);

        return true;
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
* [IErrorExtension&lt;TSelf&gt;.TryReadMembers(IReadOnlyDictionary&lt;String, Object&gt;, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryReadMembers.md)
* [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md)
