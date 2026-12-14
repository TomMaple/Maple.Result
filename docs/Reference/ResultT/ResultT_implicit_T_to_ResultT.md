# Result&lt;T&gt;.Implicit(T to Result&lt;T&gt;) Method
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.5/src/Maple.Result/Result.cs#L409" target="_blank">Result.cs</a>

Defines an implicit conversion of a given value of the type `T` to a successful [Result&lt;T&gt;](ResultT.md) (with a value), with the provided value.

```csharp
public static implicit operator Result<T>(T value);
```

### Type Parameters
#### `T`
The type of the value associated with a successful [Result&lt;T&gt;](ResultT.md).

### Parameters
#### `value` T
The value to implicitly convert.

### Returns
[Result&lt;T&gt;](ResultT.md)

A new instance of the [Result&lt;T&gt;](ResultT.md) record (with a value) that represents a successful operation with the provided *value* of the type `T`.

## Remarks
> [!NOTE]
> This is a recommended way to create a new successful [Result&lt;T&gt;](ResultT.md) instance (with a value). Another way is to use the [FromValue(T)](ResultT_FromValue.md) static method.

A `null` *value* is permitted when `T` is nullable (a nullable reference type or `Nullable<T>`); the resulting [Result&lt;T&gt;](ResultT.md) is successful and its [Value](ResultT_Value.md) is `null`.

C# does not apply a user-defined conversion from an interface type. When `T` is an interface and the value is declared as that interface, the conversion does not compile (CS0029); use [FromValue(T)](ResultT_FromValue.md) instead. A value declared as a class converts as usual.

> [!WARNING]
> When `T` is `object`, every value converts, a result too: `Result<object> r = failed;`, with `failed` a failed `Result<int>`, is a **successful** result whose value is the failed result. Convert the value of a result explicitly instead (e.g., `failed.Then(x => (object)x)`, which keeps the error).

## Examples
```csharp
Result<User> result = new User("John", "Doe");

IUser user = GetUser();
// Result<IUser> bad = user;               // CS0029: the value is declared as an interface
Result<IUser> good = Result.FromValue(user);

Result<int> failed = Error.NotFound(ErrorUri.Tag("tag:example.com,2026:errors:shop/items/not-found"), "Missing");
// Result<object> wrong = failed;          // compiles: a successful result whose value is the failed result
Result<object> converted = failed.Then(x => (object)x);   // a failed Result<object> with the same error
```
