# MetadataValue Struct
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.cs" target="_blank">MetadataValue.cs</a><br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Operators.cs" target="_blank">MetadataValue.Operators.cs</a><br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/main/src/Maple.Result/ErrorExtensions/Items/MetadataValue.Json.cs" target="_blank">MetadataValue.Json.cs</a>


A value of the [Metadata](../Metadata/Metadata.md) or the [InternalMetadata](../InternalMetadata/InternalMetadata.md) of an [Error](../Error/Error.md): nothing, a boolean, a number, a text, a list of values, or an object with named values.

```csharp
public readonly struct MetadataValue : IEquatable<MetadataValue>
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → MetadataValue

Implements [IEquatable](https://learn.microsoft.com/dotnet/api/system.iequatable-1)&lt;[MetadataValue](MetadataValue.md)&gt;

## Examples
A value is rarely named: the methods that take one are called with a text, a number or a date, which converts.

```csharp
var error = Error.LimitExceeded(
        ErrorUri.Tag("tag:example.com,2026:errors:quota-exceeded"),
        "Quota exceeded",
        "The monthly quota of reports is used up.")
    .WithMetadata("limit", 100)
    .WithMetadata("resetsAt", new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero))
    .WithMetadata("plans", MetadataValue.List("team", "enterprise"));

if (error.TryGetMetadata<int>("limit", out var limit))
    Console.WriteLine($"The limit is {limit}.");
