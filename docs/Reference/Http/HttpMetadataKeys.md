# HttpMetadataKeys Class
## Definition
Namespace: [Maple.Results.Http](namespace.md)<br>
Assembly: Maple.Result.dll<br>
Source: <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.5/src/Maple.Result/Http/HttpMetadataKeys.cs" target="_blank">HttpMetadataKeys.cs</a>

The [Metadata](../Error/Error_Metadata.md) keys that the packages which write and read problem details ([RFC 9457](https://datatracker.ietf.org/doc/html/rfc9457)) treat in a special way.

```csharp
public static class HttpMetadataKeys
```

Inheritance [Object](https://learn.microsoft.com/dotnet/api/system.object) → HttpMetadataKeys

## Remarks
`HttpStatusCode` and `HttpRequestError` describe an HTTP call of a client, and are set by the package that makes it (`Maple.Result.Extensions.HttpClient`). A writer of problem details leaves them out by default, as they describe the call of this service and not the response being written, and a reader never reads them from a body: read from another service, they would say that this call failed.

`TraceId` is the member that ASP.NET Core adds for the request it answers. A writer does not let a metadata entry replace its own value, and a reader keeps the value of the body, as the trace of the request in the other service.

The keys are **not reserved**: [WithMetadata(String, Object)](../Error/Error_WithMetadata.md) accepts them. The rules are about writing and reading problem details, not about the error; see [HTTP metadata keys](../../problem-details.md#http-metadata-keys).

## Fields
| Name | Value | Description |
| ---- | ----- | ----------- |
| <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.5/src/Maple.Result/Http/HttpMetadataKeys.cs#L40" target="_blank">HttpRequestError</a> | `"httpRequestError"` | The name of the [HttpRequestError](https://learn.microsoft.com/dotnet/api/system.net.http.httprequesterror) of an HTTP call that failed (a [String](https://learn.microsoft.com/dotnet/api/system.string), e.g., `ResponseEnded`). A writer leaves it out by default, and a reader never reads it from a body. |
| <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.5/src/Maple.Result/Http/HttpMetadataKeys.cs#L51" target="_blank">HttpStatusCode</a> | `"httpStatusCode"` | The status code of the response to an HTTP call (an [Int32](https://learn.microsoft.com/dotnet/api/system.int32), e.g., `404`), on an error mapped from that response. A writer leaves it out by default, as the status code of the response being written is the `status` member, and a reader never reads it from a body. |
| <a href="https://github.com/TomMaple/Maple.Result/blob/v3.0.0-rc.5/src/Maple.Result/Http/HttpMetadataKeys.cs#L61" target="_blank">TraceId</a> | `"traceId"` | The identifier of the trace of a request (a [String](https://learn.microsoft.com/dotnet/api/system.string)), the extension member that ASP.NET Core adds to the problem details of the request it answers. A writer does not let a metadata entry replace the value of the request it answers, and a reader keeps the value of the body. |

## Examples
Read the status code of the call that failed, on an error that `Maple.Result.Extensions.HttpClient` mapped from a response:

```csharp
using Maple.Results.Http;

if (error.TryGetMetadata<int>(HttpMetadataKeys.HttpStatusCode, out var statusCode))
{
    logger.LogWarning("The call failed with the status code {StatusCode}.", statusCode);
}
```

## See Also
* [Maple.Results.Http namespace](namespace.md)
* [ProblemDetailsMembers](ProblemDetailsMembers.md)
* [Metadata](../Error/Error_Metadata.md)
* [TryGetMetadata](../Error/Error_TryGetMetadata.md)
* [Problem Details Format](../../problem-details.md)
