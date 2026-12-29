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
using System.Text.Json;

namespace Maple.Results;

/// <summary>
///     The metadata of an <see cref="Error" />: values that an application adds under keys of its choice, and that are part of the response
///     that tells a client about the error.
/// </summary>
/// <remarks>
///     <para>
///         This is an extension item (see <see cref="IErrorExtension" />): an error has at most one, which holds all the values. It is
///         a public item (<see cref="IPublicErrorExtension" />): a package that writes problem details writes each value as a member of
///         the response, under its key, and a library that does not know the type writes the values as one dictionary under the
///         suggested name <c>metadata</c>. A value that must stay inside the service goes to <see cref="InternalMetadata" /> instead.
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
///     <para>
///         A value is stored as it is given, whatever its type, and it is the caller who keeps it unchanged: the item does not copy
///         it. These types are written, to a response and to the text of the item: <see langword="null" />, a <see cref="string" />, a
///         <see cref="bool" />, a <see cref="char" />, the numeric types, <see cref="DateTimeOffset" />, <see cref="DateTime" />,
///         <see cref="DateOnly" />, <see cref="TimeOnly" />, <see cref="TimeSpan" />, <see cref="Guid" />, a
///         <see cref="JsonElement" />, and a list or a dictionary with text keys of such values (any
///         <see cref="System.Collections.IEnumerable" /> or <see cref="System.Collections.IDictionary" />, which is enumerated when
///         the item is written). An enum is written too. A value of another type is written when its type is in the
///         <see cref="MetadataTypeRegistry" /> that the writer passes; otherwise, it stays in the process: it is left out when the item
///         is written, and so is a list or a dictionary that holds one, that is nested deeper than 64 levels, or that throws while it
///         is enumerated. An element of a disposed <see cref="JsonDocument" /> throws an <see cref="ObjectDisposedException" />.
///     </para>
///     <para>
///         The text of the item has the type of each value (see <see cref="Write()" />), so another .NET process reads a value as the
///         type that it had, a list as a read-only list and a dictionary as a read-only dictionary. A response has no types: a value that
///         is read from one is a plain value (see <see cref="TryReadValue" />).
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
public sealed partial class Metadata : IPublicErrorExtension<Metadata>, IEquatable<Metadata>
{
    #region fields

    private readonly MetadataDictionary _values;

    #endregion

    #region constructors

    private Metadata(MetadataDictionary dictionary)
    {
        _values = dictionary;
    }

    #endregion

    /// <summary>
    ///     The item without values.
    /// </summary>
    public static Metadata Empty { get; } = new(MetadataDictionary.NoValues);

    /// <summary>
    ///     The values by their keys, as they were given. A key is found whatever its case.
    /// </summary>
    public IReadOnlyDictionary<string, object?> Values => _values;

    /// <summary>
    ///     Determines whether the <paramref name="other" /> item has equal values under the same keys.
    /// </summary>
    /// <param name="other">The item to compare with.</param>
    /// <returns><see langword="true" /> if the items are equal; otherwise, <see langword="false" />.</returns>
    public bool Equals([NotNullWhen(true)] Metadata? other)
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
        return Equals(obj as Metadata);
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
    public Metadata With(string key, object? value)
    {
        ArgumentNullException.ThrowIfNull(key);

        var dictionary = _values.Copy();
        dictionary.Set(key, value);

        return new Metadata(dictionary);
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

        var dictionary = _values.Copy();
        dictionary.Items.Remove(key);

        return new Metadata(dictionary);
    }

    #region serialization

    /// <summary>
    ///     Returns the values as plain values, each under its key. A value of a type that is not written is left out.
    /// </summary>
    /// <remarks>
    ///     A package that writes problem details writes each entry as a member of the response; a library that does not know the type of
    ///     the item writes the dictionary under the suggested name (<see cref="MemberName" />).
    /// </remarks>
    /// <returns>
    ///     The values. A value is <see langword="null" />, a <see cref="bool" />, a <see cref="string" />, a number (a
    ///     <see cref="long" />, or the first of <see cref="ulong" />, <see cref="decimal" /> and <see cref="double" /> that holds it), a
    ///     read-only list or a read-only dictionary of such values. A character, a date, a time, a duration and an identifier are a
    ///     <see cref="string" /> in one invariant format, and an enum is its number.
    /// </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public IReadOnlyDictionary<string, object?> GetValue()
    {
        return _values.ToPlainMembers(MetadataConversion.Plain);
    }

