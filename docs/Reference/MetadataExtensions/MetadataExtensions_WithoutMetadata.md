# MetadataExtensions.WithoutMetadata Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Removes the metadata, or one of its values, from an [Error](../Error/Error.md) or from the error that an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) builds.

## Overloads
| Name | Description |
| ---- | ----------- |
| [WithoutMetadata(Error)](#withoutmetadataerror) | Returns a copy of the error without metadata. |
| [WithoutMetadata(Error, String)](#withoutmetadataerror-string) | Returns a copy of the error without the value of a key. |
| [WithoutMetadata(ErrorBuilder)](#withoutmetadataerrorbuilder) | Removes the metadata. |
| [WithoutMetadata(ErrorBuilder, String)](#withoutmetadataerrorbuilder-string) | Removes the value of a key. |


## WithoutMetadata(Error)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L173" target="_blank">MetadataExtensions.cs</a>

Returns a copy of the error without metadata: without its [Metadata](../Metadata/Metadata.md) item.

```csharp
public static Error WithoutMetadata(this Error error);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

### Returns
[Error](../Error/Error.md)

A new error without metadata.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `error` is `null`.


## WithoutMetadata(Error, String)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L192" target="_blank">MetadataExtensions.cs</a>

Returns a copy of the error without the value of a key of its metadata.

```csharp
public static Error WithoutMetadata(this Error error, string key);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

#### `key` [String](https://learn.microsoft.com/dotnet/api/system.string)
The key, which is found whatever its case.

### Returns
[Error](../Error/Error.md)

A new error without the value; an equal error if the metadata has no value under the `key`.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `error` or the `key` is `null`.


## WithoutMetadata(ErrorBuilder)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L278" target="_blank">MetadataExtensions.cs</a>

Removes the metadata: the [Metadata](../Metadata/Metadata.md) item.

```csharp
public static ErrorBuilder WithoutMetadata(this ErrorBuilder builder);
```

### Parameters
#### `builder` [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)
The builder.

### Returns
[ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)

The current instance of the [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) class.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `builder` is `null`.


## WithoutMetadata(ErrorBuilder, String)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/MetadataExtensions.cs#L293" target="_blank">MetadataExtensions.cs</a>

Removes the value of a key of the metadata.

```csharp
public static ErrorBuilder WithoutMetadata(this ErrorBuilder builder, string key);
```

### Parameters
#### `builder` [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)
The builder.

#### `key` [String](https://learn.microsoft.com/dotnet/api/system.string)
The key, which is found whatever its case.

### Returns
[ErrorBuilder](../ErrorBuilder/ErrorBuilder.md)

The current instance of the [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) class.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `builder` or the `key` is `null`.

## Remarks
The overloads of an [Error](../Error/Error.md) **do not modify** it; they return a new error. When the last value is removed, the error has no [Metadata](../Metadata/Metadata.md) item any more, so it is equal to an error that never had metadata.

Each call of an overload of an [Error](../Error/Error.md) copies the error and its metadata. To change several values, use an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) ([Error.ToBuilder()](../Error/Error_ToBuilder.md)), which changes them in place and builds the error once.

## See Also
* [MetadataExtensions](MetadataExtensions.md)
* [Metadata](../Metadata/Metadata.md)
