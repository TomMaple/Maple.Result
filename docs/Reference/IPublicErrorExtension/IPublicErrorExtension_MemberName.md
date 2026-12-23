# IPublicErrorExtension.MemberName Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/IPublicErrorExtension.cs#L42" target="_blank">IPublicErrorExtension.cs</a>

Gets the name that the item suggests for its value, e.g., `errors`.

```csharp
public string MemberName { get; }
```

### Property Value
[String](https://learn.microsoft.com/dotnet/api/system.string)

The suggested name.

## Remarks
An item type declares the name once, as the static property [IPublicErrorExtension&lt;TSelf&gt;.MemberName](../IPublicErrorExtensionT/IPublicErrorExtensionT_MemberName.md); this property returns it for an item whose type is not known.

The name is a suggestion, and it is **not checked** when the item is added to an error. The library that builds the output decides what is written when two items suggest the same name, or the name of a standard member of its format (e.g., `title`); see [Names](../../problem-details.md#names).

## See Also
* [IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md)
* [GetValue()](IPublicErrorExtension_GetValue.md)
