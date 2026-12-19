# InternalMetadataExtensions.WithoutInternalMetadata Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Removes the internal metadata, or one of its values, from an [Error](../Error/Error.md) or from the error that an [ErrorBuilder](../ErrorBuilder/ErrorBuilder.md) builds.

## Overloads
| Name | Description |
| ---- | ----------- |
| [WithoutInternalMetadata(Error)](#withoutinternalmetadataerror) | Returns a copy of the error without internal metadata. |
| [WithoutInternalMetadata(Error, String)](#withoutinternalmetadataerror-string) | Returns a copy of the error without the value of a key. |
| [WithoutInternalMetadata(ErrorBuilder)](#withoutinternalmetadataerrorbuilder) | Removes the internal metadata. |
| [WithoutInternalMetadata(ErrorBuilder, String)](#withoutinternalmetadataerrorbuilder-string) | Removes the value of a key. |


## WithoutInternalMetadata(Error)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L145" target="_blank">InternalMetadataExtensions.cs</a>

Returns a copy of the error without internal metadata: without its [InternalMetadata](../InternalMetadata/InternalMetadata.md) item.

```csharp
public static Error WithoutInternalMetadata(this Error error);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

### Returns
[Error](../Error/Error.md)

A new error without internal metadata.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `error` is `null`.


## WithoutInternalMetadata(Error, String)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L160" target="_blank">InternalMetadataExtensions.cs</a>

Returns a copy of the error without the value of a key of its internal metadata.

```csharp
public static Error WithoutInternalMetadata(this Error error, string key);
```

### Parameters
#### `error` [Error](../Error/Error.md)
The error.

#### `key` [String](https://learn.microsoft.com/dotnet/api/system.string)
The key, which is found whatever its case.

### Returns
[Error](../Error/Error.md)

A new error without the value; an equal error if the internal metadata has no value under the `key`.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `error` or the `key` is `null`.


## WithoutInternalMetadata(ErrorBuilder)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L244" target="_blank">InternalMetadataExtensions.cs</a>

Removes the internal metadata: the [InternalMetadata](../InternalMetadata/InternalMetadata.md) item.

```csharp
public static ErrorBuilder WithoutInternalMetadata(this ErrorBuilder builder);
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


## WithoutInternalMetadata(ErrorBuilder, String)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/InternalMetadataExtensions.cs#L259" target="_blank">InternalMetadataExtensions.cs</a>

Removes the value of a key of the internal metadata.

```csharp
public static ErrorBuilder WithoutInternalMetadata(this ErrorBuilder builder, string key);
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
The overloads of an [Error](../Error/Error.md) **do not modify** it; they return a new error. When the last value is removed, the error has no [InternalMetadata](../InternalMetadata/InternalMetadata.md) item any more, so it is equal to an error that never had internal metadata.

## See Also
* [InternalMetadataExtensions](InternalMetadataExtensions.md)
* [InternalMetadata](../InternalMetadata/InternalMetadata.md)
* [MetadataValue](../MetadataValue/MetadataValue.md)
