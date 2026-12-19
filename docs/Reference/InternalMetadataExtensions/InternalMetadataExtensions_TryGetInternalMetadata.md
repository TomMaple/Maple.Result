# InternalMetadataExtensions.TryGetInternalMetadata&lt;T&gt;(Error, String, T) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L64" target="_blank">InternalMetadataExtensions.cs</a>

Reads the value of a key of the internal metadata as the specified type.

```csharp
public static bool TryGetInternalMetadata<T>(this Error error, string key, out T value);
```

### Type Parameters
#### `T`
The type to read the value as.

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

#### `key` [String](https://learn.microsoft.com/dotnet/api/system.string)
The key, which is found whatever its case.

#### `value` T
When this method returns, the value; the default of `T` if the internal metadata has no value under the `key` or the value cannot be read as a `T`.

### Returns
[Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)

`true` if the value was read; otherwise, `false`.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `error` or the `key` is `null`.

## Remarks
The value is read as [MetadataValue.TryGet&lt;T&gt;(T)](../MetadataValue/MetadataValue_TryGet.md) reads it:

* a number as any numeric type that holds it without a loss, e.g., `100` as an `Int32`, an `Int64` or a `Decimal`;
* a text as a `String`, and as the type whose invariant format it has, e.g., a `DateTimeOffset`, a `TimeSpan` or a `Guid`;
* a list as an `IReadOnlyList<MetadataValue>`, and an object as an `IReadOnlyDictionary<String, MetadataValue>`;
* any value as a [MetadataValue](../MetadataValue/MetadataValue.md).

A number is not read as a text, nor a text of digits as a number. This is the same before and after the error was written and read by another process, so the code that reads a value does not depend on where the error came from.

## Examples
```csharp
var error = Error.Unavailable(
        ErrorUri.Tag("tag:example.com,2026:errors:payments-unavailable"),
        "Payments unavailable",
        "The payment could not be processed. Try again later.")
    .WithInternalMetadata("upstreamStatus", 502);

if (error.TryGetInternalMetadata<int>("upstreamStatus", out var number))
    Console.WriteLine(number); // 502

error.TryGetInternalMetadata<long>("upstreamStatus", out var longNumber); // true
error.TryGetInternalMetadata<string>("upstreamStatus", out var text);     // false: a number is not a text
```

## See Also
* [InternalMetadataExtensions](InternalMetadataExtensions.md)
* [InternalMetadata](../InternalMetadata/InternalMetadata.md)
* [MetadataValue](../MetadataValue/MetadataValue.md)
* [MetadataValue.TryGet&lt;T&gt;(T)](../MetadataValue/MetadataValue_TryGet.md)
