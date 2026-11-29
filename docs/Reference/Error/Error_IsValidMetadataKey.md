# Error.IsValidMetadataKey(String) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.4/src/Maple.Result/Error.cs#L346" target="_blank">Error.cs</a>

Determines whether a [Metadata](Error_Metadata.md) entry can have the specified key, with the rules of [WithMetadata(String, Object)](Error_WithMetadata.md#withmetadatastring-object) and [ErrorBuilder.WithMetadata(String, Object)](../ErrorBuilder/ErrorBuilder_WithMetadata.md#withmetadatastring-object).

```csharp
public static bool IsValidMetadataKey(string? key);
```

### Parameters
#### `key` [String](https://learn.microsoft.com/dotnet/api/system.string)
The key to check, e.g., the name of an extension member of problem details received from another service.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the `key` is accepted as a metadata key; `false` if it is `null`, empty, whitespace-only, starts or ends with white space, or matches (case-insensitively) a standard problem details member: `type`, `title`, `status`, `detail`, `instance`, `errors` or `detailTemplated`.

## Remarks
The method never throws, and a rejected key is checked without throwing an exception internally, so it suits keys that are often invalid, such as the members of a body written by another service. It applies the same rules as the methods that add metadata, which throw an [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception) for a rejected key.

A key that differs only in case from the key of an existing entry (e.g., `retryAfter` next to `RetryAfter`) is valid: it replaces that entry. A key that only starts like a reserved name (e.g., `titles`) is valid, and so is white space inside a key (e.g., `retry after`).

## Examples
```csharp
foreach (var (name, value) in extensionMembers)
{
    if (Error.IsValidMetadataKey(name))
        builder.WithMetadata(name, value);
}
```

## See Also
* [Error.Metadata](Error_Metadata.md)
* [Error.WithMetadata](Error_WithMetadata.md)
* [ErrorBuilder.WithMetadata](../ErrorBuilder/ErrorBuilder_WithMetadata.md)
* [Problem details: Reading problem details](../../problem-details.md#reading-problem-details)
