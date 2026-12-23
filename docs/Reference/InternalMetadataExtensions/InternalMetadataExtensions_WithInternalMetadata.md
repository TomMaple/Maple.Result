# InternalMetadataExtensions.WithInternalMetadata Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Adds values to the internal metadata of an [Error](../Error/Error.md), or of the error that an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) builds.

## Overloads
| Name | Description |
| ---- | ----------- |
| [WithInternalMetadata(Error, IEnumerable&lt;KeyValuePair&lt;String, Object&gt;&gt;)](#withinternalmetadataerror-ienumerablekeyvaluepairstring-object) | Returns a copy of the error with the values of a sequence in its internal metadata. |
| [WithInternalMetadata(Error, ReadOnlySpan&lt;(String, Object)&gt;)](#withinternalmetadataerror-readonlyspanstring-object) | Returns a copy of the error with several values in its internal metadata. |
| [WithInternalMetadata(Error, String, Object)](#withinternalmetadataerror-string-object) | Returns a copy of the error with a value in its internal metadata. |
| [WithInternalMetadata(ErrorBuilder, IEnumerable&lt;KeyValuePair&lt;String, Object&gt;&gt;)](#withinternalmetadataerrorbuilder-ienumerablekeyvaluepairstring-object) | Sets the values of a sequence in the internal metadata. |
| [WithInternalMetadata(ErrorBuilder, ReadOnlySpan&lt;(String, Object)&gt;)](#withinternalmetadataerrorbuilder-readonlyspanstring-object) | Sets several values in the internal metadata. |
| [WithInternalMetadata(ErrorBuilder, String, Object)](#withinternalmetadataerrorbuilder-string-object) | Sets a value in the internal metadata. |


## WithInternalMetadata(Error, IEnumerable&lt;KeyValuePair&lt;String, Object&gt;&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L135" target="_blank">InternalMetadataExtensions.cs</a>

Returns a copy of the error with the values of a sequence under their keys of its internal metadata.

```csharp
[OverloadResolutionPriority(1)]
public static Error WithInternalMetadata(this Error error, IEnumerable<KeyValuePair<string, object?>> metadata);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

#### `metadata` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)&lt;[KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;&gt;
The keys and their values. A key that differs only in case from a stored or an earlier one replaces it, with its spelling.

### Returns
[Error](../Error/Error.md)

A new error with the values.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `error`, the `metadata` or one of the keys is `null`.

### Examples
```csharp
var values = new Dictionary<string, object?> { ["upstreamStatus"] = 502 };

error = error.WithInternalMetadata(values);
```


## WithInternalMetadata(Error, ReadOnlySpan&lt;(String, Object)&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L156" target="_blank">InternalMetadataExtensions.cs</a>

Returns a copy of the error with the values under their keys of its internal metadata.

```csharp
public static Error WithInternalMetadata(
        this Error error,
        params ReadOnlySpan<(string Key, object? Value)> metadata);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

#### `metadata` [ReadOnlySpan](https://learn.microsoft.com/dotnet/api/system.readonlyspan-1)&lt;([String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object))&gt;
The keys and their values. A key that differs only in case from a stored or an earlier one replaces it, with its spelling.

### Returns
[Error](../Error/Error.md)

A new error with the values.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `error` or one of the keys is `null`.

### Examples
```csharp
error = error.WithInternalMetadata(("upstreamStatus", 502), ("upstreamHost", "payments.internal"));
```


## WithInternalMetadata(Error, String, Object)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L114" target="_blank">InternalMetadataExtensions.cs</a>

Returns a copy of the error with a value under a key of its internal metadata.

```csharp
public static Error WithInternalMetadata(this Error error, string key, object? value);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

#### `key` [String](https://learn.microsoft.com/dotnet/api/system.string)
The key. A key that differs only in case from a stored one replaces it, with its spelling.

#### `value` [Object](https://learn.microsoft.com/dotnet/api/system.object)
The value, of any type.

### Returns
[Error](../Error/Error.md)

A new error with the value.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `error` or the `key` is `null`.

### Examples
```csharp
var error = Error.Unavailable(
        ErrorUri.Tag("tag:example.com,2026:errors:payments-unavailable"),
        "Payments unavailable",
        "The payment could not be processed. Try again later.")
    .WithInternalMetadata("upstreamStatus", 502);
```


## WithInternalMetadata(ErrorBuilder, IEnumerable&lt;KeyValuePair&lt;String, Object&gt;&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L239" target="_blank">InternalMetadataExtensions.cs</a>

Sets the values of a sequence under their keys of the internal metadata.

```csharp
[OverloadResolutionPriority(1)]
public static ErrorBuilder WithInternalMetadata(
        this ErrorBuilder builder,
        IEnumerable<KeyValuePair<string, object?>> metadata);
```

### Parameters
#### `builder` [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)
The builder.

#### `metadata` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)&lt;[KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;&gt;
The keys and their values. A key that differs only in case from a stored or an earlier one replaces it, with its spelling.

### Returns
[ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)

The current instance of the [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) class.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `builder`, the `metadata` or one of the keys is `null`; no value is set then.


## WithInternalMetadata(ErrorBuilder, ReadOnlySpan&lt;(String, Object)&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L259" target="_blank">InternalMetadataExtensions.cs</a>

Sets the values under their keys of the internal metadata.

```csharp
public static ErrorBuilder WithInternalMetadata(
        this ErrorBuilder builder,
        params ReadOnlySpan<(string Key, object? Value)> metadata);
```

### Parameters
#### `builder` [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)
The builder.

#### `metadata` [ReadOnlySpan](https://learn.microsoft.com/dotnet/api/system.readonlyspan-1)&lt;([String](https://learn.microsoft.com/dotnet/api/system.string), [Object](https://learn.microsoft.com/dotnet/api/system.object))&gt;
The keys and their values. A key that differs only in case from a stored or an earlier one replaces it, with its spelling.

### Returns
[ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)

The current instance of the [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) class.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `builder` or one of the keys is `null`; no value is set then.


## WithInternalMetadata(ErrorBuilder, String, Object)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L217" target="_blank">InternalMetadataExtensions.cs</a>

Sets a value under a key of the internal metadata.

```csharp
public static ErrorBuilder WithInternalMetadata(this ErrorBuilder builder, string key, object? value);
```

### Parameters
#### `builder` [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)
The builder.

#### `key` [String](https://learn.microsoft.com/dotnet/api/system.string)
The key. A key that differs only in case from a stored one replaces it, with its spelling.

#### `value` [Object](https://learn.microsoft.com/dotnet/api/system.object)
The value, of any type.

### Returns
[ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)

The current instance of the [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) class.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `builder` or the `key` is `null`.

### Examples
```csharp
var error = new ErrorBuilder(ErrorCategory.Unavailable, typeUri, title)
    .WithInternalMetadata("upstreamStatus", 502)
    .Build();
```

## Remarks
### Keys
Any key is stored, so that adding a value never throws while a failure is handled.

A key is found whatever its case: a key that differs only in case from a stored one replaces it, and the last spelling is kept. Only a `null` key throws; the overloads that take several values check all the keys first, so either every value is set or none.

### Values
A value of any type is stored, as it is: it is not copied, so it is the caller who keeps it unchanged. [TryGetInternalMetadata](InternalMetadataExtensions_TryGetInternalMetadata.md) returns it as its own type.

Not every value is written to the text of the item, for another .NET process: a text, a boolean, a number, a date, a time, a `TimeSpan`, a `Guid`, an enum, and a list or a dictionary with text keys of such values are. A value of another type (e.g., an object of a type of the application) is written when its type is in the [MetadataTypeRegistry](../MetadataTypeRegistry/MetadataTypeRegistry.md) of the writer; otherwise it stays in the process and is left out. See [InternalMetadata](../InternalMetadata/InternalMetadata.md#values).

### Error or builder
The overloads of an [Error](../Error/Error.md) **do not modify** it; they return a new error.

**Each call copies the error and the values that its internal metadata has so far.** That is fine for a value or two. To set several values, pass them in one call (the overloads that take several values copy the error once), or use an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) ([Error.ToBuilder()](../Error/Error_ToBuilder.md)), which changes the values in place and builds the error once. A call for each value, e.g., in a loop, copies everything that the calls before it added.

## See Also
* [InternalMetadataExtensions](InternalMetadataExtensions.md)
* [InternalMetadata](../InternalMetadata/InternalMetadata.md)
