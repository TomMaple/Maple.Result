# MetadataValue.ToString() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.cs#L283" target="_blank">MetadataValue.cs</a>

Returns the value as a text.

```csharp
public override string ToString();
```

### Returns
[String](https://learn.microsoft.com/dotnet/api/system.string)

The text itself for a text, the digits of a number, `true` or `false` for a boolean, the JSON of a list or an object, and an empty text for a value that holds nothing.

## Remarks
The text is for a log or a message. It is not the form in which the value is stored or sent: a text is returned without quotes, so the text `100` and the number `100` return the same. Use [TryGet&lt;T&gt;(T)](MetadataValue_TryGet.md) to read a value as a type.

## Examples
```csharp
MetadataValue limit = 100;
MetadataValue currencies = MetadataValue.List("EUR", "USD");

Console.WriteLine(limit);      // 100
Console.WriteLine(currencies); // ["EUR","USD"]
```

## See Also
* [MetadataValue](MetadataValue.md)
* [TryGet&lt;T&gt;(T)](MetadataValue_TryGet.md)
