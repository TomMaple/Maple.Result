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
using System.Collections;
using System.Collections.Generic;

namespace Maple.Results.Helpers;

/// <summary>
///     Equality and hashing of the values of a metadata item, which are stored as they were given.
/// </summary>
/// <remarks>
///     <para>
///         Two values are equal when <see cref="object.Equals(object)" /> says so. Collections are compared by their content instead:
///         two lists (any <see cref="ICollection" />, e.g., an array or a <see cref="List{T}" />) when they have the same count and
///         equal elements in the same order, and two dictionaries (any <see cref="IDictionary" />) when they have the same count and equal
///         values under the same keys. The keys are compared with <see cref="object.Equals(object)" /> too,
///         whatever the comparer of the dictionaries, so that the result is the same in both directions and agrees with the hash code.
///     </para>
///     <para>
///         A sequence that cannot tell its count is not enumerated, as it may be endless or give its elements only once: it is compared
///         with <see cref="object.Equals(object)" />.
///     </para>
/// </remarks>
internal static class MetadataValueComparer
{
    #region consts

    // The deepest nesting of collections that is compared by content. A deeper one, e.g., a list that holds itself, is compared with
    // Equals. It is the depth up to which a value is written (MetadataValue).
    private const int MaxDepth = 64;

    #endregion

    /// <summary>
    ///     Determines whether two values are equal.
    /// </summary>
    internal static bool Equal(object? left, object? right)
    {
        return Equal(left, right, 0);
    }

    /// <summary>
    ///     Returns the hash code of a value, which is the same for values that are equal by <see cref="Equal(object?, object?)" />.
    /// </summary>
    internal static int GetHashCode(object? value)
    {
        return GetHashCode(value, 0);
    }

    #region helper methods

    private static bool Equal(object? left, object? right, int depth)
    {
        if (ReferenceEquals(left, right))
            return true;

        if (left is null
            || right is null)
        {
            return false;
        }

        if (depth < MaxDepth)
        {
            if (left is IDictionary leftDictionary)
            {
                return right is IDictionary rightDictionary
                    && HaveSameEntries(leftDictionary, rightDictionary, depth + 1);
            }

            if (left is ICollection leftList
                && TryGetCount(leftList, out var leftCount))
            {
                return right is ICollection rightList and not IDictionary
                    && TryGetCount(rightList, out var rightCount)
                    && leftCount == rightCount
                    && HaveSameElements(leftList, rightList, depth + 1);
            }
        }

        return left.Equals(right);
    }

    private static int GetHashCode(object? value, int depth)
    {
        if (value is null)
            return 0;

        if (depth >= MaxDepth)
            return value.GetHashCode();

        return value switch
        {
            IDictionary dictionary => GetHashCodeOfEntries(dictionary, depth + 1),
            ICollection list when TryGetCount(list, out _) => GetHashCodeOfElements(list, depth + 1),
            _ => value.GetHashCode()
        };
    }

    private static int GetHashCodeOfElements(ICollection list, int depth)
    {
        var hashCode = new HashCode();

        foreach (var element in list)
        {
            var elementHashCode = GetHashCode(element, depth);
            hashCode.Add(elementHashCode);
        }

        return hashCode.ToHashCode();
    }

    private static int GetHashCodeOfEntries(IDictionary dictionary, int depth)
    {
        // The entries are combined with an operation whose result does not depend on their order.
        var hashCode = 0;

        foreach (DictionaryEntry entry in dictionary)
        {
            var valueHashCode = GetHashCode(entry.Value, depth);
            hashCode ^= HashCode.Combine(entry.Key, valueHashCode);
        }

        return hashCode;
    }

    private static bool HaveSameElements(ICollection left, ICollection right, int depth)
    {
        var rightElements = right.GetEnumerator();

        // An enumerator of a collection that is not generic may or may not have something to dispose.
        using var disposable = rightElements as IDisposable;

        foreach (var leftElement in left)
        {
            // The collections have the same count, so the other one has an element too, unless it was changed meanwhile.
            var isSame = rightElements.MoveNext()
                && Equal(leftElement, rightElements.Current, depth);

            if (!isSame)
                return false;
        }

        return true;
    }

    private static bool HaveSameEntries(IDictionary left, IDictionary right, int depth)
    {
        if (left.Count != right.Count)
            return false;

        // The right dictionary is not asked for a key of the left one: it would use its own comparer (e.g., one that ignores case), and it
        // may throw for a key of another type, as ImmutableDictionary does.
        var rightValues = new Dictionary<object, object?>(right.Count);

        foreach (DictionaryEntry entry in right)
            rightValues[entry.Key] = entry.Value;

        foreach (DictionaryEntry entry in left)
        {
            // A key that was found is removed, so that equal keys, which only a comparer of its own allows, do not find it again.
            var isSame = rightValues.Remove(entry.Key, out var rightValue)
                && Equal(entry.Value, rightValue, depth);

            if (!isSame)
                return false;
        }

        return true;
    }

    // The default ImmutableArray has no elements, not even a count, and throws when it is asked for one. It is compared with Equals.
    private static bool TryGetCount(ICollection list, out int count)
    {
        try
        {
            count = list.Count;
            return true;
        }
        catch (InvalidOperationException)
        {
            count = 0;
            return false;
        }
    }

    #endregion
}
