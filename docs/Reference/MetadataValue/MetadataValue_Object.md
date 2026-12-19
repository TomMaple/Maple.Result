# MetadataValue.Object Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Creates a [MetadataValue](MetadataValue.md) that holds an object: values by the names of its members.

## Overloads
| Name | Description |
| ---- | ----------- |
| [Object(IEnumerable&lt;KeyValuePair&lt;String, MetadataValue&gt;&gt;)](#objectienumerablekeyvaluepairstring-metadatavalue) | Creates an object of the named values of a sequence. |
| [Object(ReadOnlySpan&lt;(String, MetadataValue)&gt;)](#objectreadonlyspanstring-metadatavalue) | Creates an object of named values. |


## Object(IEnumerable&lt;KeyValuePair&lt;String, MetadataValue&gt;&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.cs#L261" target="_blank">MetadataValue.cs</a>

Creates an object of the named values of a sequence.

```csharp
public static MetadataValue Object(IEnumerable<KeyValuePair<string, MetadataValue>> members);
```

### Parameters
#### `members` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)&lt;[KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2)&lt;[String](https://learn.microsoft.com/dotnet/api/system.string), [MetadataValue](../MetadataValue/MetadataValue.md)&gt;&gt;
The members of the object: their names and values, which are copied. A name is compared with its case, and a name that is repeated keeps its last value.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.Object](../MetadataValueKind.md).

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `members` is `null`.

[ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception)

The name of a member is `null`.


## Object(ReadOnlySpan&lt;(String, MetadataValue)&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.cs#L236" target="_blank">MetadataValue.cs</a>

Creates an object of named values.

```csharp
public static MetadataValue Object(params ReadOnlySpan<(string Name, MetadataValue Value)> members);
```

### Parameters
#### `members` [ReadOnlySpan](https://learn.microsoft.com/dotnet/api/system.readonlyspan-1)&lt;([String](https://learn.microsoft.com/dotnet/api/system.string), [MetadataValue](../MetadataValue/MetadataValue.md))&gt;
The members of the object: their names and values. A name is compared with its case, and a name that is repeated keeps its last value.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.Object](../MetadataValueKind.md).

### Exceptions
[ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception)

The name of a member is `null`.

### Examples
```csharp
var error = Error.LimitExceeded(
        ErrorUri.Tag("tag:example.com,2026:errors:quota-exceeded"),
        "Quota exceeded",
        "The monthly quota of reports is used up.")
    .WithMetadata("quota", MetadataValue.Object(("limit", 100), ("used", 100), ("unit", "reports")));
```

## Remarks
A member is any value: a text, a number, a list or another object. Unlike the keys of the metadata, the names of the members are compared with their case, as the names of a JSON object are.

[TryGet&lt;T&gt;(T)](MetadataValue_TryGet.md) reads the object as an `IReadOnlyDictionary<String, MetadataValue>`.

## See Also
* [MetadataValue](MetadataValue.md)
* [List](MetadataValue_List.md)
* [MetadataValueKind.Object](../MetadataValueKind.md)
