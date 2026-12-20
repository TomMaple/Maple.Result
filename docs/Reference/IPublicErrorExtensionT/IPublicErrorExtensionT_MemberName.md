# IPublicErrorExtension&lt;TSelf&gt;.MemberName Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/IPublicErrorExtension.cs#L74" target="_blank">IPublicErrorExtension.cs</a>

Gets the name that the items of the type suggest for their value, e.g., `quota`.

```csharp
public static new abstract string MemberName { get; }
```

### Property Value
[String](https://learn.microsoft.com/dotnet/api/system.string)

The suggested name.

## Remarks
The name is **part of the contract with the clients**, unlike the name of the type: the type can be renamed without changing the outputs, and the name cannot.

It should start with a letter, consist of letters, digits and `_`, and be at least 3 characters long ([RFC 9457, section 4](https://datatracker.ietf.org/doc/html/rfc9457#section-4)). The name is not checked when the item is added to an error; the library that builds the output decides what is written for a name that another item suggests too, or that a standard member has. See [Names](../../problem-details.md#names).

An item is read from the member of a response that has this name, see [TryReadValue(Object, TSelf)](IPublicErrorExtensionT_TryReadValue.md).

## Examples
See [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md#examples).

## See Also
* [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md)
* [IPublicErrorExtension.MemberName](../IPublicErrorExtension/IPublicErrorExtension_MemberName.md)
* [IPublicErrorExtension.GetValue()](../IPublicErrorExtension/IPublicErrorExtension_GetValue.md)
