# IErrorExtension.Write() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/IErrorExtension.cs#L43" target="_blank">IErrorExtension.cs</a>

Returns the value of the item as a text, in a format that the item chooses.

```csharp
public string? Write();
```

### Returns
[String](https://learn.microsoft.com/dotnet/api/system.string)

The text from which [TryRead(String, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryRead.md) creates an equal item. It can be `null`.

## Remarks
The text is used for two things:

* **Sending:** it is what a converter writes for the item, next to the name of its type, when an error is sent to another .NET process.
* **Equality:** two items of one type are equal when their texts are equal, character by character; see [ErrorExtensionCollection.Equals](../ErrorExtensionCollection/ErrorExtensionCollection_Equals.md).

The same item therefore always returns the same text: write the members in a fixed order and in a format that does not depend on the culture or on the options of the host. The method is called at most once for an item of an error, when the value is first needed, and it should not throw.

The format is the choice of the item. An item that writes its JSON takes the type information from a source-generated [JsonSerializerContext](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonserializercontext) of its own, so that it works in a trimmed and in a Native AOT application and its text does not depend on the options of the host; see the example of [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md#examples).

## Examples
```csharp
public sealed record RateLimit(int Limit, int Remaining) : IErrorExtension<RateLimit>
{
    public string Write()
    {
        return string.Create(CultureInfo.InvariantCulture, $"{Limit};{Remaining}");
    }

    public static bool TryRead(string? value, [NotNullWhen(true)] out RateLimit? item)
    {
        item = null;

        var parts = value?.Split(';');
        if (parts is not { Length: 2 })
            return false;

        if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var limit))
            return false;

        if (!int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var remaining))
            return false;

        item = new RateLimit(limit, remaining);

        return true;
    }
}
```

## See Also
* [IErrorExtension](../IErrorExtension/IErrorExtension.md)
* [IErrorExtension&lt;TSelf&gt;.TryRead(String, TSelf)](../IErrorExtensionT/IErrorExtensionT_TryRead.md)
* [ErrorExtensionEntry.Value](../ErrorExtensionEntry/ErrorExtensionEntry_Value.md)
