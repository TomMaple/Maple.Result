# Errors

How to create an `Error`: its categories and properties, the type and instance URIs, the extension items (error details for validation, metadata and types of your own), the `ErrorBuilder` and localized messages. An `Error` follows [RFC 9457: Problem Details for HTTP APIs](https://datatracker.ietf.org/doc/html/rfc9457); see [Problem details format](../problem-details.md) for how it is written and read as JSON.

## Contents
* [Creating an error](#creating-an-error)
* [Error categories](#error-categories)
* [Error properties](#error-properties)
* [Type URI](#type-uri)
* [Instance URI](#instance-uri)
* [Extension items](#extension-items)
  * [Error details (validation errors)](#error-details-validation-errors)
  * [Metadata](#metadata)
  * [Internal metadata](#internal-metadata)
  * [Defining an item](#defining-an-item)
* [ErrorBuilder](#errorbuilder)
* [Errors of other services](#errors-of-other-services)
* [Localization](#localization)

## Creating an error
Use the static method of the category (e.g., `Error.NotFound(…)`) to create an `Error`, and return it as a failed result:
```csharp
public Result UpdateUser(int userId, UpdateUserModel updateModel)
{
    // code to retrieve the User object
    if (user is null)
    {
        return Error.NotFound(
            ErrorUri.Tag("tag:example.com,2026:errors:example-app/accounts/not-found"),
            "Cannot update the account.");
    }

    // code to update the user
}
```
or
```csharp
var error = Error.Validation(
        ErrorUri.Tag("tag:example.com,2026:errors:example-app/signup/invalid-data"),
        "Invalid data to create a user.",
        "The user cannot be created because of missing or invalid data. Address the validation errors and try again.",
        ErrorUri.Locator("https://example.com/errors/7894375839"),
        new TemplatedMessage("errors.signup.validation"))
    .WithErrorDetail("/email", "Email is required.", "errors.signup.validation.email.required")
    .WithErrorDetail("/firstName", "At least 3 characters are required.", "errors.signup.validation.firstName.minLength", ("minLength", 3));
```

`Error` is immutable: the `With…()` methods return a copy.

> [!NOTE]
> Each `With…()` or `Without…()` call on an `Error` copies the error with what it holds so far (e.g., all its error details). That is fine for a value or two, as above. To assemble an error step by step, or to add values in a loop, use an [ErrorBuilder](#errorbuilder): it changes the values in place and builds the error once.

## Error categories
The error categories are based on the HTTP status codes—that’s why those have been included in the table. Mapping to HTTP responses is not part of this library, though, and can be done differently.

> [!NOTE]
> The status codes in the table are the **default** mapping of the `Maple.Result.Extensions.*` packages, which can be customized in both directions (category → status code and status code → category); see the [problem details format](../problem-details.md#category-and-status).

| Category | Description | Solution | Example error | Corresponding HTTP status code |
| -------- | ----------- | -------- | ------------- | ------------------------------ |
| **Conflict** | The operation failed due to the data or state conflict (such as a unique constraint violation). Refresh data and try again. | Refresh the data, then try again if applicable. May require repeating the whole process. | Details have been modified. Please refresh the page. | `409` (Conflict) |
| **Critical** | Unexpected, critical error. | Contact customer support. | Payment failed.&#xA;3rd party API is not available. | `500` (Internal Server Error) |
| **Failure** | An expected error that is not critical to the operation. Might be related to e.g., a business logic rules, or the data that passes the validation, but still incorrect. | Even if the data is correct, the operation is not. | Invalid file format.&#xA;Cannot delete the payment which processing has started. | `422` (Unprocessable Content) |
| **Limit Exceeded** | The request is valid and permitted, but a usage limit, quota or rate has been exhausted. Applies to business limits as well as throttling. Not for input-size checks (use **Validation**). | Wait and try again later, or raise the limit (e.g. upgrade the plan). | Too many requests—please try again in 30 seconds.&#xA;The monthly limit of 100 reports has been reached. | `429` (Too Many Requests) |
| **Not Found** | The resource was not found. | Invalid identifier. Try a different one. | Company with that name has not been found. | `404` (Not Found) |
| **Not Implemented** | The operation, feature or case is not implemented yet. | To be implemented in the future. | We don’t support debit cards yet. | `501` (Not Implemented) |
| **Permission Denied** | The authentication might be valid, but the identity does not have the required permissions. | Ask for permissions, or, a different user is required. | Action is not allowed for that user. | `403` (Forbidden) |
| **Timeout** | The operation timed out. | Heavy load. Try again later. | Server did not respond within 30 seconds. Try again later. | `504` (Gateway Timeout) when an upstream server or a dependency did not respond in time;&#xA;`408` (Request Timeout) when the client did not send the complete request in time |
| **Unavailable** | The service is not available (e.g. it is down or overloaded), but please try again later. Not for exhausted usage limits (use **Limit Exceeded**). | Some service is down. Please try again later. | Report is not available—please try again later. | `503` (Service Unavailable) |
| **Unauthenticated** | The authentication is either missing or invalid. | Log in. | User is not logged in. | `401` (Unauthorized) |
| **Validation** | User input data is invalid. | Update the data and try again. | Email is required. | `400` (Bad Request) |

See more: [ErrorCategory](../Reference/ErrorCategory.md)

## Error properties
| Property | Type | Description | Required | Example |
| -------- | ---- | ----------- | -------- | ------- |
| `Category` | `ErrorCategory` | A category of the error (one of predefined). | Yes | `ErrorCategory.Validation` |
| `TypeUri` | `ErrorUri` | A *URI* that identifies the type of the problem. When dereferenced, provides human-readable documentation about the problem. | Yes | `https://app.example.com/errors/user/invalid-email` |
| `Title` | `string` | A short, human-readable summary of the problem type. It stays the same for the same type of error. | Yes | The provided value is not a valid email. |
| `Detail` | `string` | The human-readable explanation specific to this occurrence of the problem. | No | Special character `/` is not allowed in the email address. |
| `DetailTemplated` | `TemplatedMessage` | A structure to generate a localized detail message. | No | `{ "templateId": "errors.signup.email.specialcharacters", "params": { "invalidCharacter": "/" }}` |
| `InstanceUri` | `ErrorUri?` | A *URI* that identifies the specific occurrence of the problem. | No | `https://api.example.com/errors/8783927589734857/details` |

See more: [Error](../Reference/Error/Error.md)

Everything else that an error carries, e.g., its error details and its metadata, is an [extension item](#extension-items).

## Type URI
It is the URI that identifies the type of the problem. Every error of this library has one: each factory method takes it. RFC 9457 (section 3.1.1) does not require the `type` member, and reads a missing one as `about:blank`. It can be:
* `about:blank` (`ErrorUri.None`) — the problem has no semantics beyond the HTTP status code; the title should then be the phrase of the status code (RFC 9457, section 4.2.1), e.g., `Error.NotFound(ErrorUri.None, HttpErrorTitles.NotFound)`,
* *URI Locator* (`ErrorUri.Locator(…)`) — dereferencing it SHOULD provide human-readable documentation for the problem type (use an absolute rather than a relative value) (e.g., `https://example.com/docs/errors/signup/validation/email-required`),
* *URI Tag* (`ErrorUri.Tag(…)`) — it is not dereferenceable and uniquely represents the type of the problem (e.g., `tag:example.com,2026:errors:example-app/signup/email-required`),
* *URN* (`ErrorUri.Urn(…)`) — a persistent, non-dereferenceable name of the type of the problem (e.g., `urn:example:errors:signup:email-required`),
* relative reference (`ErrorUri.Relative(…)`) — a full path resolved against the base URI of the response (e.g., `/errors/signup/email-required`); RFC 9457 recommends absolute URIs when possible.

An error with a title of its own (e.g., “The order has not been found.”) gets a type of its own. `HttpErrorTitles` (in the `Maple.Results.Http` namespace, so that using it is a choice) has the phrase of the [default status code](../problem-details.md#category-and-status) of each category, and `HttpErrorUris` a *URI Locator* of the section of that status code in RFC 9110 (RFC 6585 for 429), for a type that has no semantics of its own but can be dereferenced: `Error.NotFound(HttpErrorUris.NotFound, HttpErrorTitles.NotFound)`.

When the kind is not known in advance (e.g., a type URI read from another service), `ErrorUri.Parse(…)` and `ErrorUri.TryParse(…)` detect it from the value and apply the same validation. A URI with any other scheme (e.g., `mailto:`, which RFC 9457 allows) becomes `ErrorUri.Other(…)`.

The error keeps the `ErrorUri` it was created with, so define each type once and compare an error with it; the text of the URI is its `Value`:

```csharp
public static class OrderErrors
{
    public static readonly ErrorUri NotFoundType = ErrorUri.Tag("tag:example.com,2026:errors:shop/orders/not-found");
}

if (error.TypeUri == OrderErrors.NotFoundType)
{
    logger.LogWarning("Order not found ({Type})", error.TypeUri.Value);
}
```

### Naming a URI Tag
A *URI Tag* ([RFC 4151](https://datatracker.ietf.org/doc/html/rfc4151)) is `tag:<authority>,<date>:<specific>`. The authority and the date make it unique; RFC 4151 leaves the specific part to you, and `ErrorUri.Tag(…)` checks only the syntax. This is the suggested form, which the `Maple.Result.*` packages use for their own types (see the [design decision](../design-decisions.md#the-error-types-of-the-packages-are-uri-tags-of-one-scheme)):

```
tag:<authority>,<date>:errors:<application>/<aggregate>/<error-type>
```

| Part | Rule | Example |
| ---- | ---- | ------- |
| `<authority>` | A domain name (or an email address) that you control, in lower case. | `example.com` |
| `<date>` | A date on which you controlled it: a year (it stands for January 1), a year and a month, or a full date. It is not a version: choose it once and keep it for every type. | `2026` |
| `errors` | The namespace of the error types, so that the same authority can name other things. | |
| `<application>` | The application, service or library that defines the type. | `shop` |
| `<aggregate>` | The area of the application that the type belongs to. Always present, so that every type has the same depth; use e.g. `common` for a type that belongs to no area. | `orders` |
| `<error-type>` | The name of the type. | `not-found` |

```csharp
public static class OrderErrors
{
    public static readonly ErrorUri NotFoundType = ErrorUri.Tag("tag:example.com,2026:errors:shop/orders/not-found");
    public static readonly ErrorUri LockedType = ErrorUri.Tag("tag:example.com,2026:errors:shop/orders/locked");
}

public static class CommonErrors
{
    public static readonly ErrorUri TimeoutType = ErrorUri.Tag("tag:example.com,2026:errors:shop/common/timeout");
}
```

* Use lower case and kebab-case: *URI Tags* are compared character by character, so `orders/notFound` and `orders/notfound` are two types.
* A type is a contract with the clients that compare it: never rename or reuse one. For a new meaning, add a new type.
* Use a domain of your own; `example.com` and `example.org` are reserved for documentation.

It is a suggestion, not a rule. Other projects name their *URI Tags* differently:

| Project | Example | Form |
| ------- | ------- | ---- |
| [RFC 9457](https://datatracker.ietf.org/doc/html/rfc9457#section-3.1.1) | `tag:example@example.org,2021-09-17:OutOfLuck` | An email address as the authority, a full date, a name in *PascalCase*. |
| [Oracle REST Data Services](https://github.com/oracle/vecdb-python-sdk/blob/main/tests/services/test_ords_exceptions.py) | `tag:oracle.com,2020:error/NotFound` | The namespace `error`, a name in *PascalCase*. |
| [SBB journey-service](https://github.com/SchweizerischeBundesbahnen/journey-service/blob/master/Problem-Manual.md) | `tag:journey@sbb.ch,2025:Problem:type:BAD_REQUEST_PARAM_TRIP_BAD_ORIGIN_DESTINATION_VIA_SAME` | An email address as the authority, the namespace `Problem:type`, an error code in upper case. |
| [Kartverket](https://github.com/kartverket/altinn-pdp/blob/main/docs/adr/2026-10-22-answer-errors-as-problem-details.md) | `tag:kartverket.no,2026:validation-error` | The name only, without a namespace, shared by several services. |
| [Agama](https://github.com/agama-project/agama-project.github.io/blob/main/static/openapi/nightly/openapi.yaml) (openSUSE) | `tag:agama.opensuse.org,2026:problems/schema-validation-failed` | The namespace `problems`, as RFC 9457 calls it a problem type. |
| [Coding Militia](https://github.com/CodingMilitia/Blog/blob/main/content/posts/2025-07-15-adopting-problem-details-for-http-apis.md) | `tag:example.com,2025:problems:sample-api/orders/order-no-longer-cancellable` | The namespace `problems`, then the service, the aggregate and the name. |
| [reqtide](https://github.com/ehsanenaloo/reqtide/blob/main/src/Error/Problem.php) | `tag:enaloo.com,2026:reqtide:problem:<code>` | The library first, then the namespace `problem` and an error code. |

See more: [ErrorUri](../Reference/ErrorUri/ErrorUri.md)

## Instance URI
It is an optional URI that identifies the specific occurrence of the problem. It can be:
* *URI Locator* (`ErrorUri.Locator(…)`) — dereferencing it SHOULD provide the problem details object or information about the problem occurrence in other formats (e.g., `https://example.com/api/errors/982384293852/details`),
* *URI Tag* (`ErrorUri.Tag(…)`) — a unique identifier for the problem occurrence which may be meaningful to the server but is opaque to the client (e.g., `tag:example.com,2026:errors:func-sgn-api/logs/20260221.db382751-81b8-40da-8302-0a07dd16a5de`),
* *URN* (`ErrorUri.Urn(…)`) — e.g., `urn:uuid:6e8bc430-9c3a-11d9-9669-0800200c9a66`,
* relative reference (`ErrorUri.Relative(…)`) — a full path resolved against the base URI of the response (e.g., `/account/12345/msgs/abc`, as in RFC 9457).

`about:blank` (`ErrorUri.None`) is not allowed as an instance; pass `null` when there is no instance.

## Extension items
Besides the properties above, an error holds *extension items*: objects of types of their own, at most one of each type. The library has three, and a package or an application can [define its own](#defining-an-item):

| Item | Holds | In a response | Read with | Changed with |
| ---- | ----- | ------------- | --------- | ------------ |
| [`ErrorDetails`](#error-details-validation-errors) | A list of error details, e.g., one per invalid field. | Yes, as `errors` | `GetErrorDetails()` | `WithErrorDetail()`, `WithoutErrorDetails()` |
| [`Metadata`](#metadata) | Values by their keys, for the clients. | Yes, each value as a member of its own | `GetMetadata()`, `TryGetMetadata<T>()` | `WithMetadata()`, `TryAddMetadata()`, `WithoutMetadata()` |
| [`InternalMetadata`](#internal-metadata) | Values by their keys, for the code and the logs of the service. | **No** | `GetInternalMetadata()`, `TryGetInternalMetadata<T>()` | `WithInternalMetadata()`, `TryAddInternalMetadata()`, `WithoutInternalMetadata()` |

The methods that read all the values return an empty collection when the error has none.

An item of any type is added, read and removed by its type:
```csharp
error = error.With(new QuotaDetails(Limit: 100, Remaining: 0));  // replaces an item of the same type

if (error.TryGet<QuotaDetails>(out var quota))
{
    logger.LogInformation("{Remaining} of {Limit} left", quota.Remaining, quota.Limit);
}

var hasQuota = error.Has<QuotaDetails>();
error = error.Without<QuotaDetails>();
```

`With()` and `Without()` return a copy of the error. An [ErrorBuilder](#errorbuilder) has `Set()`, `TryAdd()`, `Remove()` and `Update()`, which change the builder in place.

An item of an error that was read from a response may only be in its raw members (`error.Extensions.RawMembers`) until the code asks for it. Removing or replacing an item, or a metadata value, removes the raw member with its name too, so the old value is in neither the error nor its log (e.g., `error.WithMetadata("orderId", "***")` masks it).

See more: [Error.Extensions](../Reference/Error/Error_Extensions.md), [ErrorExtensionCollection](../Reference/ErrorExtensionCollection/ErrorExtensionCollection.md), [Extension items in the problem details format](../problem-details.md#extension-items-extension-members)

### Error details (validation errors)
An error can carry several error details, e.g., one per invalid field of a form. Add them with an `ErrorBuilder`:
```csharp
var builder = ErrorBuilder.Validation(
    ErrorUri.Tag("tag:example.com,2026:errors:example-app/signup/invalid-data"),
    "Invalid data to create a user.");

if (string.IsNullOrWhiteSpace(userInput.email))
{
    builder.AddErrorDetail(
        "/email",
        "The email is required.",
        "errors.user.input.email.required");
}
else if (userInput.email.Length < 8)
{
    builder.AddErrorDetail(
        "/email",
        "The email must be at least 8 characters long.",
        "errors.user.input.email.minLength",
        ("minLength", 8));
}

var error = builder.Build();
```

where the parameters are:

| Parameter | Type | Description | Required | Example |
| --------- | ---- | ----------- | -------- | ------- |
| `propertyPointer` | `string` | JSON Pointer to the input data. | no | `/firstName` |
| `detail` | `string` | A human-readable explanation of this error detail. | yes | `Minimum 5 characters are required.` |
| `detailTemplateId` | `string` | A message template ID. | no | `errors.signup.validation.firstName.minLength` |
| `detailParameters` | `(string, object?)[]` | The parameters for the message template; names must be unique and must not differ only in case (e.g., `Min` and `min`), and values require `detailTemplateId`. | no | `("minLength", 5)` |

To add a single detail to an existing error, use `error.WithErrorDetail(…)`, which returns a copy; to add several, e.g., one for each invalid property, use `AddErrorDetail(…)` of an [ErrorBuilder](#errorbuilder), which does not copy the error for each one. To remove all details, e.g., from an error read from another service before it is passed on, use `error.WithoutErrorDetails()`, which returns a copy too, or `WithoutErrorDetails()` of an `ErrorBuilder`.

The `propertyPointer` is a JSON Pointer. For a name taken from the input (a dictionary key, a form field), build it with `ErrorDetail.Pointer("items", 0, name)`: it escapes `~` and `/` in the names, so the pointer is always valid. A path collected while walking the input is passed as it is (a `List<object>` or a `List<string>`), or spread into a collection expression (`ErrorDetail.Pointer(["items", .. indexes])`); the analyzer reports a collection passed as one segment ([MR0007](../Analyzers/MR0007.md)).

See more: [ErrorDetail](../Reference/ErrorDetail/ErrorDetail.md)

### Metadata
The metadata of an error holds machine-readable, response-level values—the *extension members* of [RFC 9457](https://datatracker.ietf.org/doc/html/rfc9457#section-3.2)—that a client can read instead of parsing the `Detail` text. The library does not define any well-known keys.

```csharp
var error = Error.LimitExceeded(
        ErrorUri.Tag("tag:example.com,2026:errors:api/reports/limit-exceeded"),
        "Cannot generate the report.",
        "The monthly limit of 100 reports has been reached.")
    .WithMetadata("limit", 100)
    .WithMetadata("resetAt", new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero));

// Reads the number as the type that is asked for, if it holds it.
if (error.TryGetMetadata<int>("limit", out var limit))
{
    // ...
}
```

* `WithMetadata()` and `WithoutMetadata()` return a **copy**; the original error is not modified. Each call copies the error and its metadata, so add several values in one call, `WithMetadata(("limit", 100), ("remaining", 0))`, or with an [ErrorBuilder](#errorbuilder).
* `TryAddMetadata()` of an [ErrorBuilder](#errorbuilder) adds a **default**: `builder.TryAddMetadata("limit", 100)` returns `false` and changes nothing if the metadata has the key, also when the value is one of a response.
* `WithoutMetadata()` without a key also removes every raw member of an error that was read from a response, as its metadata is read from all of them, and so the error details and the other items that are only read from there. To keep those, remove the values by their keys, `WithoutMetadata("orderId")`.
* A value of **any type** is stored as it is, and `TryGetMetadata<T>()` returns it as its own type (e.g., an object of a type of the application). A response carries the values of these types: a text, a boolean, a number, a date, a time, a `TimeSpan`, a `Guid`, an enum (as the JSON options of the host say), and a list or a dictionary with text keys of them (e.g., `new[] { 1, 2 }`). A value of another type (e.g., a `Uri` or a type of the application) is written when its type is [registered](#values-of-your-own-types); otherwise it stays in the service and is left out of the response. See the [problem details format](../problem-details.md#metadata).
* **No key is rejected** (only `null` throws), so that adding a value never throws while a failure is handled. A package that writes a response leaves out a value whose key the response cannot have: the name of a member of the format (`type`, `title`, `status`, `detail`, `instance`, `errors` or `detailTemplated`, in any case), or a key that is empty or starts or ends with white space. The analyzer reports such a key where it is a constant ([MR0008](../Analyzers/MR0008.md)). Each other value becomes a top-level member of the problem details object; see the [problem details format](../problem-details.md#metadata).
* Keys are compared ignoring case: a key that differs only in case from an existing key (e.g., `retryAfter` next to `RetryAfter`) replaces the value, with the spelling of the call, and lookups (`TryGetMetadata<T>()`, `GetMetadata()["retryafter"]`) find a key in any case.
* Keys should start with a letter, use letters, digits and `_`, and be at least 3 characters long (RFC 9457 recommendation, not enforced).
* `TryGetMetadata<T>()` returns a value of the type that is asked for as it is. Otherwise it reads a number as any numeric type that holds it (a stored `int` is read as a `long`, but `300` not as a `byte`), and a text also as the type whose format it has (e.g., a `DateTimeOffset` or a `Guid`). It is the same for an error that was read from a response, where a number is a `long` and a date is its text. A number is not read as a text. An enum is read from its name, in any case, and from its number.
* Between .NET services (e.g., an error in a queue message, written by a serializer package), the values keep their types: an `int` comes back as an `int` and a `DateOnly` as a `DateOnly`. A list comes back as a read-only list, and a dictionary as a read-only dictionary. An enum is written by its name, and a value whose type the reading service does not know is an `UnresolvedMetadataValue`, which it writes back unchanged.
* Two errors are equal when their metadata values are equal by `Equals()`; lists and dictionaries are compared by their content. The same number of another type is another value: `100` is not equal to `100L`.

#### Values of your own types
A `MetadataTypeRegistry` names the types of your application whose values are written, to a response and for another .NET service, and read back:

```csharp
var registry = new MetadataTypeRegistry()
    .Register<Money>()                              // a type with IParsable<T> and IFormattable
    .Register(AppJsonContext.Default.Plan)          // a type that is written as JSON
    .Register<Uri>(uri => uri.OriginalString, text => new Uri(text));
```

The packages that serialize errors and write responses take the registry in their options. In a project that registers types, the analyzer reports a value of any other type that is not written ([MR0009](../Analyzers/MR0009.md)). Inside one service, no registration is needed: `TryGetMetadata<Money>()` returns the value that was added.

See more: [MetadataTypeRegistry](../Reference/MetadataTypeRegistry/MetadataTypeRegistry.md), [MetadataExtensions](../Reference/MetadataExtensions/MetadataExtensions.md), [Metadata in the problem details format](../problem-details.md#metadata)

### Internal metadata
A value that must stay inside the service (e.g., the status code of an upstream call, for the logs) goes to the **internal metadata**, which no response carries:

```csharp
error = error.WithInternalMetadata("upstreamStatus", 502);

if (error.TryGetInternalMetadata<int>("upstreamStatus", out var upstreamStatus))
{
    // ...
}
```

Its keys and values follow the same rules as those of the [metadata](#metadata), except those about a response. It is still part of the error that a serializer package writes for another .NET service, so it is not a place for secrets.

See more: [InternalMetadataExtensions](../Reference/InternalMetadataExtensions/InternalMetadataExtensions.md)

### Defining an item
Metadata is enough for a value or two. Define an item when the values belong together, or when several places read them: the code then reads an object of a known type, without keys and conversions.

The interface that the type implements decides who sees the item:

| Interface | Item | Written to a response |
| --------- | ---- | --------------------- |
| `IErrorExtension<TSelf>` | internal | never |
| `IPublicErrorExtension<TSelf>` | public | one member: the name that the item suggests, with its value |

An item is a class, best a sealed record with read-only members: it must not change once it is part of an error.

#### An internal item
An internal item writes itself as a text, in any format, and reads itself back from it. The text is what another .NET service gets, and two items are equal when their texts are equal:

```csharp
public sealed record UpstreamCall(string Service, int StatusCode) : IErrorExtension<UpstreamCall>
{
    public static bool TryRead(string? value, [NotNullWhen(true)] out UpstreamCall? item)
    {
        item = null;
        var parts = value?.Split(';', 2);
        if (parts is not [var code, var service]
            || !int.TryParse(code, NumberStyles.None, CultureInfo.InvariantCulture, out var statusCode))
            return false;

        item = new UpstreamCall(service, statusCode);

        return true;
    }

    public string Write()
    {
        return string.Create(CultureInfo.InvariantCulture, $"{StatusCode};{Service}");
    }
}
```

#### A public item
A public item also has a name (`MemberName`) and a value for the response (`GetValue()`), and reads itself back from that value (`TryReadValue()`). This one writes both its text and its value as JSON. The type information comes from a source-generated context, so the item works in a trimmed and in a Native AOT application:

```csharp
public sealed record QuotaDetails(int Limit, int Remaining) : IPublicErrorExtension<QuotaDetails>
{
    public static string MemberName => "quota";

    public object? GetValue()
    {
        return JsonSerializer.SerializeToElement(this, AppJsonContext.Default.QuotaDetails);
    }

    public static bool TryRead(string? value, [NotNullWhen(true)] out QuotaDetails? item)
    {
        item = null;
        if (string.IsNullOrWhiteSpace(value))
            return false;

        try
        {
            item = JsonSerializer.Deserialize(value, AppJsonContext.Default.QuotaDetails);
        }
        catch (JsonException)
        {
            // Not the JSON of the item: reading does not throw.
        }

        return item is not null;
    }

    public static bool TryReadValue(object? value, [NotNullWhen(true)] out QuotaDetails? item)
    {
        item = null;
        if (value is not JsonElement element)
            return false;

        try
        {
            item = element.Deserialize(AppJsonContext.Default.QuotaDetails);
        }
        catch (JsonException)
        {
            // Not the JSON of the item: reading does not throw.
        }

        return item is not null;
    }

    public string Write()
    {
        return JsonSerializer.Serialize(this, AppJsonContext.Default.QuotaDetails);
    }
}

[JsonSerializable(typeof(QuotaDetails))]
internal sealed partial class AppJsonContext : JsonSerializerContext;
```

A response with this item has the member `"quota": { "Limit": 100, "Remaining": 0 }`.

* **Reading does not throw:** `TryRead()` and `TryReadValue()` return `false` for a value that they cannot read, e.g., one that another version of the type wrote. The error keeps such a value as it is.
* **`GetValue()` returns a plain value:** `null`, a boolean, a text, a number, a read-only list or a read-only dictionary with text keys of such values, or a `JsonElement`.
* **The member name is a contract with the clients,** so do not rename it. Between .NET services, an item is found by the full name of its type: after the type is renamed or moved to another namespace, an item that was written before is not found.

See more: [IErrorExtension&lt;TSelf&gt;](../Reference/IErrorExtensionT/IErrorExtensionT.md), [IPublicErrorExtension&lt;TSelf&gt;](../Reference/IPublicErrorExtensionT/IPublicErrorExtensionT.md), [the design decisions](../design-decisions.md#typed-extension-items-not-a-bag-of-values)

## ErrorBuilder
`Error` is immutable. Use an `ErrorBuilder` to assemble an error step by step, and `Build()` to get it:
```csharp
var error = ErrorBuilder.LimitExceeded(
        ErrorUri.Tag("tag:example.com,2026:errors:api/reports/limit-exceeded"),
        "Cannot generate the report.")
    .WithDetail("The monthly limit of 100 reports has been reached.")
    .WithMetadata("limit", 100)
    .Build();
```

To change an existing error, use `ToBuilder()`:
```csharp
var publicError = error.ToBuilder()
    .WithTitle("The report cannot be generated.")
    .WithoutMetadata()
    .Build();
```

* Create a builder with `new ErrorBuilder(category, typeUri, title)`, a static method per category (e.g., `ErrorBuilder.Validation(…)`), or `error.ToBuilder()`.
* The builder changes its values in place: adding many values (e.g., an error detail for each invalid property) costs one copy, at `Build()`, while each `With…()` call on an `Error` copies the error.
* Every argument is validated when it is passed, so `Build()` never throws. `Build()` takes a snapshot; the builder stays usable.
* The builder is not thread-safe.

See more: [ErrorBuilder](../Reference/ErrorBuilder/ErrorBuilder.md)

## Errors of other services
An error that was read from a response of another service (e.g., with [Maple.Result.Extensions.HttpClient](https://github.com/TomMaple/Maple.Result.Extensions.HttpClient)) can hold texts that this service wrote: the title, the detail, the error details, the parameters of a template and the metadata. The library checks the form of an error (e.g., its *URI*s and pointers), but it does not change or escape a text, as it cannot know where the text will be shown.

**In a log:** a text can have line breaks and other control characters, and `error.ToString()` writes them as they are. In a log of plain text, a line break can make one entry look like two, the second one with any content ([CWE-117](https://cwe.mitre.org/data/definitions/117.html)). Use a log format that escapes the values (e.g., JSON), or log only what cannot have a line break, such as the category and the type *URI*:
```csharp
logger.LogWarning("The report service failed: {Category} ({Type})", error.Category, error.TypeUri.Value);
```

**In a response to your own clients:** an error that you return as it is passes on what the other service wrote, also what was meant only for you (e.g., the name of a host, or a stack trace in a member of its own). Its metadata is public too: `GetMetadata()` returns every raw member. Return an error of your own, and keep what your logs need in the [internal metadata](#internal-metadata):
```csharp
var publicError = Error.Unavailable(
        ErrorUri.Tag("tag:example.com,2026:errors:api/reports/generation-unavailable"),
        "The report cannot be generated.")
    .WithInternalMetadata(("upstreamType", error.TypeUri.Value), ("upstreamTitle", error.Title));
```

To pass on most of an error, remove the values that your clients should not see, e.g., `error.WithoutMetadata("host")`.

**On a page:** encode a text for the place where it is shown, as any input. A type or an instance can have any scheme, also `javascript:`, so check the scheme before you show it as a link (see [Reading problem details](../problem-details.md#reading-problem-details)).

## Localization
An error carries a message template ID and parameters next to the message, so a client can generate the message in its own language:
```csharp
var error = Error.PermissionDenied(
    ErrorUri.Tag("tag:example.com,2026:errors:example-app/contacts/delete-permission-missing"),
    "User is not authorized to delete a contact.",
    "The ‘contact_delete’ permission is required to delete a contact.",
    detailTemplated: new TemplatedMessage("errors.contact.delete.unauthorized", ("requiredPermission", "contact_delete")));
```

It uses:
* a template with ID: `errors.contact.delete.unauthorized`
* and parameters:
  * `requiredPermission`: `contact_delete`

The factory methods take the template as one [TemplatedMessage](../Reference/TemplatedMessage/TemplatedMessage.md) (`detailTemplated`), so a template ID cannot be passed where the detail goes. The parameters can be given inline, as an array or as a dictionary, and the constructor validates them. An error detail takes the template ID and the parameters directly: `WithErrorDetail("/email", "Email is required.", "errors.signup.validation.email.required")`.

|   | en\_ca | fr\_ca | es | zh\_cn |
| - | ------ | ------ | -- | ------ |
| Template | `The ‘{requiredPermission}’ permission is required to delete a contact.` | `L’autorisation «{requiredPermission}» est requise pour supprimer un contact.` | `Se requiere el permiso «{requiredPermission}» para eliminar un contacto.` | `删除联系人需要“{requiredPermission}”权限。` |
| Localized message | `The ‘contact_delete’ permission is required to delete a contact.` | `L’autorisation «contact_delete» est requise pour supprimer un contact.` | `Se requiere el permiso «contact_delete» para eliminar un contacto.` | `删除联系人需要“contact_delete”权限。` |

See more: [TemplatedMessage](../Reference/TemplatedMessage/TemplatedMessage.md)
