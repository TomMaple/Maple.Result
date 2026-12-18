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
using Maple.Results.Validators;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Maple.Results;

/// <summary>
///     A mutable builder of an immutable <see cref="Error" />.
/// </summary>
/// <remarks>
///     <para>
///         Use it to assemble an error step by step (e.g., adding one <see cref="ErrorDetail" /> per invalid field in a loop) and call <see cref="Build" /> to
///         obtain the <see cref="Error" />. Create it with the constructor, with one of the static methods named after the categories
///         (e.g., <see cref="Validation" />), or from an existing error with <see cref="Error.ToBuilder" />.
///     </para>
///     <para>
///         Every argument is validated when it is passed, so <see cref="Build" /> never throws.
///         Every method returns the same builder instance to allow chaining.
///     </para>
///     <para>
///         <see cref="Build" /> takes a snapshot: later changes to the builder do not affect an <see cref="Error" /> already built,
///         and the builder stays usable after <see cref="Build" />.
///     </para>
///     <para>The builder is not thread-safe.</para>
/// </remarks>
public sealed class ErrorBuilder
{
    private ErrorCategory _category;
    private ErrorUri _typeUri;
    private string _title;
    private string? _detail;
    private TemplatedMessage? _detailTemplated;
    private ErrorUri? _instanceUri;

    // Copy-on-write: the last immutable collection (shared with an Error built from or by this builder) is reused
    // until the first change, which copies it into the pending, mutable collection.
    private ReadOnlyCollection<ErrorDetail> _builtErrorDetails;
    private List<ErrorDetail>? _pendingErrorDetails;
    private ImmutableStringDictionary _builtMetadata;
    private Dictionary<string, object?>? _pendingMetadata;
    private ErrorExtensionCollection _builtExtensions;
    private List<ErrorExtensionEntry>? _pendingEntries;
    private Dictionary<string, object?>? _pendingRawMembers;

    #region constructors

