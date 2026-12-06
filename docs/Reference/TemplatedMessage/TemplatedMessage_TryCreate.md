# TemplatedMessage.TryCreate(String, IEnumerable&lt;KeyValuePair&lt;String, Object&gt;&gt;, TemplatedMessage) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.5/src/Maple.Result/TemplatedMessage.cs#L136" target="_blank">TemplatedMessage.cs</a>

Tries to create a new instance of the [TemplatedMessage](TemplatedMessage.md) record with the rules of the constructor [TemplatedMessage(String, IEnumerable&lt;KeyValuePair&lt;String, Object&gt;&gt;)](TemplatedMessage_constructors.md#templatedmessagestring-ienumerablekeyvaluepairstring-object).

```csharp
public static bool TryCreate(string? templateId, IEnumerable<KeyValuePair<string, object?>>? parameters, out TemplatedMessage? message);
```

### Parameters
#### `templateId` [String](https://learn.microsoft.com/dotnet/api/system.string)
The identifier of the message template, e.g., the `templateId` of problem details received from another service.

#### `parameters` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)&lt;[KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;&gt;
The optional parameters (names and values); values can be `null`. When `null` or empty, [Parameters](TemplatedMessage_Parameters.md) is `null`.

#### `message` [TemplatedMessage](TemplatedMessage.md)
The created message, if the arguments are valid; otherwise, `null`.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the message was created; `false` if the `templateId` is `null`, empty, whitespace-only or starts or ends with white space, or a parameter name is `null`, empty, starts or ends with white space, is repeated, or differs only in case from another parameter name.

## Remarks
The method never throws, and rejected arguments are checked without throwing an exception internally, so it suits values that are often invalid, such as the `detailTemplated` of a body written by another service. It applies the same rules as the constructors, which throw an [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception) for rejected arguments. An exception thrown by the enumeration of `parameters` itself is not caught.

The identifier and the parameter names are checked together, as creating the message does, so the method creates the message instead of only checking the arguments. The created message is equal to the one that the constructor creates from the same arguments: the parameters are copied (or shared, if they are the [Parameters](TemplatedMessage_Parameters.md) of another message).

## Examples
```csharp
// A templated message that the core rejects is dropped as a whole.
TemplatedMessage.TryCreate(templateId, parameters, out var detailTemplated);

var errorDetail = new ErrorDetail(pointer, detail, detailTemplated);
```

## See Also
* [TemplatedMessage](TemplatedMessage.md)
* [TemplatedMessage constructors](TemplatedMessage_constructors.md)
* [Problem details: Reading problem details](../../problem-details.md#reading-problem-details)
