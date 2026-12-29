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
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace Maple.Results;

/// <summary>
///     The error details of an <see cref="Error" />: the occurrences of the error, e.g., one for each property that failed a validation.
/// </summary>
/// <remarks>
///     <para>
///         This is an extension item (see <see cref="IErrorExtension" />): an error has at most one, which holds the whole list. It is
///         a public item (<see cref="IPublicErrorExtension" />): a library that builds an output from an error gets the list as plain
///         values under the suggested name <c>errors</c>, or reads <see cref="Items" /> to build its own form of them.
///     </para>
///     <para>
///         The extension members of <see cref="ErrorDetailsExtensions" /> read and change the item of an error, e.g.,
///         <c>error.WithErrorDetail("#/email", "The email is required.")</c> and <c>error.GetErrorDetails()</c>.
///     </para>
///     <para>The item is immutable.</para>
/// </remarks>
public sealed class ErrorDetails : IPublicErrorExtension<ErrorDetails>
{
    #region fields

    // Immutable for everything that can read the item: only a builder that is its only owner adds to the list (see ErrorBuilder.GetWritable).
    private readonly List<ErrorDetail> _items;
    private readonly ReadOnlyCollection<ErrorDetail> _readOnlyItems;

    #endregion

    #region constructors

    private ErrorDetails(List<ErrorDetail> items)
    {
        _items = items;
        _readOnlyItems = new ReadOnlyCollection<ErrorDetail>(items);
    }

    #endregion

    /// <summary>
    ///     The item without error details.
    /// </summary>
    public static ErrorDetails Empty { get; } = new([]);

    /// <summary>
    ///     The error details, in the order in which they were added.
    /// </summary>
    public IReadOnlyList<ErrorDetail> Items => _readOnlyItems;

    /// <summary>
    ///     Returns a copy of the item with the <paramref name="errorDetail" /> at the end.
    /// </summary>
    /// <param name="errorDetail">The error detail to add.</param>
    /// <returns>A new item with the error detail.</returns>
    /// <exception cref="ArgumentNullException">If the <paramref name="errorDetail" /> is <see langword="null" />.</exception>
    public ErrorDetails With(ErrorDetail errorDetail)
    {
        ArgumentNullException.ThrowIfNull(errorDetail);

        var copy = CopyOf(this);
        copy.Add(errorDetail);

        return copy;
    }

    /// <summary>
    ///     Adds an error detail in place. Only for an item whose only owner is a builder (see <see cref="ErrorBuilder.GetWritable{T}" />).
    /// </summary>
    internal void Add(ErrorDetail errorDetail)
    {
        _items.Add(errorDetail);
    }

    /// <summary>
    ///     Creates an item with the error details of the <paramref name="source" />, which it shares no list with, and with room for one
    ///     more.
    /// </summary>
    internal static ErrorDetails CopyOf(ErrorDetails? source)
    {
        var count = source?._items.Count ?? 0;
        var items = new List<ErrorDetail>(count + 1);

        if (source is not null)
            items.AddRange(source._items);

        return new ErrorDetails(items);
    }

    #region serialization

    /// <summary>
    ///     Returns the error details as plain values.
    /// </summary>
    /// <remarks>
    ///     A library that builds its own form of the error details (e.g., a dictionary of the messages of each property) reads
    ///     <see cref="Items" /> instead; one that does not know the type of the item writes this list under the suggested name
    ///     (<see cref="MemberName" />).
    /// </remarks>
    /// <returns>
    ///     A read-only list with a read-only dictionary for each error detail, which has its <c>detail</c>, its <c>pointer</c> if it has
    ///     one, and its <c>detailTemplated</c> (with <c>templateId</c> and <c>params</c>) if it has one.
    /// </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public IReadOnlyList<IReadOnlyDictionary<string, object?>> GetValue()
    {
        return ErrorDetailsSerializer.ToPlainList(_items);
    }

    /// <inheritdoc />
    object? IPublicErrorExtension.GetValue()
    {
        return GetValue();
    }

    /// <summary>
    ///     The name that the item suggests for its value: <c>errors</c> (<see cref="ProblemDetailsMembers.Errors" />).
    /// </summary>
    public static string MemberName => ProblemDetailsMembers.Errors;

    /// <summary>
    ///     Reads an item from the text that <see cref="Write" /> returned.
    /// </summary>
    /// <param name="value">The written text: a JSON array.</param>
    /// <param name="item">
    ///     The item, or <see langword="null" /> if the <paramref name="value" /> is not a JSON array of error details, or has a text that is
    ///     not valid Unicode (e.g., a lone surrogate).
    /// </param>
    /// <returns><see langword="true" /> if the item was read; otherwise, <see langword="false" />. This method never throws.</returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static bool TryRead(string? value, [NotNullWhen(true)] out ErrorDetails? item)
    {
        item = ErrorDetailsSerializer.TryRead(value, out var items)
            ? new ErrorDetails(items)
            : null;

        return item is not null;
    }

    /// <summary>
    ///     Reads an item from the value that <see cref="GetValue" /> returned, e.g., the member <c>errors</c> of a response.
    /// </summary>
    /// <remarks>
    ///     The value has to be a list. An entry that has no <c>detail</c> is left out, and so is a <c>pointer</c> or a
    ///     <c>detailTemplated</c> that cannot be read: the response of another service is not trusted to follow the format. A
    ///     <see cref="System.Text.Json.JsonElement" /> that has a text that is not valid Unicode (e.g., a lone surrogate) is not read, nor is
    ///     a list that throws while it is enumerated.
    /// </remarks>
    /// <param name="value">The list, with plain values or JSON elements, or a <see cref="System.Text.Json.JsonElement" /> that is an array.</param>
    /// <param name="item">The item, or <see langword="null" /> if no error detail was read.</param>
    /// <returns>
    ///     <see langword="true" /> if at least one error detail was read; otherwise, <see langword="false" />. This method throws only for an
    ///     element of a disposed <see cref="System.Text.Json.JsonDocument" />.
    /// </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static bool TryReadValue(object? value, [NotNullWhen(true)] out ErrorDetails? item)
    {
        item = ErrorDetailsSerializer.TryReadValue(value, out var items)
            ? new ErrorDetails(items)
            : null;

        return item is not null;
    }

    /// <summary>
    ///     Writes the item as a text: a JSON array of the error details, in their order.
    /// </summary>
    /// <remarks>
    ///     The text is the JSON of the list that <see cref="GetValue" /> returns. An error detail is written with the names of the
    ///     format (<c>detail</c>, <c>pointer</c>, and <c>detailTemplated</c> with <c>templateId</c> and <c>params</c>). A parameter of a
    ///     template is written as JSON holds it: a number, a boolean, a text; a value of another type (e.g., an enum) is written as
    ///     its invariant text, and is a text when it is read back. A value whose <see cref="object.ToString" /> throws is written as
    ///     <see langword="null" />.
    /// </remarks>
    /// <returns>The text, which <see cref="TryRead" /> reads back.</returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public string Write()
    {
        return ErrorDetailsSerializer.Write(_items);
    }

    #endregion
}
