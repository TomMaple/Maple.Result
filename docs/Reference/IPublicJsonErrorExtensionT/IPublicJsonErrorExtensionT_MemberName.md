# IPublicJsonErrorExtension&lt;TSelf&gt;.MemberName Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/IPublicJsonErrorExtension.cs#L51" target="_blank">IPublicJsonErrorExtension.cs</a>

Gets the name of the member that is written for the item, e.g., `quota`.

```csharp
public static abstract string MemberName { get; }
```

### Property Value
[String](https://learn.microsoft.com/dotnet/api/system.string)

The name of the member of a response whose value is the JSON of the item.

## Remarks
The name is **part of the contract with the clients**, unlike the name of the type: the type can be renamed without changing the responses, and the member cannot.

It should start with a letter, consist of letters, digits and `_`, and be at least 3 characters long ([RFC 9457, section 4](https://datatracker.ietf.org/doc/html/rfc9457#section-4)). The name is not checked when the item is added to an error; the package that writes the response decides what is written for a name that another item uses too, or that a standard member has. See [Names](../../problem-details.md#names).

## Examples
See [IPublicJsonErrorExtension&lt;TSelf&gt;](IPublicJsonErrorExtensionT.md#examples).

## See Also
* [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md)
* [IPublicErrorExtension.GetMembers()](../IPublicErrorExtension/IPublicErrorExtension_GetMembers.md)
