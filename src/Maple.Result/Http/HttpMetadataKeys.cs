// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

namespace Maple.Results.Http;

/// <summary>
///     The <see cref="Error.Metadata" /> keys that the packages which write and read problem details (<i>RFC 9457</i>) treat in a special way.
/// </summary>
/// <remarks>
///     <para>
///         <see cref="HttpStatusCode" /> and <see cref="HttpRequestError" /> describe an HTTP call of a client, and are set by the package that
///         makes it. A writer of problem details leaves them out by default, as they describe the call of this service and not the response
///         being written, and a reader never reads them from a body: read from another service, they would say that this call failed.
///     </para>
///     <para>
///         <see cref="TraceId" /> is the member that ASP.NET Core adds for the request it answers. A writer does not let a metadata entry
///         replace its own value, and a reader keeps the value of the body, as the trace of the request in the other service.
///     </para>
///     <para>
///         The keys are not reserved: <see cref="Error.WithMetadata(string, object)" /> accepts them. The rules are described in
///         <see href="https://github.com/TomMaple/Maple.Result/blob/main/docs/problem-details.md#http-metadata-keys" />.
///     </para>
/// </remarks>
public static class HttpMetadataKeys
{
    /// <summary>
    ///     <c>httpRequestError</c>: the name of the <see cref="System.Net.Http.HttpRequestError" /> of an HTTP call that failed (a <see cref="string" />,
    ///     e.g., <c>ResponseEnded</c>).
    /// </summary>
    /// <remarks>
    ///     A writer of problem details leaves it out by default, and a reader never reads it from a body.
    /// </remarks>
    public const string HttpRequestError = "httpRequestError";

    /// <summary>
    ///     <c>httpStatusCode</c>: the status code of the response to an HTTP call (an <see cref="int" />, e.g., <c>404</c>), on an error mapped
    ///     from that response.
    /// </summary>
    /// <remarks>
    ///     A writer of problem details leaves it out by default, as the status code of the response being written is the <c>status</c> member
    ///     (<see cref="ProblemDetailsMembers.Status" />), and a reader never reads it from a body. Read it with <see cref="Error.TryGetMetadata{T}" />
    ///     and the type <see cref="int" />.
    /// </remarks>
    public const string HttpStatusCode = "httpStatusCode";

    /// <summary>
    ///     <c>traceId</c>: the identifier of the trace of a request (a <see cref="string" />), the extension member that ASP.NET Core adds to the
    ///     problem details of the request it answers.
    /// </summary>
    /// <remarks>
    ///     It is not a key of this library but a member of the host. A writer does not let a metadata entry replace the value of the request it
    ///     answers, and a reader keeps the value of the body as a metadata entry: the trace of the request in the service that wrote it.
    /// </remarks>
    public const string TraceId = "traceId";
}