    /// <summary>
    ///     Returns the values as plain values, each under its key, also those of the registered types.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         A value of a type that was registered with its JSON type information is the plain value of its JSON (e.g., a read-only
    ///         dictionary), and a value of any other registered type is its text. A value of a type that is neither built in nor registered
    ///         is left out, as is one whose function or converter throws.
    ///     </para>
    ///     <para>
    ///         An enum is written as the <paramref name="options" /> say, e.g., as a text with a
    ///         <see cref="System.Text.Json.Serialization.JsonStringEnumConverter" />. It is its number when there are no options, or when
    ///         they have no information for its type (e.g., under Native AOT). Options without a
    ///         <see cref="JsonSerializerOptions.TypeInfoResolver" /> get the default one and become read-only, as when a
    ///         <see cref="JsonSerializer" /> uses them.
    ///     </para>
    /// </remarks>
    /// <param name="registry">The registered types. The registry becomes read-only.</param>
    /// <param name="options">The options of the host that writes the response.</param>
    /// <returns>The values, as <see cref="GetValue()" /> returns them.</returns>
    /// <exception cref="ArgumentNullException">If the <paramref name="registry" /> is <see langword="null" />.</exception>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public IReadOnlyDictionary<string, object?> GetValue(MetadataTypeRegistry registry, JsonSerializerOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(registry);

        registry.MakeReadOnly();
        var conversion = new MetadataConversion(false, registry, options);

        return _values.ToPlainMembers(conversion);
    }

    /// <inheritdoc />
    object? IPublicErrorExtension.GetValue()
    {
        return GetValue();
    }

    /// <summary>
    ///     The name that the item suggests for its value: <c>metadata</c>.
    /// </summary>
    /// <remarks>
    ///     A package that writes problem details does not use it: it writes each value as a member of the response, under its key.
    /// </remarks>
    public static string MemberName => "metadata";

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
    public static bool TryRead(string? value, [NotNullWhen(true)] out Metadata? item)
    {
        item = MetadataDictionary.TryRead(value, out var dictionary)
            ? new Metadata(dictionary)
            : null;

        return item is not null;
    }

    /// <summary>
    ///     Reads an item from the text that <see cref="Write(MetadataTypeRegistry)" /> returned, with the values of the registered types.
    /// </summary>
    /// <remarks>
    ///     A value of a registered type is read as that type. The other values are read as <see cref="TryRead(string, out Metadata)" />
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
    public static bool TryRead(string? value, MetadataTypeRegistry registry, [NotNullWhen(true)] out Metadata? item)
    {
        ArgumentNullException.ThrowIfNull(registry);

        registry.MakeReadOnly();

        item = MetadataDictionary.TryRead(value, out var dictionary, registry)
            ? new Metadata(dictionary)
            : null;

        return item is not null;
    }

    /// <summary>
    ///     Reads an item from the value that <see cref="GetValue()" /> returned: each entry becomes a plain value (see
    ///     <see cref="TryRead(string, out Metadata)" />).
    /// </summary>
    /// <param name="value">
    ///     A dictionary with text keys of plain values or JSON elements, or a <see cref="JsonElement" /> that is an object.
    /// </param>
    /// <param name="item">The item, or <see langword="null" /> if no entry was read.</param>
    /// <returns>
    ///     <see langword="true" /> if at least one entry was read; otherwise, <see langword="false" />. An entry whose value is of a type
    ///     that is not written, has a text that is not valid Unicode (e.g., a lone surrogate), or is a collection that throws while it is
    ///     enumerated, is left out. This method throws only for an element of a disposed <see cref="JsonDocument" />.
    /// </returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static bool TryReadValue(object? value, [NotNullWhen(true)] out Metadata? item)
    {
        item = MetadataDictionary.TryReadValue(value, out var dictionary)
            ? new Metadata(dictionary)
            : null;

        return item is not null;
    }

    /// <summary>
    ///     Writes the item as a text: a JSON object of the values, in the ordinal order of their keys.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         The text has the type of each value, so that <see cref="TryRead(string, out Metadata)" /> gives values of the same types, also in another .NET
    ///         process. A <see langword="null" />, a <see cref="string" /> and a <see cref="bool" /> are written as JSON holds them, a list
    ///         as an array and a dictionary as an object. A character, a number, a date, a time, a duration and an identifier are written
    ///         as an object with the full name of the type and the text of the value in one invariant format, e.g.,
    ///         <c>{"$type":"System.DateOnly","$text":"2026-12-18"}</c>. So is an enum, with its name as the text.
    ///     </para>
    ///     <para>
    ///         A dictionary that has the key <c>$type</c> or <c>$members</c> is written as <c>{"$members":{…}}</c>, so that it is not read
    ///         as a value with its type. A <see cref="JsonElement" /> is written as its JSON, without types; one with a text or a
    ///         name that is not valid Unicode (e.g., a lone surrogate) is left out. A value of a type that is not written is left out.
    ///     </para>
    /// </remarks>
    /// <returns>The text, which <see cref="TryRead(string, out Metadata)" /> reads back as the same values.</returns>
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
    /// <returns>The text, which <see cref="TryRead(string, MetadataTypeRegistry, out Metadata)" /> reads back as the same values.</returns>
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
