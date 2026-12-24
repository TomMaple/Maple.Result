# ErrorBuilder.SetRawMember(String, Object) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorBuilder.cs#L400" target="_blank">ErrorBuilder.cs</a>

Adds a member of a problem details object that no extension item has claimed to the [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md) of the error to build, or replaces its value if the name already exists.

```csharp
public ErrorBuilder SetRawMember(string name, object? value);
```

### Parameters
#### `name` [String](https://learn.microsoft.com/dotnet/api/system.string)
The name of the member.

#### `value` [Object](https://learn.microsoft.com/dotnet/api/system.object)
The value of the member, as it was read. It can be `null`.

### Returns
[ErrorBuilder](ErrorBuilder.md)

The current instance of the [ErrorBuilder](ErrorBuilder.md) class.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `name` is `null`.

## Remarks
This method is meant for the code that **reads** problem details (e.g., the body of a response of another service): it keeps the members that are not standard members, and a public item reads itself from them when the code asks for it with [Error.TryGet&lt;T&gt;(T)](../Error/Error_TryGet.md). To add data to an error of your own, use an extension item and [Set&lt;T&gt;(T)](ErrorBuilder_Set.md).

* **Names are compared ignoring case:** a name that differs only in case from an existing one replaces the member, and the spelling of the call is stored.
* **Any name is accepted,** also an empty one or that of a standard member: the method does not throw for what was read from another service.
* **The value is stored as it is:** a [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) can have a text that is not valid Unicode (e.g., the escape of a lone surrogate, `\ud800`), which the items of this library do not read. The code that reads the response repairs such a text, if the value is to be kept.

## Examples
```csharp
var builder = ErrorBuilder.Failure(ErrorUri.None, problem.Title);

foreach (var member in problem.ExtensionMembers)
    builder.SetRawMember(member.Name, member.Value);

var error = builder.Build();

// A public item is read from the member that has its name.
if (error.TryGet<QuotaDetails>(out var quota))
    Console.WriteLine(quota.Remaining);
```

## See Also
* [ErrorBuilder](ErrorBuilder.md)
* [SetUnresolved(String, String)](ErrorBuilder_SetUnresolved.md)
* [ErrorExtensionCollection.RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md)
* [IPublicErrorExtension&lt;TSelf&gt;.TryReadValue(Object, TSelf)](../IPublicErrorExtensionT/IPublicErrorExtensionT_TryReadValue.md)
