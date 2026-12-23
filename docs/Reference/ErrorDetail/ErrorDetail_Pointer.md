# ErrorDetail.Pointer Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>

Builds a *JSON Pointer* ([RFC 6901](https://datatracker.ietf.org/doc/html/rfc6901)) in the string form from names and array indexes, escaping the names.

## Overloads
| Name | Description |
| ---- | ----------- |
| [Pointer(ReadOnlySpan&lt;Object&gt;)](#pointerreadonlyspanobject) | Builds a JSON Pointer from names and array indexes, passed one by one, escaping the names. |
| [Pointer(IEnumerable&lt;Object&gt;)](#pointerienumerableobject) | Builds a JSON Pointer from a collection of names and array indexes, escaping the names. |

## Remarks
A `string` segment is a name: `~` is written as `~0` first, then `/` as `~1` (e.g., the name `a/b` gives `/a~1b`). An empty name is a valid segment (`Pointer("")` is `/`). A segment of a built-in integer type (`sbyte`, `byte`, `short`, `ushort`, `int`, `uint`, `long`, `ulong`, `nint` or `nuint`) is an array index: it must not be negative, and it is written in decimal with the invariant culture. A `char` (a character, not a number) and an enumeration value are not indexes.

The result is always accepted by the constructor of [ErrorDetail](ErrorDetail.md). Without segments, it is the empty pointer, which points to the whole input.

Use it for a name that comes from the input, e.g., a dictionary key or a form field, because a `~` in a name that is not escaped makes the constructor throw, and a `/` gives a wrong pointer.

### A collection of segments
A path collected while walking the input, e.g., a `List<object>` of names and indexes or a `List<string>` of names, is passed as it is: it binds to [Pointer(IEnumerable&lt;Object&gt;)](#pointerienumerableobject). The segments are objects, so the other collections compile too, but as **one** segment, which makes the method throw:

* a collection of a value type (e.g., a `List<int>` or an `int[]` of indexes), which does not convert to `IEnumerable<object>`;
* a collection after other segments (e.g., `Pointer("items", path)`).

Spread such a collection into a collection expression: `Pointer([.. indexes])`, `Pointer(["items", .. path])`. The message of the exception says so, and the analyzer reports such a call: see [MR0007](../../Analyzers/MR0007.md), whose code fix writes the collection expression.

## Pointer(ReadOnlySpan&lt;Object&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/ErrorDetail.cs#L119" target="_blank">ErrorDetail.cs</a>

Builds a JSON Pointer from names and array indexes, passed one by one, escaping the names.

```csharp
public static string Pointer(params ReadOnlySpan<object> segments);
```

### Parameters
#### `segments` [ReadOnlySpan](https://learn.microsoft.com/dotnet/api/system.readonlyspan-1)&lt;[Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;
The names ([string](https://learn.microsoft.com/dotnet/api/system.string)) and the array indexes (any built-in integer type, e.g., [int](https://learn.microsoft.com/dotnet/api/system.int32) or [long](https://learn.microsoft.com/dotnet/api/system.int64)), in order.

### Returns
[String](https://learn.microsoft.com/dotnet/api/system.string)

The pointer, e.g., `/items/0/name`; empty when there are no segments.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)<br>
A segment is `null`.

[ArgumentOutOfRangeException](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception)<br>
An index is negative.

[ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception)<br>
A segment is not a `string` or a built-in integer type (e.g., a `char`, an enumeration value, a `double` or an `Int128`). For a collection passed as one segment, the message shows how to spread it.

### Examples
```csharp
ErrorDetail.Pointer("items", 0, "name");   // /items/0/name
ErrorDetail.Pointer("a/b", "c~d");         // /a~1b/c~0d
ErrorDetail.Pointer("rows", row.Index);    // /rows/3, e.g., with a uint index
ErrorDetail.Pointer();                     // (empty): the whole input
ErrorDetail.Pointer([.. indexes]);         // /1/2, with a List<int> { 1, 2 }
ErrorDetail.Pointer(["items", .. path]);   // /items/0/name, with a List<object> { 0, "name" }

var error = Error.Validation(ErrorUri.Tag("tag:example.com,2026:errors:shop/items/invalid"), "Invalid data.")
    .WithErrorDetail(ErrorDetail.Pointer("items", 1, fieldName), "The value is required.");
```

## Pointer(IEnumerable&lt;Object&gt;)
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/ErrorDetail.cs#L144" target="_blank">ErrorDetail.cs</a>

Builds a JSON Pointer from a collection of names and array indexes, escaping the names, e.g., a path collected while walking the input.

```csharp
public static string Pointer(IEnumerable<object> segments);
```

### Parameters
#### `segments` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)&lt;[Object](https://learn.microsoft.com/dotnet/api/system.object)&gt;
The names ([string](https://learn.microsoft.com/dotnet/api/system.string)) and the array indexes (any built-in integer type, e.g., [int](https://learn.microsoft.com/dotnet/api/system.int32) or [long](https://learn.microsoft.com/dotnet/api/system.int64)), in order. The collection is enumerated once.

### Returns
[String](https://learn.microsoft.com/dotnet/api/system.string)

The pointer, e.g., `/items/0/name`; empty when the collection is empty.

### Exceptions
[ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception)<br>
The `segments` or a segment is `null`.

[ArgumentOutOfRangeException](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception)<br>
An index is negative.

[ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception)<br>
A segment is not a `string` or a built-in integer type (e.g., a `char`, an enumeration value, a `double` or an `Int128`).

### Remarks
A collection of a value type (e.g., a `List<int>`) does not convert to `IEnumerable<object>`, so it does not bind to this overload: spread it into a collection expression (`Pointer([.. indexes])`). See [A collection of segments](#a-collection-of-segments).

### Examples
```csharp
var path = new List<object> { "items", 0, "name" };
var names = new List<string> { "address", "city" };

ErrorDetail.Pointer(path);                                      // /items/0/name
ErrorDetail.Pointer(names);                                     // /address/city
ErrorDetail.Pointer(path.Where(segment => segment is string));  // /items/name
```

## See Also
* [ErrorDetail.PropertyPointer](ErrorDetail_PropertyPointer.md)
* [MR0007: A segment of ErrorDetail.Pointer is never a name or an index](../../Analyzers/MR0007.md)
* [RFC 6901: JavaScript Object Notation (JSON) Pointer](https://datatracker.ietf.org/doc/html/rfc6901)
