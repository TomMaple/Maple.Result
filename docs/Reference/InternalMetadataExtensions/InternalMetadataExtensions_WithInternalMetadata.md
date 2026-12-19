# InternalMetadataExtensions.WithInternalMetadata Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Adds values to the internal metadata of an [Error](../Error/Error.md), or of the error that an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) builds.

## Overloads
| Name | Description |
| ---- | ----------- |
| [WithInternalMetadata(Error, IEnumerable&lt;KeyValuePair&lt;String, MetadataValue&gt;&gt;)](#withinternalmetadataerror-ienumerablekeyvaluepairstring-metadatavalue) | Returns a copy of the error with the values of a sequence in its internal metadata. |
| [WithInternalMetadata(Error, ReadOnlySpan&lt;(String, MetadataValue)&gt;)](#withinternalmetadataerror-readonlyspanstring-metadatavalue) | Returns a copy of the error with several values in its internal metadata. |
| [WithInternalMetadata(Error, String, MetadataValue)](#withinternalmetadataerror-string-metadatavalue) | Returns a copy of the error with a value in its internal metadata. |
| [WithInternalMetadata(ErrorBuilder, IEnumerable&lt;KeyValuePair&lt;String, MetadataValue&gt;&gt;)](#withinternalmetadataerrorbuilder-ienumerablekeyvaluepairstring-metadatavalue) | Sets the values of a sequence in the internal metadata. |
| [WithInternalMetadata(ErrorBuilder, ReadOnlySpan&lt;(String, MetadataValue)&gt;)](#withinternalmetadataerrorbuilder-readonlyspanstring-metadatavalue) | Sets several values in the internal metadata. |
| [WithInternalMetadata(ErrorBuilder, String, MetadataValue)](#withinternalmetadataerrorbuilder-string-metadatavalue) | Sets a value in the internal metadata. |


## WithInternalMetadata(Error, IEnumerable&lt;KeyValuePair&lt;String, MetadataValue&gt;&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L111" target="_blank">InternalMetadataExtensions.cs</a>

Returns a copy of the error with the values of a sequence under their keys of its internal metadata.

```csharp
[OverloadResolutionPriority(1)]
public static Error WithInternalMetadata(this Error error, IEnumerable<KeyValuePair<string, MetadataValue>> metadata);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

#### `metadata` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)&lt;[KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [MetadataValue](../MetadataValue/MetadataValue.md)&gt;&gt;
The keys and their values. A key that differs only in case from a stored or an earlier one replaces it, with its spelling.

### Returns
[Error](../Error/Error.md)

A new error with the values.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `error`, the `metadata` or one of the keys is `null`.

### Examples
```csharp
var values = new Dictionary<string, MetadataValue> { ["upstreamStatus"] = 502 };

error = error.WithInternalMetadata(values);
```


## WithInternalMetadata(Error, ReadOnlySpan&lt;(String, MetadataValue)&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L131" target="_blank">InternalMetadataExtensions.cs</a>

Returns a copy of the error with the values under their keys of its internal metadata.

```csharp
public static Error WithInternalMetadata(
        this Error error,
        params ReadOnlySpan<(string Key, MetadataValue Value)> metadata);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

#### `metadata` [ReadOnlySpan](https://learn.microsoft.com/dotnet/api/system.readonlyspan-1)&lt;([String](https://learn.microsoft.com/dotnet/api/system.string), [MetadataValue](../MetadataValue/MetadataValue.md))&gt;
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


## WithInternalMetadata(Error, String, MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L91" target="_blank">InternalMetadataExtensions.cs</a>

Returns a copy of the error with a value under a key of its internal metadata.

```csharp
public static Error WithInternalMetadata(this Error error, string key, MetadataValue value);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

#### `key` [String](https://learn.microsoft.com/dotnet/api/system.string)
The key. A key that differs only in case from a stored one replaces it, with its spelling.

#### `value` [MetadataValue](../MetadataValue/MetadataValue.md)
The value.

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


## WithInternalMetadata(ErrorBuilder, IEnumerable&lt;KeyValuePair&lt;String, MetadataValue&gt;&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L210" target="_blank">InternalMetadataExtensions.cs</a>

Sets the values of a sequence under their keys of the internal metadata.

```csharp
[OverloadResolutionPriority(1)]
public static ErrorBuilder WithInternalMetadata(
        this ErrorBuilder builder,
        IEnumerable<KeyValuePair<string, MetadataValue>> metadata);
```

### Parameters
#### `builder` [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)
The builder.

#### `metadata` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)&lt;[KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [MetadataValue](../MetadataValue/MetadataValue.md)&gt;&gt;
The keys and their values. A key that differs only in case from a stored or an earlier one replaces it, with its spelling.

### Returns
[ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)

The current instance of the [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) class.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `builder`, the `metadata` or one of the keys is `null`; no value is set then.


## WithInternalMetadata(ErrorBuilder, ReadOnlySpan&lt;(String, MetadataValue)&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L230" target="_blank">InternalMetadataExtensions.cs</a>

Sets the values under their keys of the internal metadata.

```csharp
public static ErrorBuilder WithInternalMetadata(
        this ErrorBuilder builder,
        params ReadOnlySpan<(string Key, MetadataValue Value)> metadata);
```

### Parameters
#### `builder` [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)
The builder.

#### `metadata` [ReadOnlySpan](https://learn.microsoft.com/dotnet/api/system.readonlyspan-1)&lt;([String](https://learn.microsoft.com/dotnet/api/system.string), [MetadataValue](../MetadataValue/MetadataValue.md))&gt;
The keys and their values. A key that differs only in case from a stored or an earlier one replaces it, with its spelling.

### Returns
[ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)

The current instance of the [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) class.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `builder` or one of the keys is `null`; no value is set then.


## WithInternalMetadata(ErrorBuilder, String, MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L188" target="_blank">InternalMetadataExtensions.cs</a>

Sets a value under a key of the internal metadata.

```csharp
public static ErrorBuilder WithInternalMetadata(this ErrorBuilder builder, string key, MetadataValue value);
```

### Parameters
#### `builder` [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)
The builder.

#### `key` [String](https://learn.microsoft.com/dotnet/api/system.string)
The key. A key that differs only in case from a stored one replaces it, with its spelling.

#### `value` [MetadataValue](../MetadataValue/MetadataValue.md)
The value.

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
A value is a [MetadataValue](../MetadataValue/MetadataValue.md). It converts implicitly from a `String`, a `Boolean`, a `Char`, a number, a `DateTimeOffset`, a `DateTime`, a `DateOnly`, a `TimeOnly`, a `TimeSpan` and a `Guid`, so these are passed as they are; [MetadataValue.List](../MetadataValue/MetadataValue_List.md) and [MetadataValue.Object](../MetadataValue/MetadataValue_Object.md) create a list and an object. A value of another type (e.g., an enum) does not compile: pass its name or its number.

### Error or builder
The overloads of an [Error](../Error/Error.md) **do not modify** it; they return a new error, so each call copies the error. To set values in several steps, use an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) ([Error.ToBuilder()](../Error/Error_ToBuilder.md)), which changes the values in place and builds the error once.

## See Also
* [InternalMetadataExtensions](InternalMetadataExtensions.md)
* [InternalMetadata](../InternalMetadata/InternalMetadata.md)
* [MetadataValue](../MetadataValue/MetadataValue.md)
* [The conversions to a MetadataValue](../MetadataValue/MetadataValue_Implicit.md)