```

## Remarks
### What a value holds
A value holds what JSON holds, so it is the same before and after an error is written and read (in a response, or by a serializer):

| Kind | Created from |
| ---- | ------------ |
| `Null` | [Null](MetadataValue_Null.md), a `null` text, `default` |
| `Boolean` | a `Boolean` |
| `Number` | a `Byte`, `SByte`, `Int16`, `UInt16`, `Int32`, `UInt32`, `Int64`, `UInt64`, `Single`, `Double` or `Decimal` |
| `String` | a `String`; a `Char`, `DateTimeOffset`, `DateTime`, `DateOnly`, `TimeOnly`, `TimeSpan` or `Guid`, as a text in one invariant format |
| `List` | [List](MetadataValue_List.md) |
| `Object` | [Object](MetadataValue_Object.md) |

A number is kept as its digits, so no digit is lost whatever the type that it came from. [TryGet&lt;T&gt;(T)](MetadataValue_TryGet.md) reads a value as the type that the caller asks for.

### What does not convert
A value of any other type does not compile. This is on purpose: an error is built while a failure is handled, and a value that is rejected there would replace the failure with an exception. See [the conversions](MetadataValue_Implicit.md) for what to pass instead (e.g., for an enum or a nullable number).

### Equality
Two values are equal when they are of the same kind and hold the same content: `100` is equal to `100L`, but not to the `Decimal` `100.0m` or to the text `"100"`. See [Equals(MetadataValue)](MetadataValue_Equals.md#equalsmetadatavalue).

### Immutability
A value is immutable, and so are the list and the dictionary that [TryGet&lt;T&gt;(T)](MetadataValue_TryGet.md) returns for a list and an object.

## Properties
| Name | Description |
| ---- | ----------- |
| [Kind](MetadataValue_Kind.md) | Gets what the value holds. |
| [Null](MetadataValue_Null.md) | Gets the value that holds nothing. |

## Methods
| Name | Description |
| ---- | ----------- |
| [Equals(MetadataValue)](MetadataValue_Equals.md#equalsmetadatavalue) | Determines whether the specified value is of the same kind and has the same content. |
| [Equals(Object)](MetadataValue_Equals.md#equalsobject) | Determines whether the specified object is a value that is equal to the current one. |
| [GetHashCode()](MetadataValue_GetHashCode.md) | Returns the hash code of the value. |
| [List(IEnumerable&lt;MetadataValue&gt;)](MetadataValue_List.md#listienumerablemetadatavalue) | Creates a list of the values of a sequence. |
| [List(ReadOnlySpan&lt;MetadataValue&gt;)](MetadataValue_List.md#listreadonlyspanmetadatavalue) | Creates a list of values. |
| [Object(IEnumerable&lt;KeyValuePair&lt;String, MetadataValue&gt;&gt;)](MetadataValue_Object.md#objectienumerablekeyvaluepairstring-metadatavalue) | Creates an object of the named values of a sequence. |
| [Object(ReadOnlySpan&lt;(String, MetadataValue)&gt;)](MetadataValue_Object.md#objectreadonlyspanstring-metadatavalue) | Creates an object of named values. |
| [ToString()](MetadataValue_ToString.md) | Returns the value as a text. |
| [TryGet&lt;T&gt;(T)](MetadataValue_TryGet.md) | Reads the value as the specified type. |

## Operators
| Name | Description |
| ---- | ----------- |
| [Equality(MetadataValue, MetadataValue)](MetadataValue_Equality.md) | Determines whether two values are equal: of the same kind, with the same content. |
| [Implicit(Boolean to MetadataValue)](MetadataValue_Implicit.md#implicitboolean-to-metadatavalue) | Converts a `Boolean` to a value. |
| [Implicit(Byte to MetadataValue)](MetadataValue_Implicit.md#implicitbyte-to-metadatavalue) | Converts a `Byte` to a value. |
| [Implicit(Char to MetadataValue)](MetadataValue_Implicit.md#implicitchar-to-metadatavalue) | Converts a `Char` to a value: a text of one character. |
| [Implicit(DateOnly to MetadataValue)](MetadataValue_Implicit.md#implicitdateonly-to-metadatavalue) | Converts a `DateOnly` to a value: a text in the ISO 8601 format, e.g., `2026-12-18`. |
| [Implicit(DateTime to MetadataValue)](MetadataValue_Implicit.md#implicitdatetime-to-metadatavalue) | Converts a `DateTime` to a value: a text in the ISO 8601 format, e.g., `2026-12-18T09:30:15Z`. |
| [Implicit(DateTimeOffset to MetadataValue)](MetadataValue_Implicit.md#implicitdatetimeoffset-to-metadatavalue) | Converts a `DateTimeOffset` to a value: a text in the ISO 8601 format, with its offset, e.g., `2026-12-18T09:30:15+01:00`. |
| [Implicit(Decimal to MetadataValue)](MetadataValue_Implicit.md#implicitdecimal-to-metadatavalue) | Converts a `Decimal` to a value, with its trailing zeros (e.g., `12.50`). |
| [Implicit(Double to MetadataValue)](MetadataValue_Implicit.md#implicitdouble-to-metadatavalue) | Converts a `Double` to a value: the shortest number that is read back as the same `Double`. |
| [Implicit(Guid to MetadataValue)](MetadataValue_Implicit.md#implicitguid-to-metadatavalue) | Converts a `Guid` to a value: a text of 32 digits in five groups, e.g., `d2719b0e-4b1c-4f6e-9a57-0c7f3f1f2a10`. |
| [Implicit(Int16 to MetadataValue)](MetadataValue_Implicit.md#implicitint16-to-metadatavalue) | Converts an `Int16` to a value. |
| [Implicit(Int32 to MetadataValue)](MetadataValue_Implicit.md#implicitint32-to-metadatavalue) | Converts an `Int32` to a value. |
| [Implicit(Int64 to MetadataValue)](MetadataValue_Implicit.md#implicitint64-to-metadatavalue) | Converts an `Int64` to a value. |
| [Implicit(SByte to MetadataValue)](MetadataValue_Implicit.md#implicitsbyte-to-metadatavalue) | Converts an `SByte` to a value. |
| [Implicit(Single to MetadataValue)](MetadataValue_Implicit.md#implicitsingle-to-metadatavalue) | Converts a `Single` to a value: the shortest number that is read back as the same `Single`. |
| [Implicit(String to MetadataValue)](MetadataValue_Implicit.md#implicitstring-to-metadatavalue) | Converts a `String` to a value. |
| [Implicit(TimeOnly to MetadataValue)](MetadataValue_Implicit.md#implicittimeonly-to-metadatavalue) | Converts a `TimeOnly` to a value: a text in the ISO 8601 format, e.g., `09:30:15`. |
| [Implicit(TimeSpan to MetadataValue)](MetadataValue_Implicit.md#implicittimespan-to-metadatavalue) | Converts a `TimeSpan` to a value: a text in the constant format of .NET, e.g., `00:00:30` or `1.02:03:04.5000000`. |
| [Implicit(UInt16 to MetadataValue)](MetadataValue_Implicit.md#implicituint16-to-metadatavalue) | Converts a `UInt16` to a value. |
| [Implicit(UInt32 to MetadataValue)](MetadataValue_Implicit.md#implicituint32-to-metadatavalue) | Converts a `UInt32` to a value. |
| [Implicit(UInt64 to MetadataValue)](MetadataValue_Implicit.md#implicituint64-to-metadatavalue) | Converts a `UInt64` to a value. |
| [Inequality(MetadataValue, MetadataValue)](MetadataValue_Inequality.md) | Determines whether two values are different: of another kind, or with another content. |

## See Also
* [Metadata](../Metadata/Metadata.md)
* [InternalMetadata](../InternalMetadata/InternalMetadata.md)
* [MetadataExtensions](../MetadataExtensions/MetadataExtensions.md)
* [MetadataValueKind](../MetadataValueKind.md)
