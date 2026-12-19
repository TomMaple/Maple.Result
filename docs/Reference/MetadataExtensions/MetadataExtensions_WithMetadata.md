# MetadataExtensions.WithMetadata Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Adds values to the metadata of an [Error](../Error/Error.md), or of the error that an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) builds.

## Overloads
| Name | Description |
| ---- | ----------- |
| [WithMetadata(Error, IEnumerable&lt;KeyValuePair&lt;String, MetadataValue&gt;&gt;)](#withmetadataerror-ienumerablekeyvaluepairstring-metadatavalue) | Returns a copy of the error with the values of a sequence in its metadata. |
| [WithMetadata(Error, ReadOnlySpan&lt;(String, MetadataValue)&gt;)](#withmetadataerror-readonlyspanstring-metadatavalue) | Returns a copy of the error with several values in its metadata. |
| [WithMetadata(Error, String, MetadataValue)](#withmetadataerror-string-metadatavalue) | Returns a copy of the error with a value in its metadata. |
| [WithMetadata(ErrorBuilder, IEnumerable&lt;KeyValuePair&lt;String, MetadataValue&gt;&gt;)](#withmetadataerrorbuilder-ienumerablekeyvaluepairstring-metadatavalue) | Sets the values of a sequence in the metadata. |
| [WithMetadata(ErrorBuilder, ReadOnlySpan&lt;(String, MetadataValue)&gt;)](#withmetadataerrorbuilder-readonlyspanstring-metadatavalue) | Sets several values in the metadata. |
| [WithMetadata(ErrorBuilder, String, MetadataValue)](#withmetadataerrorbuilder-string-metadatavalue) | Sets a value in the metadata. |


## WithMetadata(Error, IEnumerable&lt;KeyValuePair&lt;String, MetadataValue&gt;&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L114" target="_blank">MetadataExtensions.cs</a>

Returns a copy of the error with the values of a sequence under their keys of its metadata.

```csharp
[OverloadResolutionPriority(1)]
public static Error WithMetadata(this Error error, IEnumerable<KeyValuePair<string, MetadataValue>> metadata);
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
var values = new Dictionary<string, MetadataValue> { ["limit"] = 100 };

error = error.WithMetadata(values);
```


## WithMetadata(Error, ReadOnlySpan&lt;(String, MetadataValue)&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L134" target="_blank">MetadataExtensions.cs</a>

Returns a copy of the error with the values under their keys of its metadata.

```csharp
public static Error WithMetadata(this Error error, params ReadOnlySpan<(string Key, MetadataValue Value)> metadata);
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
error = error.WithMetadata(("limit", 100), ("unit", "reports"));
```


## WithMetadata(Error, String, MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L94" target="_blank">MetadataExtensions.cs</a>

Returns a copy of the error with a value under a key of its metadata.

```csharp
public static Error WithMetadata(this Error error, string key, MetadataValue value);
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
var error = Error.LimitExceeded(
        ErrorUri.Tag("tag:example.com,2026:errors:quota-exceeded"),
        "Quota exceeded",
        "The monthly quota of reports is used up.")
    .WithMetadata("limit", 100);
```


## WithMetadata(ErrorBuilder, IEnumerable&lt;KeyValuePair&lt;String, MetadataValue&gt;&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L215" target="_blank">MetadataExtensions.cs</a>

Sets the values of a sequence under their keys of the metadata.

```csharp
[OverloadResolutionPriority(1)]
public static ErrorBuilder WithMetadata(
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


## WithMetadata(ErrorBuilder, ReadOnlySpan&lt;(String, MetadataValue)&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L235" target="_blank">MetadataExtensions.cs</a>

Sets the values under their keys of the metadata.

```csharp
public static ErrorBuilder WithMetadata(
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


## WithMetadata(ErrorBuilder, String, MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L193" target="_blank">MetadataExtensions.cs</a>

Sets a value under a key of the metadata.

```csharp
public static ErrorBuilder WithMetadata(this ErrorBuilder builder, string key, MetadataValue value);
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
var error = new ErrorBuilder(ErrorCategory.LimitExceeded, typeUri, title)
    .WithMetadata("limit", 100)
    .Build();
```

## Remarks
### Keys
Any key is stored, so that adding a value never throws while a failure is handled; a package that writes a response leaves out a member that the response cannot have (e.g., a blank key, or the name of a standard member such as `type`). See [Problem Details Format](../../problem-details.md).

A key is found whatever its case: a key that differs only in case from a stored one replaces it, and the last spelling is kept. Only a `null` key throws; the overloads that take several values check all the keys first, so either every value is set or none.

### Values
A value is a [MetadataValue](../MetadataValue/MetadataValue.md). It converts implicitly from a `String`, a `Boolean`, a `Char`, a number, a `DateTimeOffset`, a `DateTime`, a `DateOnly`, a `TimeOnly`, a `TimeSpan` and a `Guid`, so these are passed as they are; [MetadataValue.List](../MetadataValue/MetadataValue_List.md) and [MetadataValue.Object](../MetadataValue/MetadataValue_Object.md) create a list and an object. A value of another type (e.g., an enum) does not compile: pass its name or its number.

### Error or builder
The overloads of an [Error](../Error/Error.md) **do not modify** it; they return a new error, so each call copies the error. To set values in several steps, use an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) ([Error.ToBuilder()](../Error/Error_ToBuilder.md)), which changes the values in place and builds the error once.

## See Also
* [MetadataExtensions](MetadataExtensions.md)
* [Metadata](../Metadata/Metadata.md)
* [MetadataValue](../MetadataValue/MetadataValue.md)
* [The conversions to a MetadataValue](../MetadataValue/MetadataValue_Implicit.md)
