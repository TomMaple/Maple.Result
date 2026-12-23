# ErrorExtensionEntry.Value Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/ErrorExtensionEntry.cs#L92" target="_blank">ErrorExtensionEntry.cs</a>

Gets the written value of the item.

```csharp
public string? Value { get; }
```

### Property Value
[String](https://learn.microsoft.com/dotnet/api/system.string)

The text that [IErrorExtension.Write()](../IErrorExtension/IErrorExtension_Write.md) returned for the item, or the text that was read for an unresolved entry. It can be `null`.

## Remarks
An item is written when this property is first read, and the text is kept: the value of an item that is neither sent nor compared is never written.

## See Also
* [ErrorExtensionEntry](ErrorExtensionEntry.md)
* [IErrorExtension.Write()](../IErrorExtension/IErrorExtension_Write.md)
