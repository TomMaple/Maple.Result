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
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace Maple.Results;

/// <summary>
///     The internal metadata of an <see cref="Error" />: values that an application adds under keys of its choice for its own code and its
///     logs, and that never reach a response.
/// </summary>
/// <remarks>
///     <para>
///         This is an extension item (see <see cref="IErrorExtension" />): an error has at most one, which holds all the values. Because
///         it is not a public item (<see cref="IPublicErrorExtension" />), no package writes it to a response. A value that a client may
///         see goes to <see cref="Metadata" /> instead.
///     </para>
///     <para>
///         The extension members of <see cref="InternalMetadataExtensions" /> read and change the item of an error, e.g.,
///         <c>error.WithInternalMetadata("upstreamStatus", 502)</c>.
///     </para>
///     <para>
///         A key is found whatever its case, and a key that differs only in case from a stored one replaces it, with its spelling. No key
///         is rejected, so that adding a value never throws while a failure is handled.
///     </para>
///     <para>
///         A value is stored as it is given, whatever its type, and it is the caller who keeps it unchanged: the item does not copy
///         it. These types are written, to a response and to the text of the item: <see langword="null" />, a <see cref="string" />, a
///         <see cref="bool" />, a <see cref="char" />, the numeric types, <see cref="DateTimeOffset" />, <see cref="DateTime" />,
///         <see cref="DateOnly" />, <see cref="TimeOnly" />, <see cref="TimeSpan" />, <see cref="Guid" />, a
///         <see cref="System.Text.Json.JsonElement" />, and a list or a dictionary with text keys of such values (any
///         <see cref="System.Collections.IEnumerable" /> or <see cref="System.Collections.IDictionary" />, which is enumerated when
///         the item is written). An enum is written too. A value of another type is written when its type is in the
///         <see cref="MetadataTypeRegistry" /> that the writer passes; otherwise, it stays in the process: it is left out when the item
///         is written, and so is a list or a dictionary that holds one, that is nested deeper than 64 levels, or that throws while it
///         is enumerated. An element of a disposed <see cref="System.Text.Json.JsonDocument" /> throws an
///         <see cref="ObjectDisposedException" />.
///     </para>
///     <para>
///         The text of the item has the type of each value (see <see cref="Write()" />), so another .NET process reads a value as the
///         type that it had, a list as a read-only list and a dictionary as a read-only dictionary.
///     </para>
///     <para>
///         Two items are equal when they have equal values under the same keys, in the same spelling and in any order. Values are
///         compared with <see cref="object.Equals(object)" />, so the <see cref="int" /> <c>100</c> is not equal to the
///         <see cref="long" /> <c>100</c>. Lists (any <see cref="System.Collections.ICollection" />) are compared by their count and
///         then element by element in their order, and dictionaries by their count and then by the value of each key.
///         The keys of a dictionary are compared with their spelling too, whatever its comparer.
///     </para>
///     <para>The item is immutable: a change returns a new item.</para>
/// </remarks>
public sealed partial class InternalMetadata : IErrorExtension<InternalMetadata>, IEquatable<InternalMetadata>
{
    #region fields

    private readonly MetadataDictionary _values;

    #endregion

    #region constructors

    private InternalMetadata(MetadataDictionary dictionary)
    {
        _values = dictionary;
    }

    #endregion

    /// <summary>
    ///     The item without values.
    /// </summary>
    public static InternalMetadata Empty { get; } = new(MetadataDictionary.NoValues);

    /// <summary>
    ///     The values by their keys, as they were given. A key is found whatever its case.
    /// </summary>
    public IReadOnlyDictionary<string, object?> Values => _values;

    /// <summary>
    ///     Determines whether the <paramref name="other" /> item has equal values under the same keys.
    /// </summary>
    /// <param name="other">The item to compare with.</param>
    /// <returns><see langword="true" /> if the items are equal; otherwise, <see langword="false" />.</returns>
    public bool Equals([NotNullWhen(true)] InternalMetadata? other)
    {
        return other is not null
            && _values.HasSameValues(other._values);
    }

