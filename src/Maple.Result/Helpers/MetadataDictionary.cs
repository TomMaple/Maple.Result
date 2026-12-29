// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace Maple.Results.Helpers;

/// <summary>
///     The values of a metadata item by their keys, which are compared ignoring case. The values are stored as they were given. The
///     dictionary is read-only for everything that gets it as a dictionary; the item that owns it changes <see cref="Items" /> only while
///     a builder is its only owner.
/// </summary>
internal sealed class MetadataDictionary : ReadOnlyDictionary<string, object?>
{
    #region consts

    internal static readonly StringComparer KeyComparer = StringComparer.OrdinalIgnoreCase;

    internal static readonly MetadataDictionary NoValues = new();

    #endregion

    #region constructors

    internal MetadataDictionary()
        : this(new Dictionary<string, object?>(KeyComparer))
    {
    }

    private MetadataDictionary(Dictionary<string, object?> items)
        : base(items)
    {
        Items = items;
    }

    #endregion

    internal Dictionary<string, object?> Items { get; }

    /// <summary>
    ///     Creates a copy that shares nothing with this dictionary, but the values themselves.
    /// </summary>
    internal MetadataDictionary Copy()
    {
        var items = new Dictionary<string, object?>(Items, KeyComparer);
        return new MetadataDictionary(items);
    }

    /// <summary>
    ///     Returns a hash code of the keys and the values, which is the same for dictionaries with the same values
    ///     (<see cref="HasSameValues" />).
    /// </summary>
    internal int GetValuesHashCode()
    {
        // The entries are combined with an operation whose result does not depend on their order.
        var hashCode = 0;

        foreach (var (key, value) in Items)
        {
            var valueHashCode = MetadataValueComparer.GetHashCode(value);
            hashCode ^= HashCode.Combine(key, valueHashCode);
        }

        return hashCode;
    }

    /// <summary>
    ///     Determines whether the <paramref name="other" /> dictionary has equal values (see <see cref="MetadataValueComparer" />) under
    ///     the same keys, whatever their order. The keys are compared with their spelling, though they are looked up ignoring case, as the
    ///     spelling is written.
    /// </summary>
    internal bool HasSameValues(MetadataDictionary other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (Count != other.Count)
            return false;

        var otherLookup = other.Items.GetAlternateLookup<ReadOnlySpan<char>>();

        foreach (var (key, value) in Items)
        {
            var isSame = otherLookup.TryGetValue(key, out var otherKey, out var otherValue)
                && string.Equals(key, otherKey, StringComparison.Ordinal)
                && MetadataValueComparer.Equal(value, otherValue);

            if (!isSame)
                return false;
        }

        return true;
    }

    /// <summary>
    ///     Sets the value of a key. A key that differs only in case from a stored one replaces it, with its spelling.
    /// </summary>
    internal void Set(string key, object? value)
    {
        // The indexer would keep the spelling of the stored key, so the entry is removed first.
        Items.Remove(key);
        Items.Add(key, value);
    }

    /// <summary>
    ///     Returns the values that are written as plain values (see <see cref="MetadataValue.ToPlainValue" />). A value of a type that is
    ///     not written is left out.
    /// </summary>
    internal ImmutableStringDictionary ToPlainMembers(MetadataConversion conversion)
    {
        var members = new Dictionary<string, object?>(Items.Count, ImmutableStringDictionary.KeyComparer);

        foreach (var (key, value) in Items)
        {
            if (MetadataValue.TryFromObject(value, out var written, conversion: conversion))
                members[key] = written.ToPlainValue();
        }

        return new ImmutableStringDictionary(members);
    }

    /// <summary>
    ///     Reads the values from a JSON object, as <see cref="Write" /> writes them: a value that was written with its type is read as
    ///     that type (see <see cref="MetadataValue.TryParseTypedMembers" />).
    /// </summary>
    internal static bool TryRead(string? json, [NotNullWhen(true)] out MetadataDictionary? dictionary, MetadataTypeRegistry? registry = null)
    {
        dictionary = null;

        if (!MetadataValue.TryParseTypedMembers(json, out var members, registry))
            return false;

        dictionary = new MetadataDictionary();

        foreach (var (key, value) in members)
            dictionary.Set(key, value);

        return true;
    }

    /// <summary>
    ///     Reads the values from members with plain values or JSON elements, as plain values. A member whose value is of a type that is
    ///     not written, has a text that is not valid Unicode, or is a collection that throws while it is enumerated, is left out.
    /// </summary>
    /// <returns><see langword="false" /> if no member was read, or if the members throw while they are enumerated.</returns>
    internal static bool TryReadMembers(IReadOnlyDictionary<string, object?> members, [NotNullWhen(true)] out MetadataDictionary? dictionary)
    {
        dictionary = null;

        var read = new MetadataDictionary();
        var isConverting = false;

        try
        {
            foreach (var (key, member) in members)
            {
                isConverting = true;
                var isConverted = MetadataValue.TryFromObject(member, out var value);
                isConverting = false;

                if (!isConverted)
                    continue;

                var plainValue = value.ToPlainValue();
                read.Set(key, plainValue);
            }
        }
        catch (Exception) when (!isConverting)
        {
            // Only the enumeration is covered, as in MetadataValue.TryFromObject.
            return false;
        }

        dictionary = read.Count > 0
            ? read
            : null;

        return dictionary is not null;
    }

    /// <summary>
    ///     Reads the values from a dictionary with text keys of plain values or JSON elements, or from a JSON element that is an object
    ///     (see <see cref="TryReadMembers" />).
    /// </summary>
    /// <returns><see langword="false" /> if the value is neither, or if no member was read.</returns>
    internal static bool TryReadValue(object? value, [NotNullWhen(true)] out MetadataDictionary? dictionary)
    {
        dictionary = null;

        if (value is IReadOnlyDictionary<string, object?> members)
            return TryReadMembers(members, out dictionary);

        if (value is not JsonElement { ValueKind: JsonValueKind.Object } element)
            return false;

        var count = element.GetPropertyCount();
        var properties = new Dictionary<string, object?>(count, StringComparer.Ordinal);

        foreach (var property in element.EnumerateObject())
        {
            // A name that cannot be read is left out, as a value that cannot be read is.
            if (JsonElementHelper.TryGetName(property, out var name))
                properties[name] = property.Value;
        }

        return TryReadMembers(properties, out dictionary);
    }

    /// <summary>
    ///     Writes the values as a JSON object with their types (see <see cref="MetadataValue.ToTypedJson" />), in the ordinal order of
    ///     their keys, so that the same values have the same text whatever the order in which they were added. A value of a type that is
    ///     not written is left out.
    /// </summary>
    internal string Write(MetadataConversion conversion)
    {
        var members = new Dictionary<string, MetadataValue>(Items.Count, StringComparer.Ordinal);

        foreach (var (key, value) in Items)
        {
            if (MetadataValue.TryFromObject(value, out var written, conversion: conversion))
                members[key] = written;
        }

        return MetadataValue.ToTypedJson(members);
    }
}
