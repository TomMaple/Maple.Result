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
using System.Diagnostics.CodeAnalysis;

namespace Maple.Results;

/// <summary>
///     The metadata of an <see cref="Error" />: values that an application adds under keys of its choice, and that are part of the response
///     that tells a client about the error.
/// </summary>
/// <remarks>
///     <para>
///         This is an extension item (see <see cref="IErrorExtension" />): an error has at most one, which holds all the values. Because
///         it is a public item (<see cref="IPublicErrorExtension" />), any package that writes a response writes each value as a member of
///         the response. A value that must stay inside the service goes to <see cref="InternalMetadata" /> instead.
///     </para>
///     <para>
///         The extension members of <see cref="MetadataExtensions" /> read and change the item of an error, e.g.,
///         <c>error.WithMetadata("limit", 100)</c> and <c>error.TryGetMetadata&lt;int&gt;("limit", out var limit)</c>.
///     </para>
///     <para>
///         A key is found whatever its case, and a key that differs only in case from a stored one replaces it, with its spelling. No key
///         is rejected, so that adding a value never throws while a failure is handled: a package that writes a response leaves out a
///         member that the response cannot have (e.g., a blank key, or the name of a standard member such as <c>type</c>).
///     </para>
///     <para>The item is immutable.</para>
/// </remarks>
public sealed partial class Metadata : IPublicErrorExtension<Metadata>
{
    #region fields

    private readonly MetadataDictionary _values;

    #endregion

    #region constructors

    private Metadata(MetadataDictionary values)
    {
        _values = values;
    }

    #endregion

    /// <summary>
    ///     The item without values.
    /// </summary>
    public static Metadata Empty { get; } = new(MetadataDictionary.NoValues);

    /// <summary>
    ///     The values by their keys. A key is found whatever its case.
    /// </summary>
    public IReadOnlyDictionary<string, MetadataValue> Values => _values;

    /// <summary>
    ///     Returns the values as the members of a response: each value under its key, as a plain value.
    /// </summary>
    /// <returns>
    ///     The members. A value is <see langword="null" />, a <see cref="bool" />, a <see cref="string" />, a number (a
    ///     <see cref="long" />, or the first of <see cref="ulong" />, <see cref="decimal" /> and <see cref="double" /> that holds it), a
    ///     read-only list or a read-only dictionary of such values.
    /// </returns>
    public IReadOnlyDictionary<string, object?> GetMembers()
    {
        return _values.ToPlainMembers();
    }
    /// <summary>
    ///     Reads an item from the text that <see cref="Write" /> returned.
    /// </summary>
    /// <param name="value">The written text: a JSON object.</param>
    /// <param name="item">The item, or <see langword="null" /> if the <paramref name="value" /> is not a JSON object.</param>
    /// <returns><see langword="true" /> if the item was read; otherwise, <see langword="false" />. This method never throws.</returns>
    public static bool TryRead(string? value, [NotNullWhen(true)] out Metadata? item)
    {
        item = MetadataDictionary.TryRead(value, out var values)
            ? new Metadata(values)
            : null;

        return item is not null;
    }

    /// <summary>
    ///     Reads an item from the members of a response that no other code has read: each member becomes a value.
    /// </summary>
    /// <param name="members">The members, with plain values or JSON elements.</param>
    /// <param name="item">The item, or <see langword="null" /> if no member was read.</param>
    /// <returns>
    ///     <see langword="true" /> if at least one member was read; otherwise, <see langword="false" />. A member whose value a
    ///     <see cref="MetadataValue" /> cannot hold is left out.
    /// </returns>
    /// <exception cref="ArgumentNullException">If <paramref name="members" /> is <see langword="null" />.</exception>
    public static bool TryReadMembers(IReadOnlyDictionary<string, object?> members, [NotNullWhen(true)] out Metadata? item)
    {
        ArgumentNullException.ThrowIfNull(members);

        item = MetadataDictionary.TryReadMembers(members, out var values)
            ? new Metadata(values)
            : null;

        return item is not null;
    }
    /// <summary>
    ///     Returns a copy of the item with the <paramref name="value" /> under the <paramref name="key" />.
    /// </summary>
    /// <param name="key">
    ///     The key. A key that differs only in case from a stored one replaces it, with its spelling. Any key is stored, also one that a
    ///     response cannot have.
    /// </param>
    /// <param name="value">The value.</param>
    /// <returns>A new item with the value.</returns>
    /// <exception cref="ArgumentNullException">If the <paramref name="key" /> is <see langword="null" />.</exception>
    public Metadata With(string key, MetadataValue value)
    {
        ArgumentNullException.ThrowIfNull(key);

        var values = _values.Copy();
        values.Set(key, value);

        return new Metadata(values);
    }

    /// <summary>
    ///     Returns a copy of the item without the value of the <paramref name="key" />.
    /// </summary>
    /// <param name="key">The key, which is found whatever its case.</param>
    /// <returns>A new item without the value, or this item if it has no value under the <paramref name="key" />.</returns>
    /// <exception cref="ArgumentNullException">If the <paramref name="key" /> is <see langword="null" />.</exception>
    public Metadata Without(string key)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (!_values.ContainsKey(key))
            return this;

        var values = _values.Copy();
        values.Items.Remove(key);

        return new Metadata(values);
    }

    /// <summary>
    ///     Writes the item as a text: a JSON object of the values, in the ordinal order of their keys.
    /// </summary>
    /// <remarks>
    ///     Items with the same keys (in the same spelling) and values write the same text, whatever the order in which the values were
    ///     added, so they are equal as extension items of an <see cref="Error" />.
    /// </remarks>
    /// <returns>The text, which <see cref="TryRead" /> reads back.</returns>
    public string Write()
    {
        return _values.Write();
    }
}