    /// <summary>
    ///     Initializes a new instance of the <see cref="ErrorBuilder" /> class with the mandatory members of an <see cref="Error" />.
    /// </summary>
    /// <param name="category">The category of the error.</param>
    /// <param name="typeUri">A record containing a <i>URI</i> reference that identifies the problem type.</param>
    /// <param name="title">A short, human-readable summary of the problem.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     If the <paramref name="category" /> is not a defined <see cref="ErrorCategory" /> value.
    /// </exception>
    /// <exception cref="ArgumentNullException">If the <paramref name="title" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">If the <paramref name="title" /> is empty or whitespace-only.</exception>
    public ErrorBuilder(ErrorCategory category, ErrorUri typeUri, string title)
    {
        ValidateCategory(category);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        _category = category;
        _typeUri = typeUri;
        _title = title;
        _builtErrorDetails = Error.EmptyErrorDetails;
        _builtMetadata = Error.EmptyMetadata;
        _builtExtensions = ErrorExtensionCollection.Empty;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ErrorBuilder" /> class with the members of an existing <see cref="Error" />,
    ///     which were validated when it was created.
    /// </summary>
    internal ErrorBuilder(Error error)
    {
        _category = error.Category;
        _typeUri = error.TypeUri;
        _title = error.Title;
        _detail = error.Detail;
        _detailTemplated = error.DetailTemplated;
        _instanceUri = error.InstanceUri;

        _builtErrorDetails = error.ErrorDetailsCollection;
        _builtMetadata = error.MetadataDictionary;
        _builtExtensions = error.Extensions;
    }

    #endregion

    #region factory methods

    /// <summary>
    ///     Returns a new <see cref="ErrorBuilder" /> of the <see cref="ErrorCategory.Validation" /> category.
    /// </summary>
    /// <inheritdoc cref="ErrorBuilder(ErrorCategory, ErrorUri, string)" />
    public static ErrorBuilder Validation(ErrorUri typeUri, string title)
    {
        return new ErrorBuilder(ErrorCategory.Validation, typeUri, title);
    }

    /// <summary>
    ///     Returns a new <see cref="ErrorBuilder" /> of the <see cref="ErrorCategory.Unauthenticated" /> category.
    /// </summary>
    /// <inheritdoc cref="ErrorBuilder(ErrorCategory, ErrorUri, string)" />
    public static ErrorBuilder Unauthenticated(ErrorUri typeUri, string title)
    {
        return new ErrorBuilder(ErrorCategory.Unauthenticated, typeUri, title);
    }

    /// <summary>
    ///     Returns a new <see cref="ErrorBuilder" /> of the <see cref="ErrorCategory.PermissionDenied" /> category.
    /// </summary>
    /// <inheritdoc cref="ErrorBuilder(ErrorCategory, ErrorUri, string)" />
    public static ErrorBuilder PermissionDenied(ErrorUri typeUri, string title)
    {
        return new ErrorBuilder(ErrorCategory.PermissionDenied, typeUri, title);
    }

    /// <summary>
    ///     Returns a new <see cref="ErrorBuilder" /> of the <see cref="ErrorCategory.NotFound" /> category.
    /// </summary>
    /// <inheritdoc cref="ErrorBuilder(ErrorCategory, ErrorUri, string)" />
    public static ErrorBuilder NotFound(ErrorUri typeUri, string title)
    {
        return new ErrorBuilder(ErrorCategory.NotFound, typeUri, title);
    }

    /// <summary>
    ///     Returns a new <see cref="ErrorBuilder" /> of the <see cref="ErrorCategory.Timeout" /> category.
    /// </summary>
    /// <inheritdoc cref="ErrorBuilder(ErrorCategory, ErrorUri, string)" />
    public static ErrorBuilder Timeout(ErrorUri typeUri, string title)
    {
        return new ErrorBuilder(ErrorCategory.Timeout, typeUri, title);
    }

    /// <summary>
    ///     Returns a new <see cref="ErrorBuilder" /> of the <see cref="ErrorCategory.Conflict" /> category.
    /// </summary>
    /// <inheritdoc cref="ErrorBuilder(ErrorCategory, ErrorUri, string)" />
    public static ErrorBuilder Conflict(ErrorUri typeUri, string title)
    {
        return new ErrorBuilder(ErrorCategory.Conflict, typeUri, title);
    }

    /// <summary>
    ///     Returns a new <see cref="ErrorBuilder" /> of the <see cref="ErrorCategory.Failure" /> category.
    /// </summary>
    /// <inheritdoc cref="ErrorBuilder(ErrorCategory, ErrorUri, string)" />
    public static ErrorBuilder Failure(ErrorUri typeUri, string title)
    {
        return new ErrorBuilder(ErrorCategory.Failure, typeUri, title);
    }

    /// <summary>
    ///     Returns a new <see cref="ErrorBuilder" /> of the <see cref="ErrorCategory.Critical" /> category.
    /// </summary>
    /// <inheritdoc cref="ErrorBuilder(ErrorCategory, ErrorUri, string)" />
    public static ErrorBuilder Critical(ErrorUri typeUri, string title)
    {
        return new ErrorBuilder(ErrorCategory.Critical, typeUri, title);
    }

    /// <summary>
    ///     Returns a new <see cref="ErrorBuilder" /> of the <see cref="ErrorCategory.NotImplemented" /> category.
    /// </summary>
    /// <inheritdoc cref="ErrorBuilder(ErrorCategory, ErrorUri, string)" />
    public static ErrorBuilder NotImplemented(ErrorUri typeUri, string title)
    {
        return new ErrorBuilder(ErrorCategory.NotImplemented, typeUri, title);
    }

    /// <summary>
    ///     Returns a new <see cref="ErrorBuilder" /> of the <see cref="ErrorCategory.Unavailable" /> category.
    /// </summary>
    /// <inheritdoc cref="ErrorBuilder(ErrorCategory, ErrorUri, string)" />
    public static ErrorBuilder Unavailable(ErrorUri typeUri, string title)
    {
        return new ErrorBuilder(ErrorCategory.Unavailable, typeUri, title);
    }

    /// <summary>
    ///     Returns a new <see cref="ErrorBuilder" /> of the <see cref="ErrorCategory.LimitExceeded" /> category.
    /// </summary>
    /// <inheritdoc cref="ErrorBuilder(ErrorCategory, ErrorUri, string)" />
    public static ErrorBuilder LimitExceeded(ErrorUri typeUri, string title)
    {
        return new ErrorBuilder(ErrorCategory.LimitExceeded, typeUri, title);
    }

    #endregion

    #region setters

    /// <summary>
    ///     Sets the <see cref="Error.Category" />.
    /// </summary>
    /// <param name="category">The category of the error.</param>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     If the <paramref name="category" /> is not a defined <see cref="ErrorCategory" /> value.
    /// </exception>
    public ErrorBuilder WithCategory(ErrorCategory category)
    {
        ValidateCategory(category);

        _category = category;

        return this;
    }

    /// <summary>
    ///     Sets the <see cref="Error.TypeUri" />.
    /// </summary>
    /// <param name="typeUri">A record containing a <i>URI</i> reference that identifies the problem type.</param>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    public ErrorBuilder WithTypeUri(ErrorUri typeUri)
    {
        _typeUri = typeUri;
        return this;
    }

    /// <summary>
    ///     Sets the <see cref="Error.Title" />.
    /// </summary>
    /// <param name="title">A short, human-readable summary of the problem.</param>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <exception cref="ArgumentNullException">If the <paramref name="title" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">If the <paramref name="title" /> is empty or whitespace-only.</exception>
    public ErrorBuilder WithTitle(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        _title = title;

        return this;
    }

    /// <summary>
    ///     Sets the <see cref="Error.Detail" />: the human-readable explanation specific to this occurrence of the problem
    ///     (the <i>RFC 9457</i> “detail” member).
    /// </summary>
    /// <param name="detail">The explanation, or <see langword="null" /> to clear it.</param>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <remarks>
    ///     <para>
    ///         To add an individual error occurrence (an <see cref="ErrorDetail" />), use <see cref="AddErrorDetail(ErrorDetail)" />.
    ///     </para>
    ///     <para>
    ///         An empty or whitespace-only text is rejected: pass <see langword="null" /> when there is no detail. The text is not trimmed. When
    ///         the text comes from data (e.g., <c>exception.Message</c> in a mapper of <see cref="Result.Try(Action, Func{Exception, Error})" />),
    ///         pass <see langword="null" /> or a fallback text when it can be empty: inside a mapper, the exception replaces the original one.
    ///     </para>
    /// </remarks>
    /// <exception cref="ArgumentException">If the <paramref name="detail" /> is empty or whitespace-only.</exception>
    public ErrorBuilder WithDetail(string? detail)
    {
        if (detail is not null && string.IsNullOrWhiteSpace(detail))
        {
            throw new ArgumentException(
                "The detail must not be empty or whitespace-only; pass null when there is no detail.",
                nameof(detail));
        }

        _detail = detail;

        return this;
    }

    /// <summary>
    ///     Sets the <see cref="Error.DetailTemplated" />.
    /// </summary>
    /// <param name="detailTemplated">The templated explanation, or <see langword="null" /> to clear it.</param>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <remarks>
    ///     <c>WithDetailTemplated(null)</c> binds to this overload and clears the value.
    /// </remarks>
    [OverloadResolutionPriority(1)]
    public ErrorBuilder WithDetailTemplated(TemplatedMessage? detailTemplated)
    {
        _detailTemplated = detailTemplated;
        return this;
    }

    /// <summary>
    ///     Sets the <see cref="Error.DetailTemplated" /> to a new <see cref="TemplatedMessage" />.
    /// </summary>
    /// <param name="templateId">The identifier of the message template.</param>
    /// <param name="parameters">
    ///     The parameters (names and values) that might be required to generate a localized message; values can be <see langword="null" />.
    /// </param>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <exception cref="ArgumentNullException">
    ///     If the <paramref name="templateId" /> or a parameter name is <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    ///     If the <paramref name="templateId" /> is empty, whitespace-only or starts or ends with white space, or a parameter name is empty,
    ///     starts or ends with white space, is repeated, or differs only in case from another parameter name.
    /// </exception>
    public ErrorBuilder WithDetailTemplated(string templateId, params ReadOnlySpan<(string Key, object? Value)> parameters)
    {
        _detailTemplated = TemplatedMessage.Create(templateId, parameters, nameof(templateId), nameof(parameters));
        return this;
    }

    /// <summary>
    ///     Sets the <see cref="Error.InstanceUri" />.
    /// </summary>
    /// <param name="instanceUri">
    ///     A <i>URI</i> reference that identifies the specific occurrence of the problem, or <see langword="null" /> to clear it.
    /// </param>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <remarks>
    ///     <c>about:blank</c> (<see cref="ErrorUri.None" /> or a default <see cref="ErrorUri" />) has a meaning only as a type
    ///     (<i>RFC 9457</i>, section 4.2.1), so it is rejected; pass <see langword="null" /> when there is no instance.
    /// </remarks>
    /// <exception cref="ArgumentException">If the <paramref name="instanceUri" /> is <c>about:blank</c>.</exception>
    public ErrorBuilder WithInstanceUri(ErrorUri? instanceUri)
    {
        if (instanceUri == ErrorUri.None)
        {
            throw new ArgumentException(
                "The instance URI must not be ‘about:blank’, which has a meaning only as a type; pass null when there is no instance.",
                nameof(instanceUri));
        }

        _instanceUri = instanceUri;

        return this;
    }

    #endregion

    #region error details

    /// <summary>
    ///     Appends an individual error occurrence to the <see cref="Error.ErrorDetails" />.
    /// </summary>
    /// <param name="errorDetail">The error occurrence to append.</param>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <exception cref="ArgumentNullException">If the <paramref name="errorDetail" /> is <see langword="null" />.</exception>
    public ErrorBuilder AddErrorDetail(ErrorDetail errorDetail)
    {
        ArgumentNullException.ThrowIfNull(errorDetail);

        GetPendingErrorDetails().Add(errorDetail);

        return this;
    }

    /// <summary>
    ///     Appends an individual error occurrence to the <see cref="Error.ErrorDetails" />.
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
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <remarks>
    ///     For more details about JSON Pointers, see: <see href="https://datatracker.ietf.org/doc/html/rfc6901" />.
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
    public ErrorBuilder AddErrorDetail(string? propertyPointer, string detail, string? detailTemplateId = null,
        params ReadOnlySpan<(string Key, object? Value)> detailParameters)
    {
        // The constructor of ErrorDetail validates them too, but it names its own parameters (PropertyPointer, Detail) in the exception.
        JsonPointerValidator.Validate(propertyPointer, nameof(propertyPointer));
        ErrorDetail.ValidateDetail(detail, nameof(detail));

        var detailTemplated = TemplatedMessage.CreateOptional(detailTemplateId, detailParameters, nameof(detailTemplateId), nameof(detailParameters));
        var errorDetail = new ErrorDetail(propertyPointer, detail, detailTemplated);

        return AddErrorDetail(errorDetail);
    }

    /// <summary>
    ///     Removes all individual error occurrences from the <see cref="Error.ErrorDetails" />.
    /// </summary>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    public ErrorBuilder WithoutErrorDetails()
    {
        _builtErrorDetails = Error.EmptyErrorDetails;
        _pendingErrorDetails = null;

        return this;
    }

    #endregion

    #region metadata

    /// <summary>
    ///     Adds the specified entry to the <see cref="Error.Metadata" />, or replaces its value if the key already exists.
    /// </summary>
    /// <param name="key">The key of the metadata entry.</param>
    /// <param name="value">The value of the metadata entry; it may be <see langword="null" />.</param>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <remarks>
    ///     Keys are compared ignoring case: a key that differs only in case from an existing key (e.g., <c>retryAfter</c> next to
    ///     <c>RetryAfter</c>) replaces the entry, and the spelling of the <paramref name="key" /> is stored.
    /// </remarks>
    /// <exception cref="ArgumentNullException">If the <paramref name="key" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">
    ///     If the <paramref name="key" /> is empty, whitespace-only, starts or ends with white space, or matches (case-insensitively) a standard
    ///     problem details member: <c>type</c>, <c>title</c>, <c>status</c>, <c>detail</c>, <c>instance</c>, <c>errors</c> or <c>detailTemplated</c>.
    /// </exception>
    public ErrorBuilder WithMetadata(string key, object? value)
    {
        MetadataKeyValidator.Validate(key, nameof(key));

        var pending = GetPendingMetadata();
        SetMetadata(pending, key, value);

        return this;
    }

    /// <summary>
    ///     Adds the specified entries to the <see cref="Error.Metadata" />; entries with existing keys are replaced and the other existing entries are kept.
    /// </summary>
    /// <param name="metadata">The metadata entries to add or replace; values may be <see langword="null" />.</param>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <remarks>
    ///     All keys are validated before any entry is applied, so the builder is unchanged when this method throws.
    ///     Keys are compared ignoring case: a key that differs only in case from an existing key or from an earlier key of the
    ///     same call replaces the entry, and its spelling is stored.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    ///     If the <paramref name="metadata" /> or any key is <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    ///     If any key is empty, whitespace-only, starts or ends with white space, or matches (case-insensitively) a standard problem details member:
    ///     <c>type</c>, <c>title</c>, <c>status</c>, <c>detail</c>, <c>instance</c>, <c>errors</c> or <c>detailTemplated</c>.
    /// </exception>
    [OverloadResolutionPriority(1)]
    public ErrorBuilder WithMetadata(IEnumerable<KeyValuePair<string, object?>> metadata)
    {
        ArgumentNullException.ThrowIfNull(metadata);

        var entries = metadata.ToArray();
        foreach (var pair in entries)
            MetadataKeyValidator.Validate(pair.Key, nameof(metadata));

        if (entries.Length == 0)
            return this;

        var pending = GetPendingMetadata();
        foreach (var pair in entries)
            SetMetadata(pending, pair.Key, pair.Value);

        return this;
    }

    /// <summary>
    ///     Adds the specified entries, given as key-value tuples, to the <see cref="Error.Metadata" />;
    ///     entries with existing keys are replaced and the other existing entries are kept.
    /// </summary>
    /// <param name="metadata">
    ///     The metadata entries to add or replace, e.g., <c>WithMetadata(("limit", 100), ("remaining", 0))</c>; values may be <see langword="null" />.
    /// </param>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <remarks>
    ///     All keys are validated before any entry is applied, so the builder is unchanged when this method throws.
    ///     A key repeated in the same call takes the last value. Keys are compared ignoring case:
    ///     a key that differs only in case from an existing key or from an earlier key of the same call replaces the entry, and its spelling is stored.
    /// </remarks>
    /// <exception cref="ArgumentNullException">If any key is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">
    ///     If any key is empty, whitespace-only, starts or ends with white space, or matches (case-insensitively) a standard problem details member:
    ///     <c>type</c>, <c>title</c>, <c>status</c>, <c>detail</c>, <c>instance</c>, <c>errors</c> or <c>detailTemplated</c>.
    /// </exception>
    public ErrorBuilder WithMetadata(params ReadOnlySpan<(string Key, object? Value)> metadata)
    {
        foreach (var (key, _) in metadata)
            MetadataKeyValidator.Validate(key, nameof(metadata));

        if (metadata.IsEmpty)
            return this;

        var pending = GetPendingMetadata();
        foreach (var (key, value) in metadata)
            SetMetadata(pending, key, value);

        return this;
    }

    /// <summary>
    ///     Removes the entry of the specified key from the <see cref="Error.Metadata" />.
    /// </summary>
    /// <param name="key">
    ///     The key of the metadata entry to remove, compared ignoring case; an absent key is not an error, and neither is a key that cannot be
    ///     stored (e.g., an empty one).
    /// </param>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <exception cref="ArgumentNullException">If the <paramref name="key" /> is <see langword="null" />.</exception>
    public ErrorBuilder WithoutMetadata(string key)
    {
        ArgumentNullException.ThrowIfNull(key);

        IReadOnlyDictionary<string, object?> current = _pendingMetadata ?? (IReadOnlyDictionary<string, object?>)_builtMetadata;
        if (current.ContainsKey(key))
            GetPendingMetadata().Remove(key);

        return this;
    }

    /// <summary>
    ///     Removes all entries from the <see cref="Error.Metadata" />.
    /// </summary>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    public ErrorBuilder WithoutMetadata()
    {
        _builtMetadata = Error.EmptyMetadata;
        _pendingMetadata = null;

        return this;
    }

    #endregion

    #region extension items

    /// <summary>
    ///     Removes the extension item of the type <typeparamref name="T" /> from the <see cref="Error.Extensions" />.
    /// </summary>
    /// <typeparam name="T">The type of the extension item.</typeparam>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <remarks>
    ///     An unresolved entry with the name of the type is removed too. An absent item is not an error.
    /// </remarks>
    public ErrorBuilder Remove<T>()
        where T : class, IErrorExtension<T>
    {
        var typeName = ErrorExtensionCollection.GetTypeName<T>();
        var index = ErrorExtensionCollection.IndexOf(CurrentEntries, typeName);
        if (index >= 0)
            GetPendingEntries().RemoveAt(index);

        return this;
    }

    /// <summary>
    ///     Adds the specified extension item to the <see cref="Error.Extensions" />, or replaces the item of its type if there is one.
    /// </summary>
    /// <typeparam name="T">The type of the extension item.</typeparam>
    /// <param name="item">The item to add.</param>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <remarks>
    ///     The item becomes the last one, also when it replaces another. It is not checked against the other items: two items that write a member
    ///     of the same name are both kept, and the package that writes the response decides what is written.
    /// </remarks>
    /// <exception cref="ArgumentNullException">If the <paramref name="item" /> is <see langword="null" />.</exception>
    public ErrorBuilder Set<T>(T item)
        where T : class, IErrorExtension<T>
    {
        ArgumentNullException.ThrowIfNull(item);

        var typeName = ErrorExtensionCollection.GetTypeName<T>();
        var entry = new ErrorExtensionEntry(typeName, item);
        SetEntry(entry);

        return this;
    }

    /// <summary>
    ///     Adds a member of a problem details object that no extension item has claimed to the <see cref="ErrorExtensionCollection.RawMembers" />,
    ///     or replaces its value if the name already exists.
    /// </summary>
    /// <param name="name">The name of the member.</param>
    /// <param name="value">The value of the member, as it was read; it may be <see langword="null" />.</param>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <remarks>
    ///     It is meant for the code that reads problem details: a public item reads itself from these members when the code asks for it
    ///     (<see cref="Error.TryGet{T}" />). Names are compared ignoring case: a name that differs only in case from an existing one replaces the
    ///     member, and the spelling of the <paramref name="name" /> is stored. Any other name is accepted, also that of a standard member.
    /// </remarks>
    /// <exception cref="ArgumentNullException">If the <paramref name="name" /> is <see langword="null" />.</exception>
    public ErrorBuilder SetRawMember(string name, object? value)
    {
        ArgumentNullException.ThrowIfNull(name);

        // The indexer would keep the spelling of the stored name, so the member is removed first.
        var pending = GetPendingRawMembers();
        pending.Remove(name);
        pending.Add(name, value);

        return this;
    }

    /// <summary>
    ///     Adds an unresolved entry to the <see cref="Error.Extensions" />: an extension item as it was read, with the name of its type and its
    ///     written value. It replaces the entry of that type name if there is one.
    /// </summary>
    /// <param name="typeName">
    ///     The name of the type of the item, as <see cref="ErrorExtensionCollection.GetTypeName{T}" /> returns it; it is compared character by
    ///     character.
    /// </param>
    /// <param name="value">The written value of the item (<see cref="IErrorExtension.Write" />); it may be <see langword="null" />.</param>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <remarks>
    ///     It is meant for the code that reads an error which another process wrote: the entry is kept as it is, also when no type of this process
    ///     has the name, and <see cref="Error.TryGet{T}" /> reads it when the code asks for the item. The entry becomes the last one.
    /// </remarks>
    /// <exception cref="ArgumentNullException">If the <paramref name="typeName" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">If the <paramref name="typeName" /> is empty or whitespace-only.</exception>
    public ErrorBuilder SetUnresolved(string typeName, string? value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(typeName);

        var entry = new ErrorExtensionEntry(typeName, value);
        SetEntry(entry);

        return this;
    }

    /// <summary>
    ///     Adds the specified extension item to the <see cref="Error.Extensions" />, unless they have an entry of its type.
    /// </summary>
    /// <typeparam name="T">The type of the extension item.</typeparam>
    /// <param name="item">The item to add.</param>
    /// <returns>
    ///     <see langword="true" /> if the item was added; <see langword="false" /> if there is an item of the type, or an unresolved entry with
    ///     the name of the type, which is kept.
    /// </returns>
    /// <exception cref="ArgumentNullException">If the <paramref name="item" /> is <see langword="null" />.</exception>
    public bool TryAdd<T>(T item)
        where T : class, IErrorExtension<T>
    {
        ArgumentNullException.ThrowIfNull(item);

        var typeName = ErrorExtensionCollection.GetTypeName<T>();
        var index = ErrorExtensionCollection.IndexOf(CurrentEntries, typeName);
        if (index >= 0)
            return false;

        var entry = new ErrorExtensionEntry(typeName, item);
        GetPendingEntries().Add(entry);

        return true;
    }

    /// <summary>
    ///     Replaces the extension item of the type <typeparamref name="T" /> with the one that the function builds from it, or adds that item
    ///     if there is none.
    /// </summary>
    /// <typeparam name="T">The type of the extension item.</typeparam>
    /// <param name="update">
    ///     The function that returns the new item. Its argument is the current item, as <see cref="Error.TryGet{T}" /> would return it, or
    ///     <see langword="null" /> if there is none or it cannot be read.
    /// </param>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <remarks>
    ///     Use it for an item that collects values, e.g., to add one value to a list that the item holds. Unlike <see cref="Set{T}" />, it
    ///     keeps the position of an item that it replaces; an item that it adds becomes the last one.
    /// </remarks>
    /// <exception cref="ArgumentNullException">If the <paramref name="update" /> is <see langword="null" />.</exception>
    /// <exception cref="InvalidOperationException">If the <paramref name="update" /> returns <see langword="null" />.</exception>
    public ErrorBuilder Update<T>(Func<T?, T> update)
        where T : class, IErrorExtension<T>
    {
        ArgumentNullException.ThrowIfNull(update);

        ErrorExtensionCollection.TryFind<T>(CurrentEntries, CurrentRawMembers, out var current);
        var updated = update(current);
        Guard.EnsureNotNullReturned(updated, nameof(update));

        var typeName = ErrorExtensionCollection.GetTypeName<T>();
        var entry = new ErrorExtensionEntry(typeName, updated);
        var index = ErrorExtensionCollection.IndexOf(CurrentEntries, typeName);
        if (index < 0)
            GetPendingEntries().Add(entry);
        else
            GetPendingEntries()[index] = entry;

        return this;
    }

    #endregion

    /// <summary>
    ///     Returns a new <see cref="Error" /> with the current members of the builder.
    /// </summary>
    /// <returns>A new instance of the <see cref="Error" /> object.</returns>
    /// <remarks>
    ///     This method never throws. The returned error is a snapshot: later changes to the builder do not affect it, and the builder can still be used.
    /// </remarks>
    public Error Build()
    {
        // The pending collections are wrapped, not copied: the builder drops its references to them right away, so the built error is the only
        // owner and nothing can change them. A later change on the builder copies the built collection again (copy-on-write).
        if (_pendingErrorDetails is not null)
        {
            _builtErrorDetails = _pendingErrorDetails.Count == 0
                ? Error.EmptyErrorDetails
                : new ReadOnlyCollection<ErrorDetail>(_pendingErrorDetails);

            _pendingErrorDetails = null;
        }

        if (_pendingMetadata is not null)
        {
            _builtMetadata = _pendingMetadata.Count == 0
                ? Error.EmptyMetadata
                : new ImmutableStringDictionary(_pendingMetadata);

            _pendingMetadata = null;
        }

        if (_pendingEntries is not null || _pendingRawMembers is not null)
        {
            _builtExtensions = BuildExtensions();
            _pendingEntries = null;
            _pendingRawMembers = null;
        }

        return new Error(_category, _typeUri, _title, _detail, _detailTemplated, _instanceUri, _builtErrorDetails, _builtMetadata, _builtExtensions);
    }

    #region helper methods

    private IReadOnlyList<ErrorExtensionEntry> CurrentEntries => _pendingEntries ?? (IReadOnlyList<ErrorExtensionEntry>)_builtExtensions.EntryCollection;

    private IReadOnlyDictionary<string, object?> CurrentRawMembers
        => _pendingRawMembers ?? (IReadOnlyDictionary<string, object?>)_builtExtensions.RawMemberDictionary;

    private ErrorExtensionCollection BuildExtensions()
    {
        var entries = _builtExtensions.EntryCollection;
        if (_pendingEntries is not null)
        {
            entries = _pendingEntries.Count == 0
                ? ErrorExtensionCollection.EmptyEntries
                : new ReadOnlyCollection<ErrorExtensionEntry>(_pendingEntries);
        }

        var rawMembers = _builtExtensions.RawMemberDictionary;
        if (_pendingRawMembers is not null)
            rawMembers = new ImmutableStringDictionary(_pendingRawMembers);

        var isEmpty = entries.Count == 0
            && rawMembers.Count == 0;

        return isEmpty
            ? ErrorExtensionCollection.Empty
            : new ErrorExtensionCollection(entries, rawMembers);
    }

    private List<ErrorExtensionEntry> GetPendingEntries()
    {
        if (_pendingEntries is null)
        {
            // Room for one more entry, so that adding a single item to an existing error fills the list exactly.
            var built = _builtExtensions.EntryCollection;
            _pendingEntries = new List<ErrorExtensionEntry>(built.Count + 1);
            _pendingEntries.AddRange(built);
        }

        return _pendingEntries;
    }

    private List<ErrorDetail> GetPendingErrorDetails()
    {
        if (_pendingErrorDetails is null)
        {
            // Room for one more detail, so that adding a single detail to an existing error fills the list exactly.
            _pendingErrorDetails = new List<ErrorDetail>(_builtErrorDetails.Count + 1);
            _pendingErrorDetails.AddRange(_builtErrorDetails);
        }

        return _pendingErrorDetails;
    }

    private Dictionary<string, object?> GetPendingMetadata()
    {
        return _pendingMetadata ??= new Dictionary<string, object?>(_builtMetadata, ImmutableStringDictionary.KeyComparer);
    }

    private Dictionary<string, object?> GetPendingRawMembers()
    {
        return _pendingRawMembers ??= new Dictionary<string, object?>(_builtExtensions.RawMemberDictionary, ImmutableStringDictionary.KeyComparer);
    }

    /// <summary>
    ///     Adds the entry as the last one, in place of the entry of its type name if there is one.
    /// </summary>
    private void SetEntry(ErrorExtensionEntry entry)
    {
        var index = ErrorExtensionCollection.IndexOf(CurrentEntries, entry.TypeName);
        var pending = GetPendingEntries();
        if (index >= 0)
            pending.RemoveAt(index);

        pending.Add(entry);
    }

    /// <summary>
    ///     Stores the entry with the spelling of the <paramref name="key" />, replacing an entry whose key differs only in case (#349).
    /// </summary>
    /// <remarks>
    ///     The indexer of <see cref="Dictionary{TKey, TValue}" /> would keep the spelling of the stored key, so the entry is removed first.
    /// </remarks>
    private static void SetMetadata(Dictionary<string, object?> metadata, string key, object? value)
    {
        metadata.Remove(key);
        metadata.Add(key, value);
    }

    private static void ValidateCategory(ErrorCategory category)
    {
        if (!Enum.IsDefined(category))
            throw new ArgumentOutOfRangeException(nameof(category), category, $"The error category ‘{category}’ is not defined.");
    }

    #endregion
}
