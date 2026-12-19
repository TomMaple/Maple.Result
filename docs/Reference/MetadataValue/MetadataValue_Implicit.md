# MetadataValue.Implicit Operator
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Defines the implicit conversions to a [MetadataValue](MetadataValue.md): from a text, a boolean, a character, a number, a date, a time, a duration and an identifier.

## Overloads
| Name | Description |
| ---- | ----------- |
| [Implicit(Boolean to MetadataValue)](#implicitboolean-to-metadatavalue) | Converts a `Boolean` to a value. |
| [Implicit(Byte to MetadataValue)](#implicitbyte-to-metadatavalue) | Converts a `Byte` to a value. |
| [Implicit(Char to MetadataValue)](#implicitchar-to-metadatavalue) | Converts a `Char` to a value: a text of one character. |
| [Implicit(DateOnly to MetadataValue)](#implicitdateonly-to-metadatavalue) | Converts a `DateOnly` to a value: a text in the ISO 8601 format, e.g., `2026-12-18`. |
| [Implicit(DateTime to MetadataValue)](#implicitdatetime-to-metadatavalue) | Converts a `DateTime` to a value: a text in the ISO 8601 format, e.g., `2026-12-18T09:30:15Z`. |
| [Implicit(DateTimeOffset to MetadataValue)](#implicitdatetimeoffset-to-metadatavalue) | Converts a `DateTimeOffset` to a value: a text in the ISO 8601 format, with its offset, e.g., `2026-12-18T09:30:15+01:00`. |
| [Implicit(Decimal to MetadataValue)](#implicitdecimal-to-metadatavalue) | Converts a `Decimal` to a value, with its trailing zeros (e.g., `12.50`). |
| [Implicit(Double to MetadataValue)](#implicitdouble-to-metadatavalue) | Converts a `Double` to a value: the shortest number that is read back as the same `Double`. |
| [Implicit(Guid to MetadataValue)](#implicitguid-to-metadatavalue) | Converts a `Guid` to a value: a text of 32 digits in five groups, e.g., `d2719b0e-4b1c-4f6e-9a57-0c7f3f1f2a10`. |
| [Implicit(Int16 to MetadataValue)](#implicitint16-to-metadatavalue) | Converts an `Int16` to a value. |
| [Implicit(Int32 to MetadataValue)](#implicitint32-to-metadatavalue) | Converts an `Int32` to a value. |
| [Implicit(Int64 to MetadataValue)](#implicitint64-to-metadatavalue) | Converts an `Int64` to a value. |
| [Implicit(SByte to MetadataValue)](#implicitsbyte-to-metadatavalue) | Converts an `SByte` to a value. |
| [Implicit(Single to MetadataValue)](#implicitsingle-to-metadatavalue) | Converts a `Single` to a value: the shortest number that is read back as the same `Single`. |
| [Implicit(String to MetadataValue)](#implicitstring-to-metadatavalue) | Converts a `String` to a value. |
| [Implicit(TimeOnly to MetadataValue)](#implicittimeonly-to-metadatavalue) | Converts a `TimeOnly` to a value: a text in the ISO 8601 format, e.g., `09:30:15`. |
| [Implicit(TimeSpan to MetadataValue)](#implicittimespan-to-metadatavalue) | Converts a `TimeSpan` to a value: a text in the constant format of .NET, e.g., `00:00:30` or `1.02:03:04.5000000`. |
| [Implicit(UInt16 to MetadataValue)](#implicituint16-to-metadatavalue) | Converts a `UInt16` to a value. |
| [Implicit(UInt32 to MetadataValue)](#implicituint32-to-metadatavalue) | Converts a `UInt32` to a value. |
| [Implicit(UInt64 to MetadataValue)](#implicituint64-to-metadatavalue) | Converts a `UInt64` to a value. |


## Implicit(Boolean to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L24" target="_blank">MetadataValue.Operators.cs</a>

Converts a `Boolean` to a value.

```csharp
public static implicit operator MetadataValue(bool value);
```

### Parameters
#### `value` [Boolean](https://learn.microsoft.com/dotnet/api/system.boolean)
The boolean.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.Boolean](../MetadataValueKind.md).


## Implicit(Byte to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L34" target="_blank">MetadataValue.Operators.cs</a>

Converts a `Byte` to a value.

```csharp
public static implicit operator MetadataValue(byte value);
```

### Parameters
#### `value` [Byte](https://learn.microsoft.com/dotnet/api/system.byte)
The number.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.Number](../MetadataValueKind.md).


## Implicit(Char to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L44" target="_blank">MetadataValue.Operators.cs</a>

Converts a `Char` to a value: a text of one character.

```csharp
public static implicit operator MetadataValue(char value);
```

### Parameters
#### `value` [Char](https://learn.microsoft.com/dotnet/api/system.char)
The character.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.String](../MetadataValueKind.md).


## Implicit(DateOnly to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L54" target="_blank">MetadataValue.Operators.cs</a>

Converts a `DateOnly` to a value: a text in the ISO 8601 format, e.g., `2026-12-18`.

```csharp
public static implicit operator MetadataValue(DateOnly value);
```

### Parameters
#### `value` [DateOnly](https://learn.microsoft.com/dotnet/api/system.dateonly)
The date.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.String](../MetadataValueKind.md).


## Implicit(DateTime to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L68" target="_blank">MetadataValue.Operators.cs</a>

Converts a `DateTime` to a value: a text in the ISO 8601 format, e.g., `2026-12-18T09:30:15Z`.

```csharp
public static implicit operator MetadataValue(DateTime value);
```

### Parameters
#### `value` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)
The date and time.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.String](../MetadataValueKind.md).

### Remarks
The text ends with `Z` for a UTC time and with the offset for a local time; an unspecified time has neither. The fraction of a second is written without its trailing zeros. [TryGet&lt;T&gt;(T)](MetadataValue_TryGet.md) reads the same date, time and [Kind](https://learn.microsoft.com/dotnet/api/system.datetime.kind).

Prefer a `DateTimeOffset`, which names its offset, for a value that another service reads.


## Implicit(DateTimeOffset to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L81" target="_blank">MetadataValue.Operators.cs</a>

Converts a `DateTimeOffset` to a value: a text in the ISO 8601 format, with its offset, e.g., `2026-12-18T09:30:15+01:00`.

```csharp
public static implicit operator MetadataValue(DateTimeOffset value);
```

### Parameters
#### `value` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)
The date and time.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.String](../MetadataValueKind.md).

### Remarks
The fraction of a second is written without its trailing zeros.


## Implicit(Decimal to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L91" target="_blank">MetadataValue.Operators.cs</a>

Converts a `Decimal` to a value, with its trailing zeros (e.g., `12.50`).

```csharp
public static implicit operator MetadataValue(decimal value);
```

### Parameters
#### `value` [Decimal](https://learn.microsoft.com/dotnet/api/system.decimal)
The number.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.Number](../MetadataValueKind.md).

### Remarks
The trailing zeros are part of the value: `1.0m` and `1.00m` are different values.


## Implicit(Double to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L107" target="_blank">MetadataValue.Operators.cs</a>

Converts a `Double` to a value: the shortest number that is read back as the same `Double`.

```csharp
public static implicit operator MetadataValue(double value);
```

### Parameters
#### `value` [Double](https://learn.microsoft.com/dotnet/api/system.double)
The number.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.Number](../MetadataValueKind.md), or of the kind [MetadataValueKind.String](../MetadataValueKind.md) for a number that is not finite.

### Remarks
A number that is not finite is held as the text `NaN`, `Infinity` or `-Infinity`, as JSON has no number for it. [TryGet&lt;T&gt;(T)](MetadataValue_TryGet.md) reads it back as a `Single` or a `Double`.


## Implicit(Guid to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L117" target="_blank">MetadataValue.Operators.cs</a>

Converts a `Guid` to a value: a text of 32 digits in five groups, e.g., `d2719b0e-4b1c-4f6e-9a57-0c7f3f1f2a10`.

```csharp
public static implicit operator MetadataValue(Guid value);
```

### Parameters
#### `value` [Guid](https://learn.microsoft.com/dotnet/api/system.guid)
The identifier.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.String](../MetadataValueKind.md).


## Implicit(Int16 to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L127" target="_blank">MetadataValue.Operators.cs</a>

Converts an `Int16` to a value.

```csharp
public static implicit operator MetadataValue(short value);
```

### Parameters
#### `value` [Int16](https://learn.microsoft.com/dotnet/api/system.int16)
The number.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.Number](../MetadataValueKind.md).


## Implicit(Int32 to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L137" target="_blank">MetadataValue.Operators.cs</a>

Converts an `Int32` to a value.

```csharp
public static implicit operator MetadataValue(int value);
```

### Parameters
#### `value` [Int32](https://learn.microsoft.com/dotnet/api/system.int32)
The number.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.Number](../MetadataValueKind.md).


## Implicit(Int64 to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L147" target="_blank">MetadataValue.Operators.cs</a>

Converts an `Int64` to a value.

```csharp
public static implicit operator MetadataValue(long value);
```

### Parameters
#### `value` [Int64](https://learn.microsoft.com/dotnet/api/system.int64)
The number.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.Number](../MetadataValueKind.md).

### Remarks
A number above 2<sup>53</sup> is written with all its digits. A client that reads JSON numbers as a `Double` (e.g., JavaScript) rounds it: send such a number as a text.


## Implicit(SByte to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L157" target="_blank">MetadataValue.Operators.cs</a>

Converts an `SByte` to a value.

```csharp
public static implicit operator MetadataValue(sbyte value);
```

### Parameters
#### `value` [SByte](https://learn.microsoft.com/dotnet/api/system.sbyte)
The number.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.Number](../MetadataValueKind.md).


## Implicit(Single to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L173" target="_blank">MetadataValue.Operators.cs</a>

Converts a `Single` to a value: the shortest number that is read back as the same `Single`.

```csharp
public static implicit operator MetadataValue(float value);
```

### Parameters
#### `value` [Single](https://learn.microsoft.com/dotnet/api/system.single)
The number.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.Number](../MetadataValueKind.md), or of the kind [MetadataValueKind.String](../MetadataValueKind.md) for a number that is not finite.

### Remarks
A number that is not finite is held as the text `NaN`, `Infinity` or `-Infinity`, as JSON has no number for it. [TryGet&lt;T&gt;(T)](MetadataValue_TryGet.md) reads it back as a `Single` or a `Double`.


## Implicit(String to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L183" target="_blank">MetadataValue.Operators.cs</a>

Converts a `String` to a value.

```csharp
public static implicit operator MetadataValue(string? value);
```

### Parameters
#### `value` [String](https://learn.microsoft.com/dotnet/api/system.string)
The text, or `null` for no value.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.String](../MetadataValueKind.md), or [Null](MetadataValue_Null.md) for a `null` text.


## Implicit(TimeOnly to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L196" target="_blank">MetadataValue.Operators.cs</a>

Converts a `TimeOnly` to a value: a text in the ISO 8601 format, e.g., `09:30:15`.

```csharp
public static implicit operator MetadataValue(TimeOnly value);
```

### Parameters
#### `value` [TimeOnly](https://learn.microsoft.com/dotnet/api/system.timeonly)
The time of day.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.String](../MetadataValueKind.md).

### Remarks
The fraction of a second is written without its trailing zeros.


## Implicit(TimeSpan to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L206" target="_blank">MetadataValue.Operators.cs</a>

Converts a `TimeSpan` to a value: a text in the constant format of .NET, e.g., `00:00:30` or `1.02:03:04.5000000`.

```csharp
public static implicit operator MetadataValue(TimeSpan value);
```

### Parameters
#### `value` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)
The duration.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.String](../MetadataValueKind.md).


## Implicit(UInt16 to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L216" target="_blank">MetadataValue.Operators.cs</a>

Converts a `UInt16` to a value.

```csharp
public static implicit operator MetadataValue(ushort value);
```

### Parameters
#### `value` [UInt16](https://learn.microsoft.com/dotnet/api/system.uint16)
The number.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.Number](../MetadataValueKind.md).


## Implicit(UInt32 to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L226" target="_blank">MetadataValue.Operators.cs</a>

Converts a `UInt32` to a value.

```csharp
public static implicit operator MetadataValue(uint value);
```

### Parameters
#### `value` [UInt32](https://learn.microsoft.com/dotnet/api/system.uint32)
The number.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.Number](../MetadataValueKind.md).


## Implicit(UInt64 to MetadataValue)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs#L236" target="_blank">MetadataValue.Operators.cs</a>

Converts a `UInt64` to a value.

```csharp
public static implicit operator MetadataValue(ulong value);
```

### Parameters
#### `value` [UInt64](https://learn.microsoft.com/dotnet/api/system.uint64)
The number.

### Returns
[MetadataValue](../MetadataValue/MetadataValue.md)

A value of the kind [MetadataValueKind.Number](../MetadataValueKind.md).

### Remarks
A number above 2<sup>53</sup> is written with all its digits. A client that reads JSON numbers as a `Double` (e.g., JavaScript) rounds it: send such a number as a text.

## Remarks
The conversions let a value be passed as it is, e.g., `error.WithMetadata("limit", 100)`.

* **No other type converts**, so a value that the metadata cannot hold does not compile instead of failing while an error is built. Convert it to one of the types above first, e.g., an enum to its name (`status.ToString()`) or a [Uri](https://learn.microsoft.com/dotnet/api/system.uri) to its text (`uri.AbsoluteUri`).
* **A nullable value type does not convert.** Name the value for its `null`: `limit ?? MetadataValue.Null`.
* **A character, a date, a time, a duration and an identifier become a text** in one invariant format, whatever the current culture. [TryGet&lt;T&gt;(T)](MetadataValue_TryGet.md) reads the text as its type again.

## Examples
```csharp
var error = Error.LimitExceeded(
        ErrorUri.Tag("tag:example.com,2026:errors:quota-exceeded"),
        "Quota exceeded",
        "The monthly quota of reports is used up.")
    .WithMetadata(
        ("limit", 100),
        ("unit", "reports"),
        ("resetsAt", new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero)),
        ("accountId", accountId)); // a Guid
```

## See Also
* [MetadataValue](MetadataValue.md)
* [List](MetadataValue_List.md)
* [Object](MetadataValue_Object.md)
* [TryGet&lt;T&gt;(T)](MetadataValue_TryGet.md)
