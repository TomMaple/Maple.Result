# InternalMetadataExtensions.TryGetInternalMetadata&lt;T&gt;(Error, String, T) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L83" target="_blank">InternalMetadataExtensions.cs</a>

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
A value that is a `T` is returned as it is: an object of a type of the application as that type, and any value as an `Object` or as an interface that it implements.

A value of another type is converted, so the code that reads a value does not depend on where the error came from:

* a number as any numeric type that holds it without a loss, e.g., the `Int32` `100` as an `Int64` or a `Decimal`, but `2.5` not as an `Int32`;
* a text as the type whose invariant format it has: a `Char`, a `DateTimeOffset`, a `DateTime`, a `DateOnly`, a `TimeOnly`, a `TimeSpan` or a `Guid`; and a value of one of these types as its text (a `String`);
* a list as an `IReadOnlyList<Object>`, and a dictionary with text keys as an `IReadOnlyDictionary<String, Object>`, both with plain values (see [InternalMetadata.TryRead](../InternalMetadata/InternalMetadata_TryRead.md));
* a text and a number as an enum, by the name of a member in any case (or several names, for flags) or by its number; and an enum as its name (a `String`);
* an [UnresolvedMetadataValue](../UnresolvedMetadataValue/UnresolvedMetadataValue.md) as its text is;
* a value type also as its nullable form, e.g., an `Int32` as a `Nullable<Int32>`.

A number is not read as a text, nor a text of digits as a number. A `null` is not read.

## Examples
```csharp
var error = Error.LimitExceeded(
        ErrorUri.Tag("tag:example.com,2026:errors:quota-exceeded"),
        "Quota exceeded",
        "The monthly quota of reports is used up.")
    .WithInternalMetadata("limit", 100)
    .WithInternalMetadata("plan", new Plan("basic"));

if (error.TryGetInternalMetadata<int>("limit", out var number))
    Console.WriteLine(number); // 100

error.TryGetInternalMetadata<long>("limit", out var longNumber); // true
error.TryGetInternalMetadata<string>("limit", out var text);     // false: a number is not a text
error.TryGetInternalMetadata<Plan>("plan", out var plan);        // true: the object that was added

public sealed record Plan(string Name);
```

## See Also
* [InternalMetadataExtensions](InternalMetadataExtensions.md)
* [InternalMetadata](../InternalMetadata/InternalMetadata.md)