    /// <summary>
    ///     Determines whether the <paramref name="obj" /> is an item with equal values under the same keys.
    /// </summary>
    /// <param name="obj">The object to compare with.</param>
    /// <returns><see langword="true" /> if the <paramref name="obj" /> is an equal item; otherwise, <see langword="false" />.</returns>
    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        return Equals(obj as InternalMetadata);
    }

    /// <summary>
    ///     Returns the hash code of the item, which is the same for equal items.
    /// </summary>
    /// <returns>The hash code.</returns>
    public override int GetHashCode()
    {
        return _values.GetValuesHashCode();
    }

    /// <summary>
    ///     Returns a copy of the item with the <paramref name="value" /> under the <paramref name="key" />.
    /// </summary>
    /// <param name="key">
    ///     The key. A key that differs only in case from a stored one replaces it, with its spelling. Any key is stored, also one that a
    ///     response cannot have.
    /// </param>
    /// <param name="value">The value, of any type. It is stored as it is.</param>
    /// <returns>A new item with the value.</returns>
    /// <exception cref="ArgumentNullException">If the <paramref name="key" /> is <see langword="null" />.</exception>
    public InternalMetadata With(string key, object? value)
    {
        ArgumentNullException.ThrowIfNull(key);

        var dictionary = _values.Copy();
        dictionary.Set(key, value);

        return new InternalMetadata(dictionary);
    }

    /// <summary>
    ///     Returns a copy of the item without the value of the <paramref name="key" />.
    /// </summary>
    /// <param name="key">The key, which is found whatever its case.</param>
    /// <returns>A new item without the value, or this item if it has no value under the <paramref name="key" />.</returns>
    /// <exception cref="ArgumentNullException">If the <paramref name="key" /> is <see langword="null" />.</exception>
    public InternalMetadata Without(string key)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (!_values.ContainsKey(key))
            return this;

        var dictionary = _values.Copy();
        dictionary.Items.Remove(key);

        return new InternalMetadata(dictionary);
    }

    #region serialization

    /// <summary>
    ///     Reads an item from the text that <see cref="Write()" /> returned.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         A value that was written with its type is read as that type, e.g., an <see cref="int" /> as an <see cref="int" /> and a
    ///         <see cref="DateOnly" /> as a <see cref="DateOnly" />. A list is read as a read-only list, and a dictionary as a read-only
    ///         dictionary with text keys.
    ///     </para>
    ///     <para>
    ///         A text of plain JSON is read too. A number without a type is a <see cref="long" />, or the first of <see cref="ulong" />,
    ///         <see cref="decimal" /> and <see cref="double" /> that holds it. A value with the name of a type that is not known here
    ///         (e.g., an enum or a type of an application), or with a text that its type cannot read, is an
    ///         <see cref="UnresolvedMetadataValue" />, which is written back unchanged.
    ///     </para>
    /// </remarks>
    /// <param name="value">The written text: a JSON object.</param>
    /// <param name="item">
    ///     The item, or <see langword="null" /> if the <paramref name="value" /> is not a JSON object, has a text or a name that is not valid
    ///     Unicode (e.g., a lone surrogate), or is nested deeper than an item writes.
    /// </param>
    /// <returns><see langword="true" /> if the item was read; otherwise, <see langword="false" />. This method never throws.</returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static bool TryRead(string? value, [NotNullWhen(true)] out InternalMetadata? item)
    {
        item = MetadataDictionary.TryRead(value, out var dictionary)
            ? new InternalMetadata(dictionary)
            : null;

        return item is not null;
    }

    /// <summary>
    ///     Reads an item from the text that <see cref="Write(MetadataTypeRegistry)" /> returned, with the values of the registered types.
    /// </summary>
    /// <remarks>
    ///     A value of a registered type is read as that type. The other values are read as <see cref="TryRead(string, out InternalMetadata)" />
    ///     reads them: one whose type is not known, or whose text its type cannot read, is an <see cref="UnresolvedMetadataValue" />.
    /// </remarks>
    /// <param name="value">The written text: a JSON object.</param>
    /// <param name="registry">The registered types. The registry becomes read-only.</param>
    /// <param name="item">
    ///     The item, or <see langword="null" /> if the <paramref name="value" /> is not a JSON object, has a text or a name that is not valid
    ///     Unicode (e.g., a lone surrogate), or is nested deeper than an item writes.
    /// </param>
    /// <returns><see langword="true" /> if the item was read; otherwise, <see langword="false" />.</returns>
    /// <exception cref="ArgumentNullException">If the <paramref name="registry" /> is <see langword="null" />.</exception>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static bool TryRead(string? value, MetadataTypeRegistry registry, [NotNullWhen(true)] out InternalMetadata? item)
    {
        ArgumentNullException.ThrowIfNull(registry);

        registry.MakeReadOnly();

        item = MetadataDictionary.TryRead(value, out var dictionary, registry)
            ? new InternalMetadata(dictionary)
            : null;

        return item is not null;
    }

    /// <summary>
    ///     Writes the item as a text: a JSON object of the values, in the ordinal order of their keys.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         The text has the type of each value, so that <see cref="TryRead(string, out InternalMetadata)" /> gives values of the same types,
    ///         also in another .NET process. A <see langword="null" />, a <see cref="string" /> and a <see cref="bool" /> are written as JSON holds them, a
    ///         list as an array and a dictionary as an object. A character, a number, a date, a time, a duration and an identifier are written as an object
    ///         with the full name of the type and the text of the value in one invariant format, e.g., <c>{"$type":"System.DateOnly","$text":"2026-12-18"}</c>.
    ///         So is an enum, with its name as the text.
    ///     </para>
    ///     <para>
    ///         A dictionary that has the key <c>$type</c> or <c>$members</c> is written as <c>{"$members":{…}}</c>, so that it is not read
    ///         as a value with its type. A <see cref="System.Text.Json.JsonElement" /> is written as its JSON, without types; one with a text or a
    ///         name that is not valid Unicode (e.g., a lone surrogate) is left out. A value of a type that is not written is left out.
    ///     </para>
    /// </remarks>
    /// <returns>The text, which <see cref="TryRead(string, out InternalMetadata)" /> reads back as the same values.</returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public string Write()
    {
        return _values.Write(MetadataConversion.Typed);
    }

    /// <summary>
    ///     Writes the item as a text, as <see cref="Write()" /> does, also with the values of the registered types.
    /// </summary>
    /// <remarks>
    ///     A value of a registered type is written with the name of its type and its text, e.g.,
    ///     <c>{"$type":"MyApp.Money","$text":"12.50 CAD"}</c>; the text of a type that was registered with its JSON type information is its
    ///     JSON. A value of a type that is neither built in nor registered is left out, as is one whose function throws.
    /// </remarks>
    /// <param name="registry">The registered types. The registry becomes read-only.</param>
    /// <returns>The text, which <see cref="TryRead(string, MetadataTypeRegistry, out InternalMetadata)" /> reads back as the same values.</returns>
    /// <exception cref="ArgumentNullException">If the <paramref name="registry" /> is <see langword="null" />.</exception>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public string Write(MetadataTypeRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);

        registry.MakeReadOnly();
        var conversion = new MetadataConversion(true, registry);

        return _values.Write(conversion);
    }

    #endregion
}
