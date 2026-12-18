# Error.GetHashCode() Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.5/src/Maple.Result/Error.cs#L522" target="_blank">Error.cs</a>

Returns a hash code that is consistent with [Equals(Error)](Error_Equals.md), incorporating the content of the [Extensions](Error_Extensions.md).

```csharp
public override int GetHashCode();
```

### Returns
[Int32](https://learn.microsoft.com/dotnet/api/system.int32)

A hash code for the current [Error](Error.md).

## Remarks
The hash code is computed from all properties of the [Error](Error.md), including the type names and the written values of the [Extensions](Error_Extensions.md) (combined independently of their order). This keeps the hash code consistent with the value-based [Equals(Error)](Error_Equals.md): two [Error](Error.md) instances that are equal always produce the same hash code.

[Error](Error.md) is immutable, so its hash code never changes over the lifetime of an instance, and an error can be safely used as a key in a hash-based collection (such as a `Dictionary<TKey, TValue>` or a `HashSet<T>`). Methods such as [With&lt;T&gt;(T)](Error_With.md) and [Without&lt;T&gt;()](Error_Without.md) return a new instance.

> [!NOTE]
> The hash code of a [TemplatedMessage](../TemplatedMessage/TemplatedMessage.md) parameter comes from the value itself. Storing a mutable object (e.g., a list) and changing it later changes the hash code of the error; store immutable values. The written value of an extension item is read once and kept, so an item must not change once it is part of an error.

## See Also
* [Equals(Error)](Error_Equals.md)
* [Extensions](Error_Extensions.md)
