# ErrorExtensionCollection.GetEnumerator() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/ErrorExtensionCollection.cs#L161" target="_blank">ErrorExtensionCollection.cs</a>

Returns an enumerator of the items, in the order of addition.

```csharp
public IEnumerator<IErrorExtension> GetEnumerator();
```

### Returns
[IEnumerator](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerator-1)&lt;[IErrorExtension](../IErrorExtension/IErrorExtension.md)&gt;

An enumerator of the items.

## Remarks
An unresolved entry has no item, so it is not enumerated: after an error was read from another .NET process, the collection enumerates only the items that the reader created. [Entries](ErrorExtensionCollection_Entries.md) has every entry.

## Examples
```csharp
var publicItems = error.Extensions.OfType<IPublicErrorExtension>();
```

## See Also
* [ErrorExtensionCollection](ErrorExtensionCollection.md)
* [Entries](ErrorExtensionCollection_Entries.md)
* [IErrorExtension](../IErrorExtension/IErrorExtension.md)
