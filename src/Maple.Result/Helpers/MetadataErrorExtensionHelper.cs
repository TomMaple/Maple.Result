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
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Maple.Results.Helpers;

/// <summary>
///     What the extension members of <see cref="Metadata" /> and <see cref="InternalMetadata" /> share: reading the values of an error, and
///     changing those of a builder in place while the builder is the only owner of the item.
/// </summary>
internal static class MetadataErrorExtensionHelper
{
    /// <summary>
    ///     Gets the values of the item of an error; an empty dictionary if the error has no such item.
    /// </summary>
    internal static IReadOnlyDictionary<string, object?> GetValues<TItem>(Error error)
        where TItem : class, IErrorExtension<TItem>, IMetadataErrorExtension<TItem>
    {
        return error.TryGet<TItem>(out var item)
            ? item.Dictionary
            : MetadataDictionary.NoValues;
    }

    /// <summary>
    ///     Removes the value of a key, and the raw member with that name if the item is read from it; the item too, when it was its last value.
    /// </summary>
    internal static void Remove<TItem>(ErrorBuilder builder, string key)
        where TItem : class, IErrorExtension<TItem>, IMetadataErrorExtension<TItem>
    {
        RemoveRawMember<TItem>(builder, key);

        // Without an entry, the item is read from the raw members that are left, which do not have the key.
        var hasKey = builder.TryPeek<TItem>(out var current)
            && current.Dictionary.ContainsKey(key);

        if (!hasKey)
            return;

        var dictionary = GetWritableDictionary<TItem>(builder);
        dictionary.Items.Remove(key);

        // The raw members that the item did not have (they were added after it) would be read as its values if the empty item was removed.
        var isRemovable = dictionary.Count == 0
            && !builder.HasRawMembersOf<TItem>();

        if (isRemovable)
            builder.Remove<TItem>();
    }

    /// <summary>
    ///     Sets the value of a key, which takes the place of the raw member with that name if the item is read from it.
    /// </summary>
    internal static void Set<TItem>(ErrorBuilder builder, string key, object? value)
        where TItem : class, IErrorExtension<TItem>, IMetadataErrorExtension<TItem>
    {
        var dictionary = GetWritableDictionary<TItem>(builder);
        dictionary.Set(key, value);
        RemoveRawMember<TItem>(builder, key);
    }

    /// <summary>
    ///     Sets the values of the keys of a sequence, all of them or, when a key is <see langword="null" />, none. Each takes the place of the
    ///     raw member with that name if the item is read from it.
    /// </summary>
    internal static void SetAll<TItem>(ErrorBuilder builder, IEnumerable<KeyValuePair<string, object?>> metadata, string parameterName)
        where TItem : class, IErrorExtension<TItem>, IMetadataErrorExtension<TItem>
    {
        var entries = metadata.ToArray();

        foreach (var (key, _) in entries)
            ThrowIfNullKey(key, parameterName);

        if (entries.Length == 0)
            return;

        var dictionary = GetWritableDictionary<TItem>(builder);

        foreach (var (key, value) in entries)
        {
            dictionary.Set(key, value);
            RemoveRawMember<TItem>(builder, key);
        }
    }

    /// <inheritdoc cref="SetAll{TItem}(ErrorBuilder, IEnumerable{KeyValuePair{string, object}}, string)" />
    internal static void SetAll<TItem>(ErrorBuilder builder, ReadOnlySpan<(string Key, object? Value)> metadata, string parameterName)
        where TItem : class, IErrorExtension<TItem>, IMetadataErrorExtension<TItem>
    {
        foreach (var (key, _) in metadata)
            ThrowIfNullKey(key, parameterName);

        if (metadata.IsEmpty)
            return;

        var dictionary = GetWritableDictionary<TItem>(builder);

        foreach (var (key, value) in metadata)
        {
            dictionary.Set(key, value);
            RemoveRawMember<TItem>(builder, key);
        }
    }

    /// <summary>
    ///     Sets the value of a key, unless the item of the builder, as it would be read from the built error, has the key.
    /// </summary>
    internal static bool TryAdd<TItem>(ErrorBuilder builder, string key, object? value)
        where TItem : class, IErrorExtension<TItem>, IMetadataErrorExtension<TItem>
    {
        var hasKey = builder.TryPeek<TItem>(out var current)
            && current.Dictionary.ContainsKey(key);

        if (hasKey)
            return false;

        Set<TItem>(builder, key, value);

        return true;
    }

    /// <summary>
    ///     Reads the value of a key of the item of an error as a <typeparamref name="T" />: the value itself if it is one, and otherwise
    ///     what the value converts to (see <see cref="MetadataValue.TryGet{T}" />).
    /// </summary>
    internal static bool TryGet<TItem, T>(Error error, string key, [MaybeNullWhen(false)] out T value)
        where TItem : class, IErrorExtension<TItem>, IMetadataErrorExtension<TItem>
    {
        var dictionary = GetValues<TItem>(error);
        dictionary.TryGetValue(key, out var stored);

        if (stored is T typed)
        {
            value = typed;
            return true;
        }

        // A value of another type is read as it would be after the error was written and read. Nothing is read from a missing value or
        // from a null, which converts to a value that holds nothing.
        if (MetadataValue.TryFromObject(stored, out var written, conversion: MetadataConversion.Typed))
            return written.TryGet(out value);

        value = default;

        return false;
    }

    #region helper methods

    private static MetadataDictionary GetWritableDictionary<TItem>(ErrorBuilder builder)
        where TItem : class, IErrorExtension<TItem>, IMetadataErrorExtension<TItem>
    {
        var item = builder.GetWritable<TItem>(static current =>
        {
            var dictionary = current is null
                ? new MetadataDictionary()
                : current.Dictionary.Copy();

            return TItem.Create(dictionary);
        });

        return item.Dictionary;
    }

    private static void RemoveRawMember<TItem>(ErrorBuilder builder, string key)
        where TItem : class, IErrorExtension<TItem>, IMetadataErrorExtension<TItem>
    {
        if (TItem.ReadsRawMember(key))
            builder.RemoveRawMember(key);
    }

    private static void ThrowIfNullKey(string? key, string parameterName)
    {
        if (key is null)
            throw new ArgumentNullException(parameterName, "A metadata key must not be null.");
    }

    #endregion
}
