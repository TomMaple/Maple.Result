# Error.Extensions Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/Error.cs#L189" target="_blank">Error.cs</a>

Gets the extension items of the error: the data of types of their own that it carries besides its category and the members of RFC 9457.

```csharp
public ErrorExtensionCollection Extensions { get; }
```

### Property Value
[ErrorExtensionCollection](../ErrorExtensionCollection/ErrorExtensionCollection.md)

The extension items of the error. Never `null`; [Empty](../ErrorExtensionCollection/ErrorExtensionCollection_Empty.md) by default.

## Remarks
An extension item is an object of a type that implements [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md), e.g., the details of a quota that was exceeded. An error holds **at most one item of a type**; a type that needs several values holds them itself.

What an item is used for follows from its type:
* an item that implements [IPublicErrorExtension](../IPublicErrorExtension/IPublicErrorExtension.md) may be written to a response, by a package that does not know its type;
* a package that knows the type of an item, or an interface that the item implements, acts on it (e.g., writes a header);
* any other item stays in the error for the code of the service, and no response carries it.

### Reading
* [TryGet&lt;T&gt;(T)](Error_TryGet.md) gets the item of a type, and [Has&lt;T&gt;()](Error_Has.md) tells whether there is one.
* Enumerating the collection gives every item, in the order in which they were added.
* [Entries](../ErrorExtensionCollection/ErrorExtensionCollection_Entries.md) and [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md) have what was read from another process or from a response and has no item yet.

### Changing
The collection is immutable. To change it:
* use [With&lt;T&gt;(T)](Error_With.md) or [Without&lt;T&gt;()](Error_Without.md), which return a copy of the error, or
* use an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) to change several items at once.

> [!NOTE]
> The collection participates in the value-based equality of [Error](Error.md): two items of one type are equal when their written values are equal. See [ErrorExtensionCollection.Equals](../ErrorExtensionCollection/ErrorExtensionCollection_Equals.md).

## Examples
```csharp
var error = Error.LimitExceeded(
        ErrorUri.Tag("tag:example.com,2026:errors:api/reports/limit-exceeded"),
        "Cannot generate the report.")
    .With(new QuotaDetails(Limit: 100, Remaining: 0));

foreach (var item in error.Extensions)
{
    if (item is IPublicErrorExtension publicItem)
    {
        foreach (var (name, value) in publicItem.GetMembers())
            Console.WriteLine($"{name}: {value}");
    }
}
```

`QuotaDetails` is declared in the example of [IPublicJsonErrorExtension&lt;TSelf&gt;](../IPublicJsonErrorExtensionT/IPublicJsonErrorExtensionT.md#examples).

## See Also
* [ErrorExtensionCollection](../ErrorExtensionCollection/ErrorExtensionCollection.md)
* [TryGet&lt;T&gt;(T)](Error_TryGet.md)
* [With&lt;T&gt;(T)](Error_With.md)
* [Without&lt;T&gt;()](Error_Without.md)
* [IErrorExtension&lt;TSelf&gt;](../IErrorExtensionT/IErrorExtensionT.md)
