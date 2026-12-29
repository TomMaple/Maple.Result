# ErrorDetails.Write() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/ErrorDetails.cs#L192" target="_blank">ErrorDetails.cs</a>

Writes the item as a text: a JSON array of the error details, in their order.

```csharp
[EditorBrowsable(EditorBrowsableState.Never)]
public string Write();
```

### Returns
[String](https://learn.microsoft.com/dotnet/api/system.string)

The text, which [TryRead(String, ErrorDetails)](ErrorDetails_TryRead.md) reads back.

## Remarks
It is the method of [IErrorExtension](../IErrorExtension/IErrorExtension.md) that a serializer calls to write the item for another .NET process, and that the equality of an [Error](../Error/Error.md) compares.

The text is the JSON of the list that [GetValue()](ErrorDetails_GetValue.md) returns. An error detail is written with the names of the format (`detail`, `pointer`, and `detailTemplated` with `templateId` and `params`). A parameter of a template is written as JSON holds it: a number, a boolean, a text. A value of another type (e.g., an enum) is written as its invariant text, and is a text when it is read back; one whose `ToString()` throws is written as `null`. A [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) with a text that is not valid Unicode (e.g., the escape of a lone surrogate, `\ud800`) is written as a text that holds its JSON.

## Examples
```csharp
var details = ErrorDetails.Empty.With(new ErrorDetail("#/email", "The email is required."));

Console.WriteLine(details.Write()); // [{"detail":"The email is required.","pointer":"#/email"}]
```

## See Also
* [ErrorDetails](ErrorDetails.md)
* [ErrorDetailsExtensions](../ErrorDetailsExtensions/ErrorDetailsExtensions.md)
