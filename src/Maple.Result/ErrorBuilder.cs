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
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Maple.Results;

/// <summary>
///     A mutable builder of an immutable <see cref="Error" />.
/// </summary>
/// <remarks>
///     <para>
///         Use it to assemble an error step by step (e.g., setting several extension items) and call <see cref="Build" /> to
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
    #region fields

    private ErrorCategory _category;
    private ErrorUri _typeUri;
    private string _title;
    private string? _detail;
    private TemplatedMessage? _detailTemplated;
    private ErrorUri? _instanceUri;

    // Copy-on-write: the last immutable collection (shared with an Error built from or by this builder) is reused
    // until the first change, which copies its content into the pending, mutable collections.
    private ErrorExtensionCollection _builtExtensions;
    private List<ErrorExtensionEntry>? _pendingEntries;
    private Dictionary<string, object?>? _pendingRawMembers;

    // The items that the builder created itself and that no error shares yet, so that they can still be changed in place (see GetWritable).
    private HashSet<IErrorExtension>? _writableItems;

    #endregion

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
    ///         An empty or whitespace-only text is rejected: pass <see langword="null" /> when there is no detail. The text is not trimmed. When
    ///         the text comes from data (e.g., <c>exception.Message</c> in a mapper of <see cref="Result.Try(Action, Func{Exception, Error})" />),
    ///         pass <see langword="null" /> or a fallback text when it can be empty: inside a mapper, the exception replaces the original one.
    ///     </para>
    /// </remarks>
    /// <exception cref="ArgumentException">If the <paramref name="detail" /> is empty or whitespace-only.</exception>
    public ErrorBuilder WithDetail(string? detail)
    {
        if (detail is not null
            && string.IsNullOrWhiteSpace(detail))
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

    #region extension items

    /// <summary>
    ///     Removes the extension item of the type <typeparamref name="T" /> from the <see cref="Error.Extensions" />.
    /// </summary>
    /// <typeparam name="T">The type of the extension item.</typeparam>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <remarks>
    ///     <para>
    ///         An unresolved entry with the name of the type is removed too, and so are the <see cref="ErrorExtensionCollection.RawMembers" />
    ///         that the item is read from: the member that has the name of a public item (<see cref="IPublicErrorExtension{TSelf}.MemberName" />),
    ///         also when the item cannot read its value, and all of them for <see cref="Metadata" />.
    ///     </para>
    ///     <para>
    ///         <see cref="Metadata" /> is read from every raw member, so a raw member that is removed is no longer a metadata value either, and
    ///         removing <see cref="Metadata" /> also removes every other item that is only read from a raw member.
    ///     </para>
    ///     <para>An absent item is not an error.</para>
    /// </remarks>
    public ErrorBuilder Remove<T>()
        where T : class, IErrorExtension<T>
    {
        var typeName = ErrorExtensionCollection.GetTypeName<T>();
        var index = ErrorExtensionCollection.IndexOf(CurrentEntries, typeName);
        if (index >= 0)
            GetPendingEntries().RemoveAt(index);

        var rawMemberNames = CurrentRawMembers.Keys
            .Where(static name => T.ReadsRawMember(name))
            .ToArray();

        foreach (var name in rawMemberNames)
            RemoveRawMember(name);

        return this;
    }

    /// <summary>
    ///     Adds the specified extension item to the <see cref="Error.Extensions" />, or replaces the item of its type if there is one.
    /// </summary>
    /// <typeparam name="T">The type of the extension item.</typeparam>
    /// <param name="item">The item to add.</param>
    /// <returns>The current <see cref="ErrorBuilder" /> instance.</returns>
    /// <remarks>
    ///     <para>
    ///         The item becomes the last one, also when it replaces another. It is not checked against the other items: two items that write a
    ///         member of the same name are both kept, and the package that writes the response decides what is written.
    ///     </para>
    ///     <para>
    ///         The raw member that has the name of a public item (<see cref="IPublicErrorExtension{TSelf}.MemberName" />) is removed from the
    ///         <see cref="ErrorExtensionCollection.RawMembers" />, as the item takes its place.
    ///     </para>
    /// </remarks>
    /// <exception cref="ArgumentNullException">If the <paramref name="item" /> is <see langword="null" />.</exception>
    public ErrorBuilder Set<T>(T item)
        where T : class, IErrorExtension<T>
    {
        ArgumentNullException.ThrowIfNull(item);

        var typeName = ErrorExtensionCollection.GetTypeName<T>();
        var entry = new ErrorExtensionEntry(typeName, item);
        SetEntry(entry);
        RemoveReplacedRawMember<T>();

        return this;
    }

    /// <summary>
    ///     Adds a member of a problem details object that is not a standard member to the <see cref="ErrorExtensionCollection.RawMembers" />,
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
    ///     Adds the specified extension item to the <see cref="Error.Extensions" />, unless they have an item or an entry of its type.
    /// </summary>
    /// <typeparam name="T">The type of the extension item.</typeparam>
    /// <param name="item">The item to add.</param>
    /// <returns>
    ///     <see langword="true" /> if the item was added; <see langword="false" /> if there is an item of the type, or an unresolved entry with
    ///     the name of the type, which is kept.
    /// </returns>
    /// <remarks>
    ///     An item that is read from the <see cref="ErrorExtensionCollection.RawMembers" /> (see <see cref="Error.TryGet{T}" />) is an item of
    ///     the type too, so it is kept. A raw member that has the name of a public item
    ///     (<see cref="IPublicErrorExtension{TSelf}.MemberName" />) but that the item cannot read is removed, as the added item takes its place.
    /// </remarks>
    /// <exception cref="ArgumentNullException">If the <paramref name="item" /> is <see langword="null" />.</exception>
    public bool TryAdd<T>(T item)
        where T : class, IErrorExtension<T>
    {
        ArgumentNullException.ThrowIfNull(item);

        var typeName = ErrorExtensionCollection.GetTypeName<T>();
        var index = ErrorExtensionCollection.IndexOf(CurrentEntries, typeName);

        // An entry is kept also when it cannot be read. Without one, the item may still be read from the raw members.
        var isPresent = index >= 0
            || TryPeek<T>(out _);

        if (isPresent)
            return false;

        var entry = new ErrorExtensionEntry(typeName, item);
        GetPendingEntries().Add(entry);
        RemoveReplacedRawMember<T>();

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
    ///     <para>
    ///         Use it for an item that collects values, e.g., to add one value to a list that the item holds. Unlike <see cref="Set{T}" />, it
    ///         keeps the position of an item that it replaces; an item that it adds becomes the last one.
    ///     </para>
    ///     <para>
    ///         The raw member that has the name of a public item (<see cref="IPublicErrorExtension{TSelf}.MemberName" />) is removed from the
    ///         <see cref="ErrorExtensionCollection.RawMembers" />, as the item takes its place.
    ///     </para>
    /// </remarks>
    /// <exception cref="ArgumentNullException">If the <paramref name="update" /> is <see langword="null" />.</exception>
    /// <exception cref="InvalidOperationException">If the <paramref name="update" /> returns <see langword="null" />.</exception>
    public ErrorBuilder Update<T>(Func<T?, T> update)
        where T : class, IErrorExtension<T>
    {
        ArgumentNullException.ThrowIfNull(update);

        ErrorExtensionCollection.TryFind<T>(CurrentEntries, CurrentRawMembers, out var current);

        // The function gets the item, so the builder no longer changes it in place.
        if (current is not null)
            _writableItems?.Remove(current);

        var updated = update(current);
        Guard.EnsureNotNullReturned(updated, nameof(update));

        var typeName = ErrorExtensionCollection.GetTypeName<T>();
        var entry = new ErrorExtensionEntry(typeName, updated);
        var index = ErrorExtensionCollection.IndexOf(CurrentEntries, typeName);
        if (index < 0)
            GetPendingEntries().Add(entry);
        else
            GetPendingEntries()[index] = entry;

        RemoveReplacedRawMember<T>();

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
        var hasPendingChanges = _pendingEntries is not null
            || _pendingRawMembers is not null;

        if (hasPendingChanges)
        {
            _builtExtensions = BuildExtensions();
            _pendingEntries = null;
            _pendingRawMembers = null;
            _writableItems = null;
        }

        return new Error(_category, _typeUri, _title, _detail, _detailTemplated, _instanceUri, _builtExtensions);
    }

    /// <summary>
    ///     Returns the item of the type <typeparamref name="T" /> for a change in place: the item that an earlier call created, or a copy
    ///     that replaces the current item at its position (copy-on-write).
    /// </summary>
    /// <remarks>
    ///     An item is immutable for everything that can read it. The builder is the only owner of an item that it created here, until it
    ///     builds an error or hands the item to a function (<see cref="Update{T}" />): from then on, the next call copies the item again.
    ///     This keeps adding many values to one item (e.g., metadata, one key at a time) linear.
    /// </remarks>
    /// <param name="copy">
    ///     Creates the item to change from the current one, which it must not share anything mutable with; it gets
    ///     <see langword="null" /> when the builder has no item of the type.
    /// </param>
    internal T GetWritable<T>(Func<T?, T> copy)
        where T : class, IErrorExtension<T>
    {
        var typeName = ErrorExtensionCollection.GetTypeName<T>();
        var index = ErrorExtensionCollection.IndexOf(CurrentEntries, typeName);
        var isWritable = index >= 0
            && _writableItems is not null
            && CurrentEntries[index].Item is T existing
            && _writableItems.Contains(existing);

        if (isWritable)
        {
            RemoveReplacedRawMember<T>();

            return (T)CurrentEntries[index].Item!;
        }

        ErrorExtensionCollection.TryFind<T>(CurrentEntries, CurrentRawMembers, out var current);
        var writable = copy(current);
        var entry = new ErrorExtensionEntry(typeName, writable);
        var pending = GetPendingEntries();

        if (index < 0)
            pending.Add(entry);
        else
            pending[index] = entry;

        _writableItems ??= new HashSet<IErrorExtension>(ReferenceEqualityComparer.Instance);
        _writableItems.Add(writable);
        RemoveReplacedRawMember<T>();

        return writable;
    }

    /// <summary>
    ///     Determines whether there are raw members that the item of the type <typeparamref name="T" /> is read from when it has no entry.
    /// </summary>
    internal bool HasRawMembersOf<T>()
        where T : class, IErrorExtension<T>
    {
        return CurrentRawMembers.Keys.Any(static name => T.ReadsRawMember(name));
    }

    /// <summary>
    ///     Removes the raw member with the specified name, in any case, if there is one.
    /// </summary>
    internal void RemoveRawMember(string name)
    {
        // The raw members are copied only when there is something to remove.
        if (CurrentRawMembers.ContainsKey(name))
            GetPendingRawMembers().Remove(name);
    }

    /// <summary>
    ///     Gets the current item of the type <typeparamref name="T" />, as <see cref="Error.TryGet{T}" /> would get it from the built error.
    ///     The item must not be changed.
    /// </summary>
    internal bool TryPeek<T>([NotNullWhen(true)] out T? item)
        where T : class, IErrorExtension<T>
    {
        return ErrorExtensionCollection.TryFind(CurrentEntries, CurrentRawMembers, out item);
    }

    #region helper methods

    private IReadOnlyList<ErrorExtensionEntry> CurrentEntries => _pendingEntries ?? (IReadOnlyList<ErrorExtensionEntry>)_builtExtensions.EntryCollection;

    private IReadOnlyDictionary<string, object?> CurrentRawMembers
        => _pendingRawMembers ?? (IReadOnlyDictionary<string, object?>)_builtExtensions.RawMemberDictionary;

    private ErrorExtensionCollection BuildExtensions()
    {
        var entries = _pendingEntries switch
        {
            null => _builtExtensions.EntryCollection,
            { Count: 0 } => ErrorExtensionCollection.EmptyEntries,
            _ => new ReadOnlyCollection<ErrorExtensionEntry>(_pendingEntries)
        };

        var rawMembers = _pendingRawMembers switch
        {
            null => _builtExtensions.RawMemberDictionary,
            { Count: 0 } => ErrorExtensionCollection.EmptyRawMembers,
            _ => new ImmutableStringDictionary(_pendingRawMembers)
        };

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

    private Dictionary<string, object?> GetPendingRawMembers()
    {
        return _pendingRawMembers ??= new Dictionary<string, object?>(_builtExtensions.RawMemberDictionary, ImmutableStringDictionary.KeyComparer);
    }

    /// <summary>
    ///     Removes the raw member that an item of the type <typeparamref name="T" /> takes the place of, so that the error does not keep the
    ///     value that was replaced.
    /// </summary>
    private void RemoveReplacedRawMember<T>()
        where T : class, IErrorExtension<T>
    {
        if (T.RawMemberName is { } name)
            RemoveRawMember(name);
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

    private static void ValidateCategory(ErrorCategory category)
    {
        if (!Enum.IsDefined(category))
            throw new ArgumentOutOfRangeException(nameof(category), category, $"The error category ‘{category}’ is not defined.");
    }

    #endregion
}
