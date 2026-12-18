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

namespace Maple.Results.Helpers;

/// <summary>
///     The values of a metadata item by their keys, which are compared ignoring case. It is read-only for everything that gets it as a
///     dictionary; the item that owns it changes <see cref="Items" /> only while a builder is its only owner.
/// </summary>
internal sealed class MetadataDictionary : ReadOnlyDictionary<string, MetadataValue>
{
    #region consts

    internal static readonly StringComparer KeyComparer = StringComparer.OrdinalIgnoreCase;

    internal static readonly MetadataDictionary NoValues = new();

    #endregion

    #region constructors

    internal MetadataDictionary()
        : this(new Dictionary<string, MetadataValue>(KeyComparer))
    {
    }

    private MetadataDictionary(Dictionary<string, MetadataValue> items)
        : base(items)
    {
        Items = items;
    }

    #endregion

    internal Dictionary<string, MetadataValue> Items { get; }

    /// <summary>
    ///     Creates a copy that shares nothing with this dictionary.
    /// </summary>
    internal MetadataDictionary Copy()
    {
        var items = new Dictionary<string, MetadataValue>(Items, KeyComparer);

        return new MetadataDictionary(items);
    }

    /// <summary>
    ///     Sets the value of a key. A key that differs only in case from a stored one replaces it, with its spelling.
    /// </summary>
    internal void Set(string key, MetadataValue value)
    {
        // The indexer would keep the spelling of the stored key, so the entry is removed first.
        Items.Remove(key);
        Items.Add(key, value);
    }

    /// <summary>
    ///     Returns the values as plain values (see <see cref="MetadataValue.ToPlainValue" />).
    /// </summary>
    internal ImmutableStringDictionary ToPlainMembers()
    {
        var members = new Dictionary<string, object?>(Items.Count, ImmutableStringDictionary.KeyComparer);

        foreach (var (key, value) in Items)
            members[key] = value.ToPlainValue();

        return new ImmutableStringDictionary(members);
    }

    /// <summary>
    ///     Reads the values from a JSON object, as <see cref="Write" /> writes them.
    /// </summary>
    internal static bool TryRead(string? json, [NotNullWhen(true)] out MetadataDictionary? dictionary)
    {
        dictionary = null;

        var isObject = MetadataValue.TryParse(json, out var value)
            && value.Kind == MetadataValueKind.Object;

        if (!isObject)
            return false;

        value.TryGet<IReadOnlyDictionary<string, MetadataValue>>(out var members);
        dictionary = new MetadataDictionary();

        foreach (var (key, member) in members!)
            dictionary.Set(key, member);

        return true;
    }

    /// <summary>
    ///     Reads the values from members with plain values. A member whose value a <see cref="MetadataValue" /> cannot hold is left out.
    /// </summary>
    /// <returns><see langword="false" /> if no member was read.</returns>
    internal static bool TryReadMembers(IReadOnlyDictionary<string, object?> members, [NotNullWhen(true)] out MetadataDictionary? dictionary)
    {
        var read = new MetadataDictionary();

        foreach (var (key, member) in members)
        {
            if (MetadataValue.TryFromObject(member, out var value))
                read.Set(key, value);
        }

        dictionary = read.Count > 0
            ? read
            : null;

        return dictionary is not null;
    }

    /// <summary>
    ///     Writes the values as a JSON object, in the ordinal order of their keys, so that the same values have the same text whatever the
    ///     order in which they were added.
    /// </summary>
    internal string Write()
    {
        return MetadataValue.ToJson(this);
    }
}
