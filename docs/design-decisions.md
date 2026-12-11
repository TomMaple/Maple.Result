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
`Error` is the only error type: there is no custom error type parameter (`Result<T, TError>`) and no base class to derive from. The error is the contract with the clients: every error has a category, a type *URI* and a title, and it can be written as a problem details response and read back by another service. Data of your own goes into the [metadata](guides/errors.md#metadata).

### No exception inside an error
An error is meant to be read by clients, so it carries neither an exception nor its message, which can reveal the internals of a service. `Result.Try()` and `Result.TryAsync()` take a required mapper from the exception to the error (see [Turning exceptions into results](guides/chaining.md#turning-exceptions-into-results)); the mapper can copy what is safe to show, e.g., the type of the exception, into the metadata. Log the exception where it is caught.

### No new `ErrorCategory`
The eleven categories cover every HTTP status code: each code is written or read as one of them (see [Category and status](problem-details.md#category-and-status)). The values are stored and serialized, so they are never renumbered, and the members are declared in the order of their status codes, not of their values. A finer distinction belongs in the type *URI* of the error.

### No maximum length in `ErrorUri`
The *URI* patterns run in linear time (`RegexOptions.NonBacktracking`, about 1.5 ms per megabyte, also for input that is rejected), so a long input cannot stall the parser. A limit would be arbitrary, it would reject long but valid `data:` *URI*s that `ErrorUri.Other()` accepts, and the size of what is read is limited by the transport. Adding a limit later would be a breaking change.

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
