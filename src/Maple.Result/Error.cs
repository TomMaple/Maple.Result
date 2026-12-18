// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Helpers;
using Maple.Results.Http;
using Maple.Results.Validators;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace Maple.Results;

/// <summary>
///     The error with details.
/// </summary>
/// <remarks>
///     <para>
///         Based on the <i>RFC 9457</i>; for more information, see: <see href="https://datatracker.ietf.org/doc/html/rfc9457" />.
///     </para>
///     <para>
///         The record is immutable. Create it with one of the factory methods
///         (e.g., <see cref="Validation(ErrorUri, string, string?, ErrorUri?, TemplatedMessage?)" />) or
///         with an <see cref="ErrorBuilder" />.
///         Methods such as <see cref="WithErrorDetail(ErrorDetail)" /> and <see cref="WithMetadata(string, object?)" />
///         return a changed copy; to change several members at once, use <see cref="ToBuilder" /> and <see cref="ErrorBuilder.Build" />.
///     </para>
/// </remarks>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public sealed record Error
{
    #region consts

    internal static readonly ReadOnlyCollection<ErrorDetail> EmptyErrorDetails = new([]);

    internal static readonly ImmutableStringDictionary EmptyMetadata = new(new Dictionary<string, object?>(ImmutableStringDictionary.KeyComparer));

    #endregion

    #region constructors

    /// <summary>
    ///     Initializes a new instance of the <see cref="Error" /> record with all its members.
    /// </summary>
    /// <remarks>
    ///     The arguments are trusted: they are validated by the <see cref="ErrorBuilder" />, which is the only caller,
    ///     and the collections are read-only instances that are never modified.
    /// </remarks>
    internal Error(ErrorCategory category, ErrorUri typeUri, string title, string? detail,
        TemplatedMessage? detailTemplated, ErrorUri? instanceUri, ReadOnlyCollection<ErrorDetail> errorDetails,
        ImmutableStringDictionary metadata, ErrorExtensionCollection extensions)
    {
        Category = category;
        TypeUri = typeUri;
        Title = title;
        Detail = detail;
        DetailTemplated = detailTemplated;
        InstanceUri = instanceUri;
        ErrorDetailsCollection = errorDetails;
        MetadataDictionary = metadata;
        Extensions = extensions;
    }

    #endregion

    /// <summary>
    ///     The category of the error
    /// </summary>
    public ErrorCategory Category { get; }

    /// <summary>
    ///     The <i>URI</i> reference that identifies the problem type; its text is <see cref="ErrorUri.Value" />.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         Every error of this library has a type: each factory method takes one. <i>RFC 9457</i> (section 3.1.1) does not require the
    ///         <c>type</c> member; a missing one is read as <c>about:blank</c>.
    ///     </para>
    ///     The value of this attribute can be:
    ///     <list type="bullet">
    ///         <item>
    ///             <term>about:blank</term>
    ///             <description>
    ///                 (<see cref="ErrorUri.None" />) when the type is not specified; the title should then be the phrase of the HTTP status
    ///                 code (<see cref="HttpErrorTitles" />, <i>RFC 9457</i>, section 4.2.1),
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <term>URI Locator</term>
    ///             <description>
    ///                 dereferencing it SHOULD provide human-readable documentation for the problem type;
    ///                 however, consumers SHOULD NOT automatically dereference the type <i>URI</i>, unless they do so when providing information to developers
    ///                 (e.g., when a debugging tool is in use);
    ///                 it is recommended to use absolute rather than relative <i>URI</i>s to avoid confusion and malfunctions;
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <term>URI Tag</term>
    ///             <description>
    ///                 it is not dereferenceable and uniquely represents the different types of problems; for more information about <i>URI Tags</i>,
    ///                 see: <see href="https://datatracker.ietf.org/doc/html/rfc4151" />.
    ///             </description>
    ///         </item>
    ///     </list>
    ///     Using a <i>URI</i> to have a unique ID is not recommended especially from the point of view of integration and use of tools for which
    ///     providing further information at the Developer Experience level is a fundamental objective.
    ///     <para>
    ///         To check the type of an error, compare it with the <see cref="ErrorUri" /> that defines it
    ///         (e.g., <c>error.TypeUri == OrderErrors.NotFoundType</c>); a pattern compares its text
    ///         (e.g., <c>error.TypeUri.Value is "tag:example.com,2026:errors:shop/orders/not-found"</c>).
    ///     </para>
    ///     <para>
    ///         The scheme is not restricted: a value read from another service can be, e.g., <c>javascript:</c> or <c>file:</c>
    ///         (<see cref="ErrorUri.Other" />). Treat it as untrusted: a consumer that shows it as a link (e.g., in HTML) or opens it has to
    ///         check the scheme first, e.g., allow only <c>http</c> and <c>https</c>.
    ///     </para>
    /// </remarks>
    public ErrorUri TypeUri { get; }

    /// <summary>
    ///     The short, human-readable summary of the problem type (never <see langword="null" />, empty or whitespace-only).
    /// </summary>
    /// <remarks>
    ///     It SHOULD NOT change from occurrence to occurrence of the problem, except for localization.
    ///     The “title” string is advisory and is included only for users who are unaware of and cannot discover the semantics of the type <i>URI</i>
    ///     (e.g., during offline log analysis).
    /// </remarks>
    public string Title { get; }

    /// <summary>
    ///     The human-readable explanation specific to this occurrence of the problem.
    /// </summary>
    /// <remarks>
    ///     The “detail” string, if present, ought to focus on helping the client correct the problem, rather than giving debugging information.
    ///     Consumers SHOULD NOT parse the “detail” member for information; extensions are more suitable and less error-prone ways to obtain such information.
    ///     It is <see langword="null" /> or a text with content, never empty or whitespace-only (a rule of this library, not of <i>RFC 9457</i>).
    /// </remarks>
    public string? Detail { get; }

    /// <summary>
    ///     The templated explanation specific to this occurrence of the problem.
    /// </summary>
    /// <remarks>
    ///     This property contains the message template identifier and the optional collection of parameters (names and values)
    ///     that might be required to generate a localized message.
    /// </remarks>
    public TemplatedMessage? DetailTemplated { get; }

    /// <summary>
    ///     The <i>URI</i> reference that identifies the specific occurrence of the problem, or <see langword="null" /> when there is none;
    ///     its text is <see cref="ErrorUri.Value" />.
    /// </summary>
    /// <remarks>
    ///     The value of this attribute can be:
    ///     <list type="bullet">
    ///         <item>
    ///             <term>URI Locator</term>
    ///             <description>
    ///                 dereferencing it SHOULD provide the problem details object or information about the problem occurrence in other formats
    ///                 through use of proactive content negotiation;
    ///                 it is recommended to use absolute rather than relative <i>URI</i>s to avoid confusion and malfunctions;
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <term>URI Tag</term>
    ///             <description>
    ///                 it serves as a unique identifier for the problem occurrence which may be meaningful to the server but is opaque to the client;
    ///                 for more information about <i>URI Tags</i>, see: <see href="https://datatracker.ietf.org/doc/html/rfc4151" />.
    ///             </description>
    ///         </item>
    ///     </list>
    ///     <para>
    ///         The scheme is not restricted: a value read from another service can be, e.g., <c>javascript:</c> or <c>file:</c>
    ///         (<see cref="ErrorUri.Other" />). Treat it as untrusted: a consumer that shows it as a link (e.g., in HTML) or opens it has to
    ///         check the scheme first, e.g., allow only <c>http</c> and <c>https</c>.
    ///     </para>
    /// </remarks>
    public ErrorUri? InstanceUri { get; }

    /// <summary>
    ///     The collection of individual error occurrences found, with details and a pointer to the location of each (if applicable);
    ///     never <see langword="null" />, empty by default.
    /// </summary>
    /// <remarks>
    ///     The collection is read-only and cannot be modified, also through a cast. Use <see cref="WithErrorDetail(ErrorDetail)" /> to obtain a copy with
    ///     an added occurrence, <see cref="WithoutErrorDetails" /> to obtain a copy without any, or <see cref="ErrorBuilder.AddErrorDetail(ErrorDetail)" />
    ///     to add several.
    /// </remarks>
    public IReadOnlyList<ErrorDetail> ErrorDetails => ErrorDetailsCollection;

    internal ReadOnlyCollection<ErrorDetail> ErrorDetailsCollection { get; }

    /// <summary>
    ///     The additional, machine-readable members of the problem (never <see langword="null" />; empty by default).
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         It corresponds to the <i>extension members</i> of <i>RFC 9457</i> (section 3.2): response-level values that consumers can read instead of
    ///         parsing <see cref="Detail" /> (e.g., a retry delay). The library does not define any well-known keys.
    ///     </para>
    ///     <para>
    ///         Keys are compared ignoring case, in lookups too (e.g., <c>Metadata["retryafter"]</c> finds <c>retryAfter</c>), and the stored
    ///         spelling of a key is the one that is enumerated and serialized. A key is not empty and does not start or end with white space
    ///         (white space inside is allowed); this is a rule of this library. Keys should start with a letter, consist of letters, digits and <c>_</c>,
    ///         and be at least 3 characters long (<i>RFC 9457</i>, section 4); this is a recommendation and is not enforced.
    ///         Keys must not match the top-level members of the problem details format (<see cref="ProblemDetailsMembers" />, case-insensitively):
    ///         <c>type</c>, <c>title</c>, <c>status</c>, <c>detail</c>, <c>instance</c>, <c>errors</c> and <c>detailTemplated</c>;
    ///         <see cref="WithMetadata(string, object?)" /> and <see cref="ErrorBuilder.WithMetadata(string, object?)" /> reject them.
    ///         A key that differs only in case from an existing key (e.g., <c>retryAfter</c> next to <c>RetryAfter</c>) would be the same member of
    ///         a problem details object, so it replaces the entry, with the spelling of the last call; define each key once, e.g., as a constant.
    ///     </para>
    ///     <para>
    ///         Values may be <see langword="null" />. Use <see cref="TryGetMetadata{T}" /> to read a value as a specific type.
    ///     </para>
    ///     <para>
    ///         The dictionary is read-only and cannot be modified, also through a cast. Use <see cref="WithMetadata(string, object?)" /> and
    ///         <see cref="WithoutMetadata(string)" /> to obtain a copy with changed metadata, or an <see cref="ErrorBuilder" /> to change several entries.
    ///         The order of the entries is not defined.
    ///     </para>
    /// </remarks>
    public IReadOnlyDictionary<string, object?> Metadata => MetadataDictionary;

    internal ImmutableStringDictionary MetadataDictionary { get; }

    /// <summary>
    ///     The extension items of the error: the data of types of their own that it carries besides its category and the members of
    ///     <i>RFC 9457</i> (never <see langword="null" />; empty by default).
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         An error holds at most one item of a type. Read an item with <see cref="TryGet{T}" />; enumerating the collection gives every
    ///         item, e.g., for a package that writes the members of the public ones (<see cref="IPublicErrorExtension" />) to a response.
    ///     </para>
    ///     <para>
    ///         The collection is immutable. Use <see cref="With{T}" /> and <see cref="Without{T}" /> to obtain a copy of the error with other
    ///         items, or an <see cref="ErrorBuilder" /> to change several.
    ///     </para>
    /// </remarks>
    public ErrorExtensionCollection Extensions { get; }

    /// <summary>
    ///     Returns a new <see cref="ErrorBuilder" /> initialized with the members of the current error.
    /// </summary>
    /// <returns>A new instance of the <see cref="ErrorBuilder" /> class.</returns>
    /// <remarks>
    ///     Use it to obtain a changed copy of an error, e.g., <c>error.ToBuilder().WithTitle("…").Build()</c>. The current instance is never modified.
    /// </remarks>
    public ErrorBuilder ToBuilder()
    {
        return new ErrorBuilder(this);
    }

    #region error details

    /// <summary>
    ///     Returns a copy of the current error with the specified individual error occurrence appended to the <see cref="ErrorDetails" />.
    /// </summary>
    /// <param name="errorDetail">The error occurrence to append.</param>
    /// <returns>A new instance of the <see cref="Error" /> object; the current instance is not modified.</returns>
    /// <remarks>
    ///     To add several occurrences, use <see cref="ToBuilder" /> and <see cref="ErrorBuilder.AddErrorDetail(ErrorDetail)" />,
    ///     which does not copy the error for each one.
    /// </remarks>
    /// <exception cref="ArgumentNullException">If the <paramref name="errorDetail" /> is <see langword="null" />.</exception>
    public Error WithErrorDetail(ErrorDetail errorDetail)
    {
        return ToBuilder()
            .AddErrorDetail(errorDetail)
            .Build();
    }

    /// <summary>
    ///     Returns a copy of the current error with the specified individual error occurrence appended to the <see cref="ErrorDetails" />.
    /// </summary>
    /// <param name="propertyPointer">The JSON Pointer which identifies the invalid value in the input data.</param>
    /// <param name="detail">The human-readable explanation specific to this individual error occurrence.</param>
    /// <param name="detailTemplateId">
    ///     The identifier of the message template; when <see langword="null" />, no <see cref="ErrorDetail.DetailTemplated" /> is set.
    /// </param>
    /// <param name="detailParameters">
    ///     The optional parameters (names and values) that might be required to generate a localized message;
    ///     they require <paramref name="detailTemplateId" />.
    /// </param>
    /// <returns>A new instance of the <see cref="Error" /> object; the current instance is not modified.</returns>
    /// <remarks>
    ///     <para>
    ///         To add several occurrences, use <see cref="ToBuilder" /> and
    ///         <see cref="ErrorBuilder.AddErrorDetail(string?, string, string?, ReadOnlySpan{ValueTuple{string, object?}})" />,
    ///         which does not copy the error for each one.
    ///     </para>
    ///     <para>
    ///         For more details about JSON Pointers, see: <see href="https://datatracker.ietf.org/doc/html/rfc6901" />.
    ///     </para>
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    ///     If the <paramref name="detail" /> or a parameter name in <paramref name="detailParameters" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    ///     If the <paramref name="propertyPointer" /> is not a JSON Pointer (e.g., <c>Email</c> or <c>Items[0].Name</c>), the
    ///     <paramref name="detail" /> is empty or whitespace-only, the <paramref name="detailTemplateId" /> is empty, whitespace-only or starts
    ///     or ends with white space, a parameter name is empty, starts or ends with white space, is repeated, or differs only in case from
    ///     another parameter name, or <paramref name="detailParameters" /> are passed without a <paramref name="detailTemplateId" />.
    /// </exception>
    public Error WithErrorDetail(string? propertyPointer, string detail, string? detailTemplateId = null,
        params ReadOnlySpan<(string Key, object? Value)> detailParameters)
    {
        // The constructor of ErrorDetail validates them too, but it names its own parameters (PropertyPointer, Detail) in the exception.
        JsonPointerValidator.Validate(propertyPointer, nameof(propertyPointer));
        ErrorDetail.ValidateDetail(detail, nameof(detail));

        return ToBuilder()
            .AddErrorDetail(propertyPointer, detail, detailTemplateId, detailParameters)
            .Build();
    }

    /// <summary>
    ///     Returns a copy of the current error without any individual error occurrences.
    /// </summary>
    /// <returns>
    ///     A new instance of the <see cref="Error" /> object with an empty <see cref="ErrorDetails" /> collection; the current instance is not modified.
    /// </returns>
    /// <remarks>
    ///     Use it to clean an error before it is passed on, e.g., one read from another service, without building it again member by member.
    /// </remarks>
    public Error WithoutErrorDetails()
    {
        return ToBuilder()
            .WithoutErrorDetails()
            .Build();
    }

    #endregion

    #region metadata

    /// <summary>
    ///     Determines whether a metadata entry can have the specified key, with the rules of <see cref="WithMetadata(string, object?)" /> and
    ///     <see cref="ErrorBuilder.WithMetadata(string, object?)" />.
    /// </summary>
    /// <param name="key">The key to check, e.g., the name of an extension member of problem details received from another service.</param>
    /// <returns>
    ///     <see langword="true" /> if the <paramref name="key" /> is accepted as a metadata key; <see langword="false" /> if it is
    ///     <see langword="null" />, empty, whitespace-only, starts or ends with white space, or matches (case-insensitively) a standard problem
    ///     details member: <c>type</c>, <c>title</c>, <c>status</c>, <c>detail</c>, <c>instance</c>, <c>errors</c> or <c>detailTemplated</c>.
    /// </returns>
    /// <remarks>
    ///     <para>
    ///         A key that differs only in case from the key of an existing entry is valid: it replaces that entry.
    ///     </para>
    ///     <para>This method never throws, and a rejected key is checked without throwing an exception internally.</para>
    /// </remarks>
    public static bool IsValidMetadataKey([NotNullWhen(true)] string? key)
    {
        return MetadataKeyValidator.IsValid(key);
    }

    /// <summary>
    ///     Gets the metadata value of the specified key if it is of the type <typeparamref name="T" />.
    /// </summary>
    /// <typeparam name="T">The expected type of the value.</typeparam>
    /// <param name="key">The key of the metadata entry.</param>
    /// <param name="value">
    ///     The value if the entry exists and is a <typeparamref name="T" />; otherwise, the default value of <typeparamref name="T" />.
    /// </param>
    /// <returns>
    ///     <see langword="true" /> if the entry exists and its value is a <typeparamref name="T" />; otherwise, <see langword="false" />.
    /// </returns>
    /// <remarks>
    ///     <para>
    ///         The key is compared ignoring case. The match of the value is strict: no conversion is performed (e.g., a stored
    ///         <see cref="int" /> is not read as a <see cref="long" />), and a <see langword="null" /> value is never a match.
    ///     </para>
    /// </remarks>
    /// <exception cref="ArgumentNullException">If the <paramref name="key" /> is <see langword="null" />.</exception>
    public bool TryGetMetadata<T>(string key, [MaybeNullWhen(false)] out T value)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (MetadataDictionary.TryGetValue(key, out var raw) && raw is T typed)
        {
            value = typed;
            return true;
        }

        value = default;

        return false;
    }

    /// <summary>
    ///     Returns a copy of the current error with the specified metadata entry added, or replaced if the key already exists.
    /// </summary>
    /// <param name="key">The key of the metadata entry.</param>
    /// <param name="value">The value of the metadata entry; it may be <see langword="null" />.</param>
    /// <returns>A new instance of the <see cref="Error" /> object; the current instance is not modified.</returns>
    /// <remarks>
    ///     Keys are compared ignoring case: a key that differs only in case from an existing key (e.g., <c>retryAfter</c> next to
    ///     <c>RetryAfter</c>) replaces the entry, and the spelling of the <paramref name="key" /> is stored.
    /// </remarks>
    /// <exception cref="ArgumentException">
    ///     If the <paramref name="key" /> is empty, whitespace-only, starts or ends with white space, or matches (case-insensitively) a standard
    ///     problem details member: <c>type</c>, <c>title</c>, <c>status</c>, <c>detail</c>, <c>instance</c>, <c>errors</c> or <c>detailTemplated</c>.
    /// </exception>
    /// <exception cref="ArgumentNullException">If the <paramref name="key" /> is <see langword="null" />.</exception>
    public Error WithMetadata(string key, object? value)
    {
        return ToBuilder()
            .WithMetadata(key, value)
            .Build();
    }

    /// <summary>
    ///     Returns a copy of the current error with the specified metadata entries added;
    ///     entries with existing keys are replaced and the other existing entries are kept.
    /// </summary>
    /// <param name="metadata">The metadata entries to add or replace; values may be <see langword="null" />.</param>
    /// <returns>A new instance of the <see cref="Error" /> object; the current instance is not modified.</returns>
    /// <remarks>
    ///     Keys are compared ignoring case: a key that differs only in case from an existing key or from an earlier key of the
    ///     same call replaces the entry, and its spelling is stored.
    /// </remarks>
    /// <exception cref="ArgumentException">
    ///     If any key is empty, whitespace-only, starts or ends with white space, or matches (case-insensitively) a standard problem details member:
    ///     <c>type</c>, <c>title</c>, <c>status</c>, <c>detail</c>, <c>instance</c>, <c>errors</c> or <c>detailTemplated</c>.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    ///     If the <paramref name="metadata" /> or any key is <see langword="null" />.
    /// </exception>
    [OverloadResolutionPriority(1)]
    public Error WithMetadata(IEnumerable<KeyValuePair<string, object?>> metadata)
    {
        return ToBuilder()
            .WithMetadata(metadata)
            .Build();
    }

    /// <summary>
    ///     Returns a copy of the current error with the specified metadata entries, given as key-value tuples, added;
    ///     entries with existing keys are replaced and the other existing entries are kept.
    /// </summary>
    /// <param name="metadata">
    ///     The metadata entries to add or replace, e.g., <c>WithMetadata(("limit", 100), ("remaining", 0))</c>; values may be <see langword="null" />.
    ///     A key repeated in the same call takes the last value.
    /// </param>
    /// <returns>A new instance of the <see cref="Error" /> object; the current instance is not modified.</returns>
    /// <remarks>
    ///     Keys are compared ignoring case: a key that differs only in case from an existing key or from an earlier key of the
    ///     same call replaces the entry, and its spelling is stored.
    /// </remarks>
    /// <exception cref="ArgumentException">
    ///     If any key is empty, whitespace-only, starts or ends with white space, or matches (case-insensitively) a standard problem details member:
    ///     <c>type</c>, <c>title</c>, <c>status</c>, <c>detail</c>, <c>instance</c>, <c>errors</c> or <c>detailTemplated</c>.
    /// </exception>
    /// <exception cref="ArgumentNullException">If any key is <see langword="null" />.</exception>
    public Error WithMetadata(params ReadOnlySpan<(string Key, object? Value)> metadata)
    {
        return ToBuilder()
            .WithMetadata(metadata)
            .Build();
    }

    /// <summary>
    ///     Returns a copy of the current error without any metadata.
    /// </summary>
    /// <returns>
    ///     A new instance of the <see cref="Error" /> object with an empty <see cref="Metadata" /> dictionary; the current instance is not modified.
    /// </returns>
    public Error WithoutMetadata()
    {
        return ToBuilder()
            .WithoutMetadata()
            .Build();
    }

    /// <summary>
    ///     Returns a copy of the current error without the metadata entry of the specified key.
    /// </summary>
    /// <param name="key">
    ///     The key of the metadata entry to remove, compared ignoring case; an absent key is not an error, and neither is a key that cannot be
    ///     stored (e.g., an empty one).
    /// </param>
    /// <returns>
    ///     A new instance of the <see cref="Error" /> object (equal to the current one if the key is absent); the current instance is not modified.
    /// </returns>
    /// <exception cref="ArgumentNullException">If the <paramref name="key" /> is <see langword="null" />.</exception>
    public Error WithoutMetadata(string key)
    {
        return ToBuilder()
            .WithoutMetadata(key)
            .Build();
    }

    #endregion

    #region extension items

    /// <summary>
    ///     Determines whether <see cref="TryGet{T}" /> returns an extension item of the type <typeparamref name="T" />.
    /// </summary>
    /// <typeparam name="T">The type of the extension item.</typeparam>
    /// <returns><see langword="true" /> if the error has an item of the type that can be read; otherwise, <see langword="false" />.</returns>
    public bool Has<T>()
        where T : class, IErrorExtension<T>
    {
        return Extensions.Has<T>();
    }

    /// <summary>
    ///     Gets the extension item of the type <typeparamref name="T" />.
    /// </summary>
    /// <typeparam name="T">The type of the extension item.</typeparam>
    /// <param name="item">The item, or <see langword="null" /> if the error has none or it cannot be read.</param>
    /// <returns><see langword="true" /> if the error has an item of the type; otherwise, <see langword="false" />.</returns>
    /// <remarks>
    ///     <para>
    ///         An item that was added in this process is returned as the same instance. An item of an error that was read from another process
    ///         or from a response is read when this method is called, so keep it rather than asking for it again; see
    ///         <see cref="ErrorExtensionCollection.TryGet{T}" />.
    ///     </para>
    ///     <para>A value that cannot be read gives <see langword="false" />; this method does not throw for it.</para>
    /// </remarks>
    public bool TryGet<T>([NotNullWhen(true)] out T? item)
        where T : class, IErrorExtension<T>
    {
        return Extensions.TryGet(out item);
    }

    /// <summary>
    ///     Returns a copy of the current error with the specified extension item, which replaces the item of its type if there is one.
    /// </summary>
    /// <typeparam name="T">The type of the extension item.</typeparam>
    /// <param name="item">The item to add.</param>
    /// <returns>A new instance of the <see cref="Error" /> object; the current instance is not modified.</returns>
    /// <remarks>
    ///     <para>
    ///         The item is the last one of the copy, also when it replaces another. It is not checked against the other items: two items that
    ///         write a member of the same name are both kept, and the package that writes the response decides what is written.
    ///     </para>
    ///     <para>
    ///         To add several items, use <see cref="ToBuilder" /> and <see cref="ErrorBuilder.Set{T}" />, which does not copy the error for each one.
    ///     </para>
    /// </remarks>
    /// <exception cref="ArgumentNullException">If the <paramref name="item" /> is <see langword="null" />.</exception>
    public Error With<T>(T item)
        where T : class, IErrorExtension<T>
    {
        return ToBuilder()
            .Set(item)
            .Build();
    }

    /// <summary>
    ///     Returns a copy of the current error without the extension item of the type <typeparamref name="T" />.
    /// </summary>
    /// <typeparam name="T">The type of the extension item.</typeparam>
    /// <returns>
    ///     A new instance of the <see cref="Error" /> object (equal to the current one if it has no item of the type); the current instance is
    ///     not modified.
    /// </returns>
    public Error Without<T>()
        where T : class, IErrorExtension<T>
    {
        return ToBuilder()
            .Remove<T>()
            .Build();
    }

    #endregion

    #region equality

    /// <summary>
    ///     Determines whether the specified <see cref="Error" /> is equal to the current <see cref="Error" />,
    ///     comparing the <see cref="ErrorDetails" /> collection and the <see cref="Metadata" /> dictionary by their content rather than by reference.
    /// </summary>
    /// <param name="other">The <see cref="Error" /> to compare with the current instance.</param>
    /// <returns>
    ///     <see langword="true" /> if the specified <see cref="Error" /> is equal to the current one; otherwise, <see langword="false" />.
    /// </returns>
    /// <remarks>
    ///     The keys of the <see cref="Metadata" /> are compared with their spelling, though lookups ignore case: <c>traceId</c> and <c>TraceId</c>
    ///     are serialized differently.
    /// </remarks>
    public bool Equals(Error? other)
    {
        return other is not null
               && EqualityContract == other.EqualityContract
               && Category == other.Category
               && TypeUri == other.TypeUri
               && Title == other.Title
               && Detail == other.Detail
               && DetailTemplated == other.DetailTemplated
               && InstanceUri == other.InstanceUri
               && ErrorDetailsCollection.SequenceEqual(other.ErrorDetailsCollection)
               && DictionaryHelper.Equal(MetadataDictionary, other.MetadataDictionary)
               && Extensions.Equals(other.Extensions);
    }

    /// <summary>
    ///     Returns a hash code that is consistent with <see cref="Equals(Error)" />, incorporating the content of the <see cref="ErrorDetails" /> collection
    ///     and of the <see cref="Metadata" /> dictionary (independent of the order of its entries).
    /// </summary>
    /// <returns>A hash code for the current <see cref="Error" />.</returns>
    public override int GetHashCode()
    {
        var hashCode = new HashCode();

        hashCode.Add(EqualityContract);
        hashCode.Add(Category);
        hashCode.Add(TypeUri);
        hashCode.Add(Title);
        hashCode.Add(Detail);
        hashCode.Add(DetailTemplated);
        hashCode.Add(InstanceUri);

        foreach (var errorDetail in ErrorDetailsCollection)
            hashCode.Add(errorDetail);

        var metadataHashCode = DictionaryHelper.GetHashCode(MetadataDictionary);
        hashCode.Add(metadataHashCode);
        hashCode.Add(Extensions);

        return hashCode.ToHashCode();
    }

    #endregion

    #region string representation

    /// <summary>
    ///     The short text shown for the error in the debugger: the category, the title and, if there are any, the number of error details
    ///     (e.g., <c>Validation "Invalid request" (3 details)</c>). <see cref="ToString" /> stays complete for the logs.
    /// </summary>
    internal string DebuggerDisplay
    {
        get
        {
            var count = ErrorDetailsCollection.Count;
            if (count == 0)
                return $"{Category} \"{Title}\"";

            var unit = count == 1
                ? "detail"
                : "details";

            return $"{Category} \"{Title}\" ({count} {unit})";
        }
    }

    /// <summary>
    ///     Appends the members of the error to the <see cref="ToString" /> output,
    ///     writing the content of the <see cref="ErrorDetails" /> collection and of the <see cref="Metadata" /> dictionary instead of their type names.
    /// </summary>
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("Category = ").Append(Category);
        builder.Append(", TypeUri = ").Append(TypeUri.Value);
        builder.Append(", Title = ").Append(Title);
        builder.Append(", Detail = ").Append(Detail);
        builder.Append(", DetailTemplated = ").Append(DetailTemplated);
        builder.Append(", InstanceUri = ").Append(InstanceUri?.Value);

        builder.Append(", ErrorDetails = ");
        if (ErrorDetailsCollection.Count == 0)
        {
            builder.Append("[]");
        }
        else
        {
            builder
                .Append("[ ")
                .AppendJoin(", ", ErrorDetailsCollection)
                .Append(" ]");
        }

        builder.Append(", Metadata = ");
        DictionaryHelper.Append(builder, MetadataDictionary);

        return true;
    }

    #endregion

    #region factory methods

    // The documented Create method below holds the documentation shared by the factory methods, which inherit it with <inheritdoc />.

    /// <summary>
    ///     Creates a new instance of the <see cref="Error" /> object of the specified category.
    /// </summary>
    /// <param name="category">The category of the error.</param>
    /// <param name="typeUri">A record containing a <i>URI</i> reference that identifies the problem type.</param>
    /// <param name="title">A short, human-readable summary of the problem.</param>
    /// <param name="detail">
    ///     A human-readable explanation specific to this occurrence of the problem, or <see langword="null" /> for none; not empty or
    ///     whitespace-only.
    /// </param>
    /// <param name="instanceUri">A <i>URI</i> reference that identifies the specific occurrence of the problem.</param>
    /// <param name="detailTemplated">
    ///     The message template identifier and its parameters, to generate a localized detail message (the human-readable explanation
    ///     specific to this occurrence of the problem), or <see langword="null" /> for none; e.g., <c>new("errors.order.notFound", ("orderId", id))</c>.
    /// </param>
    /// <returns>A new instance of the <see cref="Error" /> object.</returns>
    /// <exception cref="ArgumentNullException">If the <paramref name="title" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">
    ///     If the <paramref name="title" /> or the <paramref name="detail" /> is empty or whitespace-only, or the <paramref name="instanceUri" />
    ///     is <c>about:blank</c>.
    /// </exception>
    private static Error Create(ErrorCategory category, ErrorUri typeUri, string title, string? detail,
        ErrorUri? instanceUri, TemplatedMessage? detailTemplated)
    {
        return new ErrorBuilder(category, typeUri, title)
            .WithDetail(detail)
            .WithDetailTemplated(detailTemplated)
            .WithInstanceUri(instanceUri)
            .Build();
    }

    /// <summary>
    ///     Creates a new instance of the <see cref="Error" /> object of the <see cref="ErrorCategory.Conflict" /> category.
    /// </summary>
    /// <remarks>
    ///     Indicates that the operation failed because of a data or state conflict (such as a unique constraint violation).<br />
    ///     It can be mapped to the 409 HTTP status code (Conflict) response.
    /// </remarks>
    /// <inheritdoc cref="Create(ErrorCategory, ErrorUri, string, string?, ErrorUri?, TemplatedMessage?)" />
    public static Error Conflict(ErrorUri typeUri, string title, string? detail = null,
        ErrorUri? instanceUri = null, TemplatedMessage? detailTemplated = null)
    {
        return Create(ErrorCategory.Conflict, typeUri, title, detail, instanceUri, detailTemplated);
    }

    /// <summary>
    ///     Creates a new instance of the <see cref="Error" /> object of the <see cref="ErrorCategory.Critical" /> category.
    /// </summary>
    /// <remarks>
    ///     Indicates an unexpected, critical error.<br />
    ///     It can be mapped to the 500 HTTP status code (Internal Server Error) response.
    /// </remarks>
    /// <inheritdoc cref="Create(ErrorCategory, ErrorUri, string, string?, ErrorUri?, TemplatedMessage?)" />
    public static Error Critical(ErrorUri typeUri, string title, string? detail = null,
        ErrorUri? instanceUri = null, TemplatedMessage? detailTemplated = null)
    {
        return Create(ErrorCategory.Critical, typeUri, title, detail, instanceUri, detailTemplated);
    }

    /// <summary>
    ///     Creates a new instance of the <see cref="Error" /> object of the <see cref="ErrorCategory.Failure" /> category.
    /// </summary>
    /// <remarks>
    ///     Indicates an expected error that is not critical to the operation.<br />
    ///     It can be mapped to the 422 HTTP status code (Unprocessable Content) response.
    /// </remarks>
    /// <inheritdoc cref="Create(ErrorCategory, ErrorUri, string, string?, ErrorUri?, TemplatedMessage?)" />
    public static Error Failure(ErrorUri typeUri, string title, string? detail = null,
        ErrorUri? instanceUri = null, TemplatedMessage? detailTemplated = null)
    {
        return Create(ErrorCategory.Failure, typeUri, title, detail, instanceUri, detailTemplated);
    }

    /// <summary>
    ///     Creates a new instance of the <see cref="Error" /> object of the <see cref="ErrorCategory.LimitExceeded" /> category.
    /// </summary>
    /// <remarks>
    ///     Indicates that the request is valid and permitted, but a usage limit, quota or rate has been exhausted.
    ///     The operation may succeed later or once the limit is raised.<br />
    ///     It can be mapped to the 429 HTTP status code (Too Many Requests) response.
    /// </remarks>
    /// <inheritdoc cref="Create(ErrorCategory, ErrorUri, string, string?, ErrorUri?, TemplatedMessage?)" />
    public static Error LimitExceeded(ErrorUri typeUri, string title, string? detail = null,
        ErrorUri? instanceUri = null, TemplatedMessage? detailTemplated = null)
    {
        return Create(ErrorCategory.LimitExceeded, typeUri, title, detail, instanceUri, detailTemplated);
    }

    /// <summary>
    ///     Creates a new instance of the <see cref="Error" /> object of the <see cref="ErrorCategory.NotFound" /> category.
    /// </summary>
    /// <remarks>
    ///     Indicates that the requested resource has not been found.<br />
    ///     It can be mapped to the 404 HTTP status code (Not Found) response.
    /// </remarks>
    /// <inheritdoc cref="Create(ErrorCategory, ErrorUri, string, string?, ErrorUri?, TemplatedMessage?)" />
    public static Error NotFound(ErrorUri typeUri, string title, string? detail = null,
        ErrorUri? instanceUri = null, TemplatedMessage? detailTemplated = null)
    {
        return Create(ErrorCategory.NotFound, typeUri, title, detail, instanceUri, detailTemplated);
    }

    /// <summary>
    ///     Creates a new instance of the <see cref="Error" /> object of the <see cref="ErrorCategory.NotImplemented" /> category.
    /// </summary>
    /// <remarks>
    ///     Indicates that the operation, feature or case is not implemented.<br />
    ///     It can be mapped to the 501 HTTP status code (Not Implemented) response.
    /// </remarks>
    /// <inheritdoc cref="Create(ErrorCategory, ErrorUri, string, string?, ErrorUri?, TemplatedMessage?)" />
    public static Error NotImplemented(ErrorUri typeUri, string title, string? detail = null,
        ErrorUri? instanceUri = null, TemplatedMessage? detailTemplated = null)
    {
        return Create(ErrorCategory.NotImplemented, typeUri, title, detail, instanceUri, detailTemplated);
    }

    /// <summary>
    ///     Creates a new instance of the <see cref="Error" /> object of the <see cref="ErrorCategory.PermissionDenied" /> category.
    /// </summary>
    /// <remarks>
    ///     Indicates that the operation has failed because the identity does not have permission to perform it.<br />
    ///     It can be mapped to the 403 HTTP status code (Forbidden) response.
    /// </remarks>
    /// <inheritdoc cref="Create(ErrorCategory, ErrorUri, string, string?, ErrorUri?, TemplatedMessage?)" />
    public static Error PermissionDenied(ErrorUri typeUri, string title, string? detail = null,
        ErrorUri? instanceUri = null, TemplatedMessage? detailTemplated = null)
    {
        return Create(ErrorCategory.PermissionDenied, typeUri, title, detail, instanceUri, detailTemplated);
    }

    /// <summary>
    ///     Creates a new instance of the <see cref="Error" /> object of the <see cref="ErrorCategory.Timeout" /> category.
    /// </summary>
    /// <remarks>
    ///     Indicates that the operation failed because it was not completed within the allotted time.<br />
    ///     It can be mapped to the 408 HTTP status code (Request Timeout) response when the client did not send the complete request in time,
    ///     or to the 504 HTTP status code (Gateway Timeout) response when an upstream server or a dependency did not respond in time.
    /// </remarks>
    /// <inheritdoc cref="Create(ErrorCategory, ErrorUri, string, string?, ErrorUri?, TemplatedMessage?)" />
    public static Error Timeout(ErrorUri typeUri, string title, string? detail = null,
        ErrorUri? instanceUri = null, TemplatedMessage? detailTemplated = null)
    {
        return Create(ErrorCategory.Timeout, typeUri, title, detail, instanceUri, detailTemplated);
    }

    /// <summary>
    ///     Creates a new instance of the <see cref="Error" /> object of the <see cref="ErrorCategory.Unauthenticated" /> category.
    /// </summary>
    /// <remarks>
    ///     Indicates that the operation has failed because the authentication is missing or invalid.<br />
    ///     It can be mapped to the 401 HTTP status code (Unauthorized) response.
    /// </remarks>
    /// <inheritdoc cref="Create(ErrorCategory, ErrorUri, string, string?, ErrorUri?, TemplatedMessage?)" />
    public static Error Unauthenticated(ErrorUri typeUri, string title, string? detail = null,
        ErrorUri? instanceUri = null, TemplatedMessage? detailTemplated = null)
    {
        return Create(ErrorCategory.Unauthenticated, typeUri, title, detail, instanceUri, detailTemplated);
    }

    /// <summary>
    ///     Creates a new instance of the <see cref="Error" /> object of the <see cref="ErrorCategory.Unavailable" /> category.
    /// </summary>
    /// <remarks>
    ///     Indicates that the service is not available and the operation can be retried later.<br />
    ///     It can be mapped to the 503 HTTP status code (Service Unavailable) response.
    /// </remarks>
    /// <inheritdoc cref="Create(ErrorCategory, ErrorUri, string, string?, ErrorUri?, TemplatedMessage?)" />
    public static Error Unavailable(ErrorUri typeUri, string title, string? detail = null,
        ErrorUri? instanceUri = null, TemplatedMessage? detailTemplated = null)
    {
        return Create(ErrorCategory.Unavailable, typeUri, title, detail, instanceUri, detailTemplated);
    }

    /// <summary>
    ///     Creates a new instance of the <see cref="Error" /> object of the <see cref="ErrorCategory.Validation" /> category.
    /// </summary>
    /// <remarks>
    ///     Represents validation errors that prevent the underlying service from completing.<br />
    ///     It can be mapped to the 400 HTTP status code (Bad Request) response.
    /// </remarks>
    /// <inheritdoc cref="Create(ErrorCategory, ErrorUri, string, string?, ErrorUri?, TemplatedMessage?)" />
    public static Error Validation(ErrorUri typeUri, string title, string? detail = null,
        ErrorUri? instanceUri = null, TemplatedMessage? detailTemplated = null)
    {
        return Create(ErrorCategory.Validation, typeUri, title, detail, instanceUri, detailTemplated);
    }

    #endregion
}
