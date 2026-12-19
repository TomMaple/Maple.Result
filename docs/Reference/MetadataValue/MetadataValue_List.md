# MetadataValue.List Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Creates a [MetadataValue](MetadataValue.md) that holds a list of values.

## Overloads
| Name | Description |
| ---- | ----------- |
| [List(IEnumerable&lt;MetadataValue&gt;)](#listienumerablemetadatavalue) | Creates a list of the values of a sequence. |
| [List(ReadOnlySpan&lt;MetadataValue&gt;)](#listreadonlyspanmetadatavalue) | Creates a list of values. |


## List(IEnumerable&lt;MetadataValue&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.cs#L218" target="_blank">MetadataValue.cs</a>

Creates a list of the values of a sequence.

```csharp
public static MetadataValue List(IEnumerable<MetadataValue> items);
```

### Parameters
#### `items` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)&lt;[MetadataValue](../MetadataValue/MetadataValue.md)&gt;
The values, in the order of the list. They are copied.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.List](../MetadataValueKind.md).

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)

The `items` is `null`.

### Examples
```csharp
string[] currencies = ["EUR", "USD", "PLN"];
var supported = MetadataValue.List(currencies.Select(currency => (MetadataValue)currency));
```


## List(ReadOnlySpan&lt;MetadataValue&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.cs#L205" target="_blank">MetadataValue.cs</a>

Creates a list of values.

```csharp
public static MetadataValue List(params ReadOnlySpan<MetadataValue> items);
```

### Parameters
#### `items` [ReadOnlySpan](https://learn.microsoft.com/dotnet/api/system.readonlyspan-1)&lt;[MetadataValue](../MetadataValue/MetadataValue.md)&gt;
The values, in the order of the list.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.List](../MetadataValueKind.md).

### Examples
```csharp
var error = Error.Validation(
        ErrorUri.Tag("tag:example.com,2026:errors:unsupported-currency"),
        "Unsupported currency",
        "The currency of the order is not supported.")
    .WithMetadata("supported", MetadataValue.List("EUR", "USD", "PLN"));
```

## Remarks
An item is any value: a text, a number, another list or an object. The items of one list may be of different kinds.

[TryGet&lt;T&gt;(T)](MetadataValue_TryGet.md) reads the list as an `IReadOnlyList<MetadataValue>`.

## See Also
* [MetadataValue](MetadataValue.md)
* [Object](MetadataValue_Object.md)
* [MetadataValueKind.List](../MetadataValueKind.md)
