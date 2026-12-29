# Metadata.MemberName Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/Metadata.cs#L227" target="_blank">Metadata.cs</a>

Gets the name that the item suggests for its value: `metadata`.

```csharp
public static string MemberName { get; }
```

### Property Value
[String](https://learn.microsoft.com/dotnet/api/system.string)

`metadata`.

## Remarks
It is the property of [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md). **A package that writes problem details does not use the name:** it writes each value as a member of the response, under its key. A library that does not know the type of the item writes the values as one dictionary under this name. See [GetValue()](Metadata_GetValue.md#getvalue).

## See Also
* [Metadata](Metadata.md)
* [GetValue()](Metadata_GetValue.md#getvalue)
