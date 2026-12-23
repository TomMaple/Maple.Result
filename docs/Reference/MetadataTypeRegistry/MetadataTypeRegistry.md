# MetadataTypeRegistry Class
## Definition
Namespace: [Maple.Results](../namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.6/src/Maple.Result/ErrorExtensions/Items/MetadataTypeRegistry.cs" target="_blank">MetadataTypeRegistry.cs</a>

The types of an application whose values are written when they are metadata of an [Error](../Error/Error.md), each with the way to write a value as a text and to read it back.

```csharp
public sealed class MetadataTypeRegistry
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → MetadataTypeRegistry

## Examples
```csharp
var registry = new MetadataTypeRegistry()
    .Register<Money>()                              // a type with IParsable<T> and IFormattable
    .Register(AppJsonContext.Default.Plan)          // a type that is written as JSON
    .Register<Uri>(uri => uri.OriginalString, text => new Uri(text));

var metadata = Metadata.Empty
    .With("price", new Money(12.50m, "CAD"))
    .With("plan", new Plan("basic"));

var text = metadata.Write(registry);                // for another .NET process
var isRead = Metadata.TryRead(text, registry, out var copy);
Console.WriteLine(isRead && metadata.Equals(copy)); // True
```

## Remarks
A metadata value of any type is stored as it is. Which values are written depends on their types:

| Type | Registration | For another .NET process | In a response |
| ---- | ------------ | ------------------------ | ------------- |
| A built-in type (e.g., a number, a date or a `Guid`), see [Metadata](../Metadata/Metadata.md#values) | none | the type and the text | a plain value |
| An enum | none | the type and the name, or the number with [WriteEnumsAsNumbers](MetadataTypeRegistry_WriteEnumsAsNumbers.md) | as the JSON options of the host say |
| A type with `IParsable<T>` and `IFormattable` | [Register&lt;T&gt;()](MetadataTypeRegistry_Register.md#registert) | the type and the text | the text |
| A type that is written as JSON | [Register&lt;T&gt;(JsonTypeInfo&lt;T&gt;)](MetadataTypeRegistry_Register.md#registertjsontypeinfot) | the type and the JSON, as a text | the JSON |
| Any other type | [Register&lt;T&gt;(Func&lt;T, String&gt;, Func&lt;String, T&gt;)](MetadataTypeRegistry_Register.md#registertfunct-string-funcstring-t) | the type and the text | the text |
| A type that is not registered | | left out | left out |

**A value is matched by its exact type,** not by a base type or an interface: register each type whose values are added. A generic type is registered once for each type argument that is used: `Register<Box<int>>(…)` does not cover a `Box<string>`, and an open generic type (`Box<>`) cannot be registered. A list or a dictionary with text keys, e.g., a `List<int>`, needs no registration.

**The analyzer reports a value of a type that is not registered,** in a project that registers other types: see [MR0009](../../Analyzers/MR0009.md).

**The type is written by its name with its namespace,** without its assembly:

| Type | Name |
| ---- | ---- |
| `Money` in the namespace `MyApp` | `MyApp.Money` |
| `Item`, nested in `Order` | `MyApp.Order+Item` |
| `Box<int>` | ``MyApp.Box`1[System.Int32]`` |

So a type can move to another assembly, but a value that was written before its type or its namespace was renamed is read as an [UnresolvedMetadataValue](../UnresolvedMetadataValue/UnresolvedMetadataValue.md).

**An enum that another process wrote is an [UnresolvedMetadataValue](../UnresolvedMetadataValue/UnresolvedMetadataValue.md)** unless it is registered; [TryGetMetadata](../MetadataExtensions/MetadataExtensions_TryGetMetadata.md) reads it as the enum in both cases. Register it with the functions (e.g., `Register<Tier>(tier => tier.ToString(), Enum.Parse<Tier>)`) when two errors have to be equal after they were sent to another process.

**The name of a type is only compared** with the names of the registered types. It is never turned into a type, so a payload cannot choose what is created.

The packages that serialize an error or write it as a response have a registry in their options. A library registers its types in a method of its own (e.g., an extension method of the registry), which the application calls. Register the types when the application starts: the registry becomes read-only when it is first used, and can then be used by several threads.

## Constructors
| Name | Description |
| ---- | ----------- |
| MetadataTypeRegistry() | Initializes a registry without types. |

## Properties
| Name | Description |
| ---- | ----------- |
| [IsReadOnly](MetadataTypeRegistry_IsReadOnly.md) | Gets a value indicating whether the registry can no longer be changed. |
| [WriteEnumsAsNumbers](MetadataTypeRegistry_WriteEnumsAsNumbers.md) | Gets or sets a value indicating whether an enum is written for another .NET process by its number. |

## Methods
| Name | Description |
| ---- | ----------- |
| [MakeReadOnly()](MetadataTypeRegistry_MakeReadOnly.md) | Makes the registry read-only. |
| [Register&lt;T&gt;()](MetadataTypeRegistry_Register.md#registert) | Registers a type that formats and parses itself. |
| [Register&lt;T&gt;(Func&lt;T, String&gt;, Func&lt;String, T&gt;)](MetadataTypeRegistry_Register.md#registertfunct-string-funcstring-t) | Registers a type with the functions that write and read a value. |
| [Register&lt;T&gt;(JsonTypeInfo&lt;T&gt;)](MetadataTypeRegistry_Register.md#registertjsontypeinfot) | Registers a type that is written as JSON. |

## See Also
* [Metadata](../Metadata/Metadata.md)
* [InternalMetadata](../InternalMetadata/InternalMetadata.md)
* [UnresolvedMetadataValue](../UnresolvedMetadataValue/UnresolvedMetadataValue.md)
* [Problem Details Format](../../problem-details.md#metadata)
