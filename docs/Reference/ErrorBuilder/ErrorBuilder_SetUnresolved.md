# ErrorBuilder.SetUnresolved(String, String) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorBuilder.cs#L428" target="_blank">ErrorBuilder.cs</a>

Adds an unresolved entry to the [Extensions](../Error/Error_Extensions.md) of the error to build: an extension item as it was read, with the name of its type and its written value.

```csharp
public ErrorBuilder SetUnresolved(string typeName, string? value);
```

### Parameters
#### `typeName` [String](https://learn.microsoft.com/dotnet/api/system.string)
The name of the type of the item, as [ErrorExtensionCollection.GetTypeName&lt;T&gt;()](../ErrorExtensionCollection/ErrorExtensionCollection_GetTypeName.md) returns it. It is compared character by character.

#### `value` [String](https://learn.microsoft.com/dotnet/api/system.string)
The written value of the item ([IErrorExtension.Write()](../IErrorExtension/IErrorExtension_Write.md)). It can be `null`.

### Returns
[ErrorBuilder](ErrorBuilder.md)

The current instance of the [ErrorBuilder](ErrorBuilder.md) class.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `typeName` is `null`.

[ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception)

The `typeName` is empty or consists only of white-space characters.

## Remarks
This method is meant for the code that **reads** an error which another .NET process wrote (e.g., a JSON converter). To add an item of your own, use [Set&lt;T&gt;(T)](ErrorBuilder_Set.md).

* The entry is kept as it is, also when no type of this process has the name, so it can be written back unchanged.
* The name is never turned into a type. [Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md) reads the entry when the code asks for an item whose type has that name.
* The entry replaces the entry of that type name if there is one, and becomes the last one.

## Examples
```csharp
// An entry as another process wrote it: the name of the type of the item, and its written value.
var error = ErrorBuilder.LimitExceeded(ErrorUri.None, "Cannot generate the report.")
    .SetUnresolved("MyApp.Reports.QuotaDetails", """{"Limit":100,"Remaining":0}""")
    .Build();

error.TryGet<QuotaDetails>(out var quota); // true, if the name of QuotaDetails with its namespace is MyApp.Reports.QuotaDetails
```

## See Also
* [ErrorBuilder](ErrorBuilder.md)
* [SetRawMember(String, Object)](ErrorBuilder_SetRawMember.md)
* [ErrorExtensionEntry](../ErrorExtensionEntry/ErrorExtensionEntry.md)
* [ErrorExtensionCollection.Entries](../ErrorExtensionCollection/ErrorExtensionCollection_Entries.md)
