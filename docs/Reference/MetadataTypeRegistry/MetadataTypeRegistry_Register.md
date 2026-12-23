# MetadataTypeRegistry.Register Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Registers a type, so that its values are written and read back. A type that is registered already gets the new registration, so an application can replace that of a library.

## Overloads
| Name | Description |
| ---- | ----------- |
| [Register&lt;T&gt;()](#registert) | Registers a type that formats and parses itself. |
| [Register&lt;T&gt;(Func&lt;T, String&gt;, Func&lt;String, T&gt;)](#registertfunct-string-funcstring-t) | Registers a type with the functions that write and read a value. |
| [Register&lt;T&gt;(JsonTypeInfo&lt;T&gt;)](#registertjsontypeinfot) | Registers a type that is written as JSON. |


## Register&lt;T&gt;()
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/MetadataTypeRegistry.cs#L95" target="_blank">MetadataTypeRegistry.cs</a>

Registers a type that formats and parses itself. Its text, in the invariant culture, is what is written.

```csharp
public MetadataTypeRegistry Register<T>()
    where T : IParsable<T>, IFormattable;
```

### Type Parameters
#### `T`
The type.

### Returns
[MetadataTypeRegistry](MetadataTypeRegistry.md)

This registry.

### Exceptions
[ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception)

`T` is a built-in type, which is written without a registration.

[InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception)

The registry is read-only.


## Register&lt;T&gt;(Func&lt;T, String&gt;, Func&lt;String, T&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/MetadataTypeRegistry.cs#L145" target="_blank">MetadataTypeRegistry.cs</a>

Registers a type with the functions that write a value as a text and read it back.

```csharp
public MetadataTypeRegistry Register<T>(Func<T, string> format, Func<string, T> parse)
    where T : notnull;
```

### Type Parameters
#### `T`
The type.

### Parameters
#### `format` [Func](https://learn.microsoft.com/dotnet/api/system.func-2)&lt;T, [String](https://learn.microsoft.com/dotnet/api/system.string)&gt;
Writes a value as a text, which does not depend on the culture of the thread.

#### `parse` [Func](https://learn.microsoft.com/dotnet/api/system.func-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), T&gt;
Reads the text of a value. It may throw for a text that it cannot read.

### Returns
[MetadataTypeRegistry](MetadataTypeRegistry.md)

This registry.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `format` or the `parse` is `null`.

[ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception)

`T` is a built-in type, which is written without a registration.

[InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception)

The registry is read-only.

### Remarks
An exception of a function is not passed on, as an error is written while a failure is handled: a value that cannot be written is left out, and a text that cannot be read is an [UnresolvedMetadataValue](../UnresolvedMetadataValue/UnresolvedMetadataValue.md).


## Register&lt;T&gt;(JsonTypeInfo&lt;T&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/MetadataTypeRegistry.cs#L115" target="_blank">MetadataTypeRegistry.cs</a>

Registers a type that is written as JSON: its JSON is a part of a response, and the text of the value for another .NET process.

```csharp
public MetadataTypeRegistry Register<T>(JsonTypeInfo<T> jsonTypeInfo)
    where T : notnull;
```

### Type Parameters
#### `T`
The type.

### Parameters
#### `jsonTypeInfo` [JsonTypeInfo](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.metadata.jsontypeinfo-1)&lt;T&gt;
The type information, e.g., of a source-generated context, which also works under Native AOT.

### Returns
[MetadataTypeRegistry](MetadataTypeRegistry.md)

This registry.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `jsonTypeInfo` is `null`.

[ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception)

`T` is a built-in type, which is written without a registration.

[InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception)

The registry is read-only.

## Examples
See [MetadataTypeRegistry](MetadataTypeRegistry.md#examples).

## See Also
* [MetadataTypeRegistry](MetadataTypeRegistry.md)
