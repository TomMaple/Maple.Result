# ErrorDetails.MemberName Property
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/ErrorDetails.cs#L134" target="_blank">ErrorDetails.cs</a>

Gets the name that the item suggests for its value: `errors` ([ProblemDetailsMembers.Errors](../Http/ProblemDetailsMembers.md)).

```csharp
public static string MemberName { get; }
```

### Property Value
[String](https://learn.microsoft.com/dotnet/api/system.string)

`errors`.

## Remarks
It is the property of [IPublicErrorExtension&lt;TSelf&gt;](../IPublicErrorExtensionT/IPublicErrorExtensionT.md). A library that builds an output decides under which name, and in which shape, the error details are written; see [GetValue()](ErrorDetails_GetValue.md).

## See Also
* [ErrorDetails](ErrorDetails.md)
* [GetValue()](ErrorDetails_GetValue.md)
