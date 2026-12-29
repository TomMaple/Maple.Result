# Design decisions
What the library leaves out or does differently on purpose, why, and what to use instead. The [goals](goals.md) are the principles behind these decisions.

A decision here can be revisited: open a discussion with the case that it does not cover. Adding a member later breaks nobody, while removing one is a breaking change, so the library starts without a member when in doubt.

## Contents
* [Results](#results)
* [Errors](#errors)
* [Chaining](#chaining)
* [The analyzer](#the-analyzer)
* [Names](#names)

## Results
### A class, not a struct
`Result` and `Result<T>` are sealed record classes. A struct always has a `default` value that nobody created, and in a result type that value has to be either a success (often with the value `0`, which reads as data) or a failure without an error. A class has no such state: an unassigned result is `null`, which the nullable analysis of the compiler tracks. `Result.Success()` returns one cached instance, so a successful `Result` allocates nothing.

### `Value` throws on a failed result
Reading `Result<T>.Value` of a failed result throws an `InvalidOperationException` whose message names the error. Returning `default` instead would turn a forgotten check into a valid-looking value (e.g., `0`), far from the place of the mistake. Check `IsSuccess` or `IsError` first, or read the value with `TryGetValue` (see [Reading a result](guides/results.md#reading-a-result)).

### `Error` is `null` on a successful result
`Error` is an `Error?`, not a property that throws: unlike a value of `T`, it can express that there is none, and the compiler warns when it is used without a check (`IsError` and `TryGetError` tell the nullable analysis that it is set). A throwing `Error` would replace that warning with an exception at run time, would break patterns such as `result is { Error: { } error }` and `result.Error?.Title`, and would throw in every `ToString()`, logger or serializer that reads a successful result.

### `Value` and `Error` stay public
`TryGetValue` and `TryGetError` cover the early return without them, but both properties are kept:
* `Error`: hiding it adds no safety, as `Error?` already forces the check, and it would cost the patterns above and the error in structured logs.
* `Value`: it is what tests assert on (and the exception names the error when such a test fails), what property patterns match (`result is { IsSuccess: true, Value: var value }`), and what an expression tree can read, as it cannot contain an `out` variable (CS8198). Like `unwrap()` in Rust, a throwing `Value` fails fast.

### No `Deconstruct`
`var (value, error) = result;` would give both parts without a check, which is exactly the unchecked access that the throwing `Value` and the nullable `Error` prevent.

### No `GetValueOrDefault`
A fallback value hides the error silently, and a parameterless overload would bring back a failed `Result<int>` that reads as `0`. The same is one expression away, with the error in sight:

```csharp
int count = result.TryGetValue(out var value) ? value : 0;
int count = result.Match(value => value, _ => 0);
int count = result.IsSuccess ? result.Value : 0;
```

### `TryGetValue` and `TryGetError`
The names follow `Dictionary<TKey, TValue>.TryGetValue`: `Try` already means “`false` when there is none”. A suffix such as `TryGetValueIfSuccess` would collide with the `IfSuccess()` extension methods, and a `TryGetError(out error, out value)` would only repeat a negated `TryGetValue(out value, out error)`.

### No `IOperationResult<T>`
`Result<T>` would be its only implementation, and it is sealed, so whatever takes the interface can take `Result<T>`. Covariance, the one thing an interface could add, would not fit: an `IOperationResult<out T>` cannot declare `TryGetValue(out T)` (CS1961). An interface-typed result would also lose the implicit conversions (C# has no user-defined conversion to an interface, so `IOperationResult<int> F() => 5;` would not compile) and the extension methods, which are defined on `Result<T>`. The non-generic `IOperationResult` exists for the code that handles both result types alike, and it cannot be implemented outside the library.

### `Result.Success()` is a method
It is a factory, like `Result.FromError()` and `Result<T>.FromValue()`, so the three are written the same way.

## Errors
### One error per result
A failed result holds one `Error`. Several failures of one request (e.g., the invalid fields of a form) are the [error details](guides/errors.md#error-details-validation-errors) of that error, which is also how an RFC 9457 problem details response carries them. There is no `Combine` or `Merge` of several failed results: a list of errors has no single category, type *URI* or title, so it cannot be written as one response. Turning the results of a validation library (e.g., ASP.NET Core `ModelState` or FluentValidation) into error details belongs in an adapter package, not in the core.

### One error type
`Error` is the only error type: there is no custom error type parameter (`Result<T, TError>`) and no base class to derive from. The error is the contract with the clients: every error has a category, a type *URI* and a title, and it can be written as a problem details response and read back by another service. Data of your own goes into an [extension item](#typed-extension-items-not-a-bag-of-values) of the error, not into an error type of your own.

### No exception inside an error
An error is meant to be read by clients, so it carries neither an exception nor its message, which can reveal the internals of a service. `Result.Try()` and `Result.TryAsync()` take a required mapper from the exception to the error (see [Turning exceptions into results](guides/chaining.md#turning-exceptions-into-results)); the mapper can copy what is safe to show, e.g., the type of the exception, into the metadata, and what only the code of the service may read into the internal metadata, which no response carries (it is still part of the error that a converter writes for another .NET process). Log the exception where it is caught.

### Typed extension items, not a bag of values
Besides its category and the members of RFC 9457, an error holds *extension items*: objects of types of their own, e.g., the error details, the retry hint of a resilience package or a type of your application. A bag of keys and values is not the stored form, because every consumer of a value would have to know its key and parse it: a number that was `120` in one process comes back from JSON as an `int`, a `long`, a `decimal` or a `double`, and each package would write its own tolerant reader for it. An item is read as what it is (`error.TryGet<RetryAfter>(out var retryAfter)`), and in the process that added it, that is the same instance. A package or an application adds a type of its own without a change of the core. Values that need no type go into the `Metadata` item (`error.WithMetadata("limit", 100)`), which is one item among the others.

### One item of each type
An error holds at most one item of a type, and `With()` replaces it. A type that needs several values holds them itself: the `ErrorDetails` item has the whole list, and a single error detail is not an item. Several items of one type would need a second way to read them (one or all of them), would make a member of the response an object in one error and an array in the next, and would bring their order into the equality of the error. The builder has no `Add()` that throws when there is an item already, as that is a state of the error and not an invalid argument: `Set()` replaces it, `TryAdd()` returns `false`, and `Update()` builds the new item from the one that is there.

### No visibility flag on an item
Whether an item reaches a response follows from its type, not from a property that is set for each error:

* An item that declares a public value is written by every package that writes a response, which does not have to know its type.
* An item that a package knows, by its type or by an interface of the abstractions package of its domain, is handled by that package (e.g., a retry hint is written as the `Retry-After` header) and ignored by the others.
* Any other item is internal: it stays in the error for the code of the service, and no response carries it.

A flag would be one more value to get right for every error, and a wrong or forgotten one would publish the internals of a service. With the type, an item reaches a response only when its author meant it to. Code that does not know where its error ends up (e.g., a storage abstraction, or business logic shared by several applications) chooses with the item that it adds: `Metadata` for the values that clients may see, `InternalMetadata` for the others.

### An item writes itself
An item turns itself into a text and reads itself back from it, in a format of its own, and a public item also gives its value as plain values (texts, numbers, lists and the like). It is not handed to the serializer of the host: under Native AOT the host has no type information for a type that it does not know, and its options (e.g., the naming policy) would give the same item another JSON in each application, so the reader of another service would not find what it looks for. An item that is written as JSON uses the type information of a source-generated context of its own. Two interfaces that gave such an item all of this from its `JsonTypeInfo<T>` alone were built and left out before 3.0: no code of the core or of the other packages used them, adding them later is not a breaking change, and removing them after a release would be one. Whether they are added is [#404](https://github.com/TomMaple/Maple.Result/issues/404).

### Two items are equal when their texts are equal
Two items of one type are equal when the texts that they write are equal, character by character; the core does not know whether a text is JSON. An error is then equal to the one that another process reads from it, also when that process does not know the type of an item and holds only its text. Comparing JSON by its structure (ignoring white space and the order of the properties) was considered: the core would have to know the format of every text, and it would matter only for a text that other code wrote, as an item always writes the same one. How a converter carries the text (as a string, or as nested JSON) is its own choice and does not change the equality.

The two metadata items of the core are the exception: they compare their values, see [A metadata value is stored as it is given](#a-metadata-value-is-stored-as-it-is-given).

### A public item gives a name and a value, not the members of a response
A public item hands over one value (`GetValue()`) and suggests a name for it (`MemberName`); the library that builds the output decides where they go. The item does not return the members of a response: an error is also mapped to the models of other protocols, each with a schema of its own, and the code that creates an error does not know which of them it ends up in. Placing the content is the job of the package that writes the output, which is the one that knows the format:

* A library that does not know the type of an item writes the value under the suggested name.
* A package that knows the type writes it where its format has a place for it. A package that writes problem details writes each value of `Metadata` as a member of its own, which is why the suggested name of that item (`metadata`) is not in such a response; it may write the error details in another shape, which it builds from the typed `ErrorDetails.Items`.

An item returned a dictionary of members at first (`GetMembers()`). It put the name inside the value, one level deeper than needed for an item with one value, which is nearly every item, and it let an item decide the top level of a response, which is the choice of its writer. With one value, an item can no longer write several top-level members; it gives a dictionary, and a writer that knows the type may spread it.

The value has no type parameter on the interface. A writer handles the items without knowing their types, so it needs the value as an `object` in any case; a type parameter could not limit the value to what can be written, and reading (`TryReadValue()`) gets what the reader of a response produced, which is not typed. The two items of the core return their value with its type from a method of their own (`ErrorDetails.GetValue()` a list, `Metadata.GetValue()` a dictionary).

### The name of a member is not the name of a type
A public item declares the name that it suggests for its value (e.g., `retryAfter`). The full name of its .NET type identifies it only between .NET processes, in the JSON of the converter packages: in a response, it would make the rename or the move of a class a breaking change of the API, and it does not follow the naming recommendation of RFC 9457 (section 4: letters, digits and `_`). Where the type name is written, it is only compared with the names of the types that the reading code asks for or has registered. It is never turned into a type, as `TypeNameHandling` of *Newtonsoft.Json* does, so a payload cannot choose what is created.

### Adding an item never throws for what it will write
An item is added while a failure is handled, and an exception there would replace the failure that the error describes. So neither `With()` nor a method of the builder checks an item against the rest of the error: two items that suggest the same name, or an item that suggests the name of a standard member, are accepted. The package that writes the response resolves it, with rules that the application can change: by default, a member named like a standard one is left out, and of two items with one name, the value of the one that was added later is written (see [Names](problem-details.md#names)). An invalid argument is still rejected where it is passed (e.g., `null`, or a pointer that is not a JSON Pointer).

### No metadata key is rejected
`WithMetadata()` throws only for a `null` key. Any other key is stored, also one that a response cannot have: an empty or a padded key, or the name of a member of the format (e.g., `type`). The package that writes the response leaves that value out (see [Metadata](problem-details.md#metadata)). Rejecting the key where it is added was the earlier rule, and it had the cost that the previous decision describes: a key often comes from data (e.g., the name of a field, or a member of the response of another service), and an `ArgumentException` for it would replace the failure that the error is about. A key that is written in the code is a constant, so an analyzer rule reports it at build time, which is earlier than an exception: [MR0008](Analyzers/MR0008.md).

### A metadata value is stored as it is given
The values of `Metadata` and `InternalMetadata` are objects of any type, and an item stores them as they are: `error.WithMetadata("plan", plan)` keeps the instance, and `TryGetMetadata<Plan>()` returns it. An error lives mostly in one process, where a value needs no conversion; writing it is the rarer case, and the one that has rules.

* **Adding a value never throws, whatever its type.** What is written is decided when the error is written. These types are: `null`, a text, a boolean, a `char`, the numeric types, the date and time types, a `TimeSpan`, a `Guid`, a `JsonElement`, an enum, and a list or a dictionary with text keys of such values. A value of another type is written when it is registered (see [the next decision](#the-types-of-an-application-are-registered-with-methods)), and otherwise stays in the process: it is left out of the text of the item and of a response. Nothing throws there either, as an error is also written while a failure is handled: a list or a dictionary that throws while it is enumerated (e.g., a lazy sequence whose source is closed) is left out too, and a value whose `ToString()` throws has no text where it cannot be left out (a parameter of a template, a raw member in `Error.ToString()`). The one exception is an element of a disposed `JsonDocument`, also inside a list: it is a mistake of the calling code, and leaving the value out would hide it.
* **The text of an item has the types of its values.** Another .NET process reads a value as the type that it had: an `int` as an `int`, a `DateOnly` as a `DateOnly`. A value whose type JSON does not tell is written as `{"$type":"System.Int32","$text":"100"}`, with the names that the entry of an item has in a serialized error; `null`, a text and a boolean are plain JSON, and a list or a dictionary is written by element, without the name of its collection type. A type name is only compared with the names of the types that are written, never turned into a type, and a value with a name that is not known is an `UnresolvedMetadataValue`, which keeps the name and the text and is written back unchanged. So reading never fails because of a value, and a service passes on what it does not understand.
* **A response has no types.** Its reader is a client that may not be .NET, so a value is plain JSON there, and a value that is read from a response is a plain value: a number is a `long`, a date its text.
* **A value is read the same wherever the error came from.** `TryGetMetadata<T>()` returns a value that is a `T` as it is. Otherwise it converts the value: a number to any numeric type that holds it, a text to the date or the `Guid` whose format it has. The same call reads a value of this process, of another .NET process and of a response, so no reader writes its own tolerant conversion.
* **Two metadata items compare their values with `Equals`**, and lists and dictionaries by their content: their count, and then each element in its order or the value of each key. The keys of such a dictionary are compared with `Equals` too, not with the comparer of the dictionary: two dictionaries can have different comparers, and the result would depend on which one is asked. Their texts cannot be compared as those of other items are (see [Two items are equal when their texts are equal](#two-items-are-equal-when-their-texts-are-equal)), as a text leaves out the values that are not written. The cost is that the same number of two types is two values: `100` is not equal to `100L`.
* **A metadata item and an unresolved entry are still compared by their texts,** so an error is equal to the one that another process read from it. The text has the types, so it tells `100` from `100L` as `Equals` does. Equal values may still be written differently (the `decimal` values `1.0` and `1.00`), so no hash code of the values or of the text agrees with both comparisons: the hash code of an error covers only the type name of a metadata entry.
* **A value is not copied.** An object that changes after it was added changes the error, and its hash code; keeping it unchanged is up to the caller.
* **An enum is written by its name between .NET processes,** as a name is readable in a log and does not change its meaning when a member is added or the members are numbered again. The registry has a setting for the number, for an enum whose members are renamed. In a response, the JSON options of the host decide, so that an enum looks the same in an error as in every other response of the application. Reading (`TryGetMetadata<MyEnum>()`) accepts a name in any case and a number, so it does not depend on that choice.

The earlier design gave the values a type of their own, `MetadataValue`, which held what JSON holds, so that a value that cannot be written did not compile. It made the common case pay for the rare one: an object of the application had to be taken apart before it could be added, and came back in parts. The type is now the internal form in which the values are written and read.

### The types of an application are registered with methods
A `MetadataTypeRegistry` has the types of an application whose values are written, each with the way to write a value and to read it back: a type with `IParsable<T>` and `IFormattable`, a type with its `JsonTypeInfo<T>`, or any type with two functions.

* **There is no fallback that finds types by reflection,** no attribute and no parameter that takes assemblies: all three forms work under Native AOT, and what an error can carry to a client is written in one place. A type that was forgotten is reported at build time ([MR0009](Analyzers/MR0009.md)).
* **The registry is not static.** Its instances are in the options of the packages that serialize errors and write responses, so two hosts in one process, or two tests, do not share one. It becomes read-only when it is first used, as `JsonSerializerOptions` does.
* **It is passed to the two metadata items, not to the contract of every item:** `Write(registry)`, `TryRead(text, registry, out item)` and `GetValue(registry, options)`. Any other item writes itself, so it needs no registry.
* **The JSON of a registered type is a text between processes** (`"$text":"{…}"`), as the text of any other type is. A store that reorders or reformats JSON does not change it, and the format has one form. In a response, it is JSON.
* **The equality of two errors did not get a new rule.** `Write()` has no registry, so a metadata item with a value of a registered type is not equal to an entry that nothing has read. A converter reads the two metadata items with its registry, so they are compared by their values.
* **A function that throws is a value that is not written or not read,** for the same reason that adding a value never throws.

### The members of an item are extension members next to it
`Error` and `ErrorBuilder` have only the members of every item: `With`, `Without`, `TryGet` and `Has`, and `Set`, `TryAdd`, `Remove` and `Update`. What is specific to an item is declared next to it, as extension members: `WithErrorDetail()` and `GetErrorDetails()` in `ErrorDetailsExtensions`, `WithMetadata()` and `TryGetMetadata<T>()` in `MetadataExtensions`. The items of the core are written as the item of any other package is (e.g., the retry hint `RetryAfter` of the resilience package, which declares `IsRetryable()` for an error), so `Error` does not grow with each of them, and the core shows that an item needs no access to the internals of an error. The extension classes are in the namespace of `Error`, so the calling code needs no `using` directive.

Reading is a method (`error.GetMetadata()`, `error.GetErrorDetails()`) and not a property: the values come from an item that may have to be read from its written form first, which is more work than a property suggests.

### Reading never fails because of an item
An error that another process wrote can hold an item that the reading process cannot type: it does not reference the type, the item is of a newer version, or its value is damaged. Such an item stays in the error as it was read and is written back unchanged, so a service passes on what it does not understand, and an older consumer reads an error with a newer item. `TryGet<T>()` types an item when the code asks for it, with the reader of `T`, and returns `false` when that fails. A registry of the item types is therefore optional: a reader needs one only to type the items while it reads, e.g., so that a package that writes a response finds the public members of an item that came from another service.

**The core does not repair a text that is not valid Unicode.** JSON allows the escape of a lone surrogate (`\ud800`), which is not valid Unicode, and RFC 8259 calls what software does with it unpredictable: some libraries replace it with `U+FFFD`, some keep it, and `System.Text.Json` throws when the text is read. The core treats it as any other damaged value: the item is not read, and a `JsonElement` that was added as a value is left out when the item is written. A text that cannot be left out (a raw member in `Error.ToString()`, a parameter of a template) is shown as its JSON. The packages that read a response follow the same rule, so that a value means the same in each of them.

Such a text is recognised in the raw JSON, before it is read, so that nothing is thrown inside either. A response of another service can have any number of them, and an exception that is thrown and caught for each one would make it slow to read, at each read.

### Removing or replacing an item removes the raw members that it is read from
An item without an entry is read from the raw members of the error, so an item that is removed only from the entries would be back at the next call. `Without<T>()` of a public item therefore removes the raw member with its name too, `WithoutMetadata(key)` the raw member with that name, and `WithoutMetadata()` all of them, as the metadata is read from all of them. The raw members come from another service, and an application removes a value before the error is logged or passed on (e.g., an internal identifier).

Adding a public item, or setting a metadata value, follows the same rule: it removes the raw member with that name, as the original of a value that was masked must not stay in the error either.

* **A `Metadata` item that is added as a whole removes no raw member.** It is read from all of them, but so are other items (e.g., `errors`), which adding metadata must not remove.
* **Hiding a removed item was not enough:** its value would stay in the raw members, and in the text of the error in a log.
* **Removing all the metadata also removes the items that are only read from a raw member,** e.g., the error details of a response (`errors`). Keeping `errors` would leave it in the metadata too, so the metadata would not be empty. An application that wants to keep such an item removes the metadata by its keys.
* **`ErrorBuilder` has no method that removes a raw member:** `WithoutMetadata(key)` removes any of them.

### A default for one metadata value has a method of its own
`TryAdd<T>()` adds an item when there is none of its type, and an error with any raw member has metadata. So a default for `limit` would not be added to an error of a response that has only `orderId`. `TryAddMetadata(key, value)` looks for the key instead.

* **`TryAdd<T>()` does not compare the keys of a `Metadata` item with the raw members.** An item that was added as it is would hide the other raw members from the metadata, so it would have to be merged with them, and `TryAdd<T>()` would have another rule for this item than for every other one. It would also add all the values or none.
* **The key is there when `GetMetadata()` would have it.** After the call, the metadata always has the key.
* **There is no overload for several values:** a `bool` does not say which of them were added.
* **`TryAddInternalMetadata()` exists because the methods of the two items come in pairs.** The internal metadata is never read from the raw members.

### `errors` is assembled where the response is written
The `errors` member does not belong to one item. The `ErrorDetails` item has the error details of the core and suggests the name `errors` for them, an item of another package can contribute its own (e.g., localized ones), and the package that writes the response merges them. The shape of the member, the array of RFC 9457 or the dictionary of ASP.NET Core, is an option of that package too: the code that creates an error does not know which response it ends up in, so it does not choose the wire format with the type of an item.

### No new `ErrorCategory`
The eleven categories cover every HTTP status code: each code is written or read as one of them (see [Category and status](problem-details.md#category-and-status)). The values are stored and serialized, so they are never renumbered, and the members are declared in the order of their status codes, not of their values. A finer distinction belongs in the type *URI* of the error.

### No maximum length in `ErrorUri`
The *URI* patterns run in linear time (`RegexOptions.NonBacktracking`, about 1.5 ms per megabyte, also for input that is rejected), so a long input cannot stall the parser. A limit would be arbitrary, it would reject long but valid `data:` *URI*s that `ErrorUri.Other()` accepts, and the size of what is read is limited by the transport. Adding a limit later would be a breaking change.

### `ErrorUri` accepts square brackets outside the host
*RFC 3986* allows `[` and `]` only around an IP address in the host. `ErrorUri.Locator()` and `ErrorUri.Other()` accept them in every part, e.g., `https://example.com/orders?ids[]=1`: such addresses are common, and browsers and `System.Uri` accept them. `ErrorUri.Parse()` and `TryParse()` use the rules of the factory methods, so a stricter rule would reject what another service sent, and the error would lose its instance or the identity of its type. Rules that are strict for writing and tolerant for reading would make the two disagree about what a valid value is.

### The HTTP mapping stays in the packages that write and read HTTP
The core has no type that maps a category to a status code. The [default mapping](problem-details.md#category-and-status) is part of the problem details format, and the packages that write and read problem details implement it and let you change it in both directions. The core shares only the names of the format: `Maple.Results.Http` has the member names, and the default titles and type *URI*s of the status codes.

### The error types of the packages are *URI Tags* of one scheme
An error type that a `Maple.Result.*` package defines is a *URI Tag* (RFC 4151) of this form:

```
tag:mapledev.engineer,2026-03-03:errors:result/<aggregate>/<error-type>
```

e.g., `tag:mapledev.engineer,2026-03-03:errors:result/http-client/request-timed-out`.

* **A *URI Tag*, not a *URI Locator*:** the type is an identifier that clients compare, and it has to outlive a move of the documentation or of the repository. A locator promises a page at that address for as long as the type exists; RFC 9457 allows a type that cannot be dereferenced and gives a *URI Tag* as its example.
* **`mapledev.engineer,2026-03-03`:** the authority and a date on which it was held by the author. The date is part of the name of the authority and not a version: it is the same in every package and never changes.
* **`errors`:** the namespace of the error types of the authority, so that the same authority can name other things. It is plural, as a namespace holds many types, and “error” rather than the “problem” of RFC 9457, as the library calls it an `Error` and an error is not always written as an HTTP response.
* **`result`:** the family of the `Maple.Result.*` packages.
* **`<aggregate>`:** the package or the area that defines the type (e.g., `http-client`, `resilience`). It is required, so that every type has the same depth and the name of a type can never be read as an aggregate. `core` is reserved for the types of this package, which defines none now: `HttpErrorUris` are *URI Locators* of the RFC sections of the status codes.
* **`<error-type>`:** the name of the type (e.g., `rate-limited`).
* **Lower case and kebab-case:** *URI Tags* are compared character by character (RFC 4151, section 2.4), so `requestTimedOut` and `requesttimedout` would be two types. With lower case only, a client cannot get the case wrong.
* **A type is permanent:** it is never renamed or reused, as clients (also those that are not written in .NET) compare the type of a serialized error with it.

The [errors guide](guides/errors.md#naming-a-uri-tag) suggests the same form for the types of your application, and shows the forms that other projects use.

## Chaining
### `Then()` and `Else()`, not `Map()` and `Bind()`
One method transforms a result whatever the function returns: a value, a result or an error. A separate `Map()` would compile a function that returns a result into a result of a result, and a function that returns an `Error` into a successful result that holds the error. See [Why are methods like `Bind()`, `Map()` and `Tap()` not available?](../README.md#why-are-methods-like-bind-map-and-tap-not-available). There is also no single name for synchronous and asynchronous functions: `ThenAsync()` says that the call returns a task.

### A conditional that returns a value or an error does not compile in `Then()`
`result.Then(user => user.Age >= 18 ? user : error)` is a compile error (CS1662): the two branches have no common type. An overload that makes it compile was rejected: the check would have no name, every asynchronous form would need the same overload, and what the call binds to would depend on an overload priority. Convert one branch to a result instead:

```csharp
Result<User> adult = result.Then(user => user.Age >= 18 ? Result.FromValue(user) : error);
```

### Calls that stay compile errors
These calls are rejected by the compiler, not by the library, and the library adds no overloads to make them compile:
* A LINQ query that mixes a `Task` and a `ValueTask` source: convert one of them (e.g., `valueTask.AsTask()`).
* `MatchAsync()` with one function that returns a `Task` and one that returns a `ValueTask`: return the same kind of task from both.
* `ElseAsync(error => throw …)` (CS0121): a lambda that only throws has no return type, so the compiler cannot choose between the overloads. On a result, use `Else(error => throw …)`; on a task of a result, give the lambda a return type (e.g., `Result<int> (Error error) => throw …`).

### A global `ConfigureAwait` default
The asynchronous methods take a `continueOnCapturedContext` argument, and `ResultConfiguration.ContinueOnCapturedContext` sets its default for the whole process. The global setting exists because the LINQ query syntax cannot pass an argument to the methods that it calls. See [Asynchronous methods in UI applications](guides/chaining.md#asynchronous-methods-in-ui-applications).

## The analyzer
### The errors cannot be configured
MR0001 to MR0004 report a task that nobody awaits or a result that nobody reads, so they are compile errors that cannot be suppressed with `#pragma`, `<NoWarn>` or `.editorconfig`. Each rule has a form that says “on purpose” in the code, and a false report of these rules is a bug. See [Configuring the rules](Analyzers/README.md#configuring-the-rules).

## Names
### The namespace is `Maple.Results`, not `Maple`
A type `Maple.Result` cannot exist next to a namespace `Maple.Result.*` (CS0101), so the extension methods and every companion package would have had to move to names that say nothing about results (e.g., `Maple.AspNetCore`). `Maple.HttpClient` would hide the `HttpClient` type, and `Maple.Error` or `Maple.TemplatedMessage` would sit beside everything else published under `Maple.*`. The package ID and the assembly name stay `Maple.Result`.
