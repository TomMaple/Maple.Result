# MetadataExtensions.WithMetadata Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Adds values to the metadata of an [Error](../Error/Error.md), or of the error that an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) builds.

## Overloads
| Name | Description |
| ---- | ----------- |
| [WithMetadata(Error, IEnumerable&lt;KeyValuePair&lt;String, Object&gt;&gt;)](#withmetadataerror-ienumerablekeyvaluepairstring-object) | Returns a copy of the error with the values of a sequence in its metadata. |
| [WithMetadata(Error, ReadOnlySpan&lt;(String, Object)&gt;)](#withmetadataerror-readonlyspanstring-object) | Returns a copy of the error with several values in its metadata. |
| [WithMetadata(Error, String, Object)](#withmetadataerror-string-object) | Returns a copy of the error with a value in its metadata. |
| [WithMetadata(ErrorBuilder, IEnumerable&lt;KeyValuePair&lt;String, Object&gt;&gt;)](#withmetadataerrorbuilder-ienumerablekeyvaluepairstring-object) | Sets the values of a sequence in the metadata. |
| [WithMetadata(ErrorBuilder, ReadOnlySpan&lt;(String, Object)&gt;)](#withmetadataerrorbuilder-readonlyspanstring-object) | Sets several values in the metadata. |
| [WithMetadata(ErrorBuilder, String, Object)](#withmetadataerrorbuilder-string-object) | Sets a value in the metadata. |


## WithMetadata(Error, IEnumerable&lt;KeyValuePair&lt;String, Object&gt;&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L150" target="_blank">MetadataExtensions.cs</a>

Returns a copy of the error with the values of a sequence under their keys of its metadata.

```csharp
[OverloadResolutionPriority(1)]
public static Error WithMetadata(this Error error, IEnumerable<KeyValuePair<string, object?>> metadata);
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
var values = new Dictionary<string, object?> { ["limit"] = 100 };

error = error.WithMetadata(values);
```


## WithMetadata(Error, ReadOnlySpan&lt;(String, Object)&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L178" target="_blank">MetadataExtensions.cs</a>

Returns a copy of the error with the values under their keys of its metadata.

```csharp
public static Error WithMetadata(this Error error, params ReadOnlySpan<(string Key, object? Value)> metadata);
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
error = error.WithMetadata(("limit", 100), ("unit", "reports"));
```


## WithMetadata(Error, String, Object)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L122" target="_blank">MetadataExtensions.cs</a>

Returns a copy of the error with a value under a key of its metadata.

```csharp
public static Error WithMetadata(this Error error, string key, object? value);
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
var error = Error.LimitExceeded(
        ErrorUri.Tag("tag:example.com,2026:errors:quota-exceeded"),
        "Quota exceeded",
        "The monthly quota of reports is used up.")
    .WithMetadata("limit", 100);
```


## WithMetadata(ErrorBuilder, IEnumerable&lt;KeyValuePair&lt;String, Object&gt;&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L315" target="_blank">MetadataExtensions.cs</a>

Sets the values of a sequence under their keys of the metadata.

```csharp
[OverloadResolutionPriority(1)]
public static ErrorBuilder WithMetadata(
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


## WithMetadata(ErrorBuilder, ReadOnlySpan&lt;(String, Object)&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L340" target="_blank">MetadataExtensions.cs</a>

Sets the values under their keys of the metadata.

```csharp
public static ErrorBuilder WithMetadata(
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


## WithMetadata(ErrorBuilder, String, Object)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.8/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L288" target="_blank">MetadataExtensions.cs</a>

Sets a value under a key of the metadata.

```csharp
public static ErrorBuilder WithMetadata(this ErrorBuilder builder, string key, object? value);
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
var error = new ErrorBuilder(ErrorCategory.LimitExceeded, typeUri, title)
    .WithMetadata("limit", 100)
    .Build();
```

## Remarks
### Keys
Any key is stored, so that adding a value never throws while a failure is handled; a package that writes a response leaves out a member that the response cannot have (e.g., a blank key, or the name of a standard member such as `type`). The analyzer reports such a key where it is a constant ([MR0008](../../Analyzers/MR0008.md)). See [Problem Details Format](../../problem-details.md).

A key is found whatever its case: a key that differs only in case from a stored one replaces it, and the last spelling is kept. Only a `null` key throws; the overloads that take several values check all the keys first, so either every value is set or none.

A value takes the place of the raw member that has the name of its key, which is removed from the [RawMembers](../ErrorExtensionCollection/ErrorExtensionCollection_RawMembers.md), so the original of a value that is replaced (e.g., to mask it) is not in the error any more. An item that is only read from that member is removed with it, e.g., the [ErrorDetails](../ErrorDetails/ErrorDetails.md) of a response for the key `errors`.

### Values
A value of any type is stored, as it is: it is not copied, so it is the caller who keeps it unchanged. [TryGetMetadata](MetadataExtensions_TryGetMetadata.md) returns it as its own type.

Not every value is written to a response and to the text of the item: a text, a boolean, a number, a date, a time, a `TimeSpan`, a `Guid`, an enum, and a list or a dictionary with text keys of such values are. A value of another type (e.g., an object of a type of the application) is written when its type is in the [MetadataTypeRegistry](../MetadataTypeRegistry/MetadataTypeRegistry.md) of the writer; otherwise it stays in the process and is left out. See [Metadata](../Metadata/Metadata.md#values).

### Error or builder
The overloads of an [Error](../Error/Error.md) **do not modify** it; they return a new error.

**Each call copies the error and the values that its metadata has so far.** That is fine for a value or two. To set several values, pass them in one call (the overloads that take several values copy the error once), or use an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) ([Error.ToBuilder()](../Error/Error_ToBuilder.md)), which changes the values in place and builds the error once. A call for each value, e.g., in a loop, copies everything that the calls before it added.

## See Also
* [MetadataExtensions](MetadataExtensions.md)
* [Metadata](../Metadata/Metadata.md)
