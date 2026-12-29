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
using System.Text;
using System.Text.Json;

namespace Maple.Results.Helpers;

/// <summary>
///     Content-based (order-independent) equality and hashing for string-keyed dictionaries, and their text representation.
/// </summary>
/// <remarks>
///     The methods enumerate <see cref="ImmutableStringDictionary.Items" /> directly: its struct enumerator allocates nothing, while an
///     enumerator obtained through an interface is allocated on the heap on every call.
/// </remarks>
internal static class DictionaryHelper
{
    /// <summary>
    ///     Appends the entries of the dictionary to the <paramref name="builder" /> as <c>{ key = value, … }</c> (<c>{}</c> when empty),
    ///     in the style of the compiler-generated <c>ToString</c> of a record. A value whose <c>ToString</c> throws has no text.
    /// </summary>
    internal static void Append(StringBuilder builder, ImmutableStringDictionary dictionary)
    {
        if (dictionary.Count == 0)
        {
            builder.Append("{}");
            return;
        }

        builder.Append("{ ");

        var first = true;
        foreach (var pair in dictionary.Items)
        {
            if (!first)
                builder.Append(", ");

            var text = pair.Value is JsonElement element
                ? JsonElementHelper.ToText(element)
                : ToText(pair.Value);

            builder.Append(pair.Key).Append(" = ").Append(text);
            first = false;
        }

        builder.Append(" }");
    }

    /// <summary>
    ///     Determines whether two dictionaries contain the same keys with equal values, regardless of order.
    /// </summary>
    /// <remarks>
    ///     The keys are compared with their spelling (ordinally), though the dictionaries look them up ignoring case: <c>traceId</c> and
    ///     <c>TraceId</c> are serialized differently, and <see cref="GetHashCode" /> hashes the spelling (#349).
    /// </remarks>
    internal static bool Equal(ImmutableStringDictionary? left, ImmutableStringDictionary? right)
    {
        if (ReferenceEquals(left, right))
            return true;

        if (left is null
            || right is null
            || left.Count != right.Count)
        {
            return false;
        }

        var rightLookup = right.Items.GetAlternateLookup<ReadOnlySpan<char>>();
        foreach (var pair in left.Items)
        {
            var isFound = rightLookup.TryGetValue(pair.Key, out var rightKey, out var value);
            if (!isFound
                || !string.Equals(pair.Key, rightKey, StringComparison.Ordinal)
                || !Equals(pair.Value, value))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    ///     Returns an order-independent hash code of the dictionary entries, consistent with <see cref="Equal" />.
    /// </summary>
    internal static int GetHashCode(ImmutableStringDictionary dictionary)
    {
        // Combine the entries in an order-independent way, since a dictionary is unordered.
        var hashCode = 0;
        foreach (var pair in dictionary.Items)
            hashCode ^= HashCode.Combine(pair.Key, pair.Value);

        return hashCode;
    }

    #region helper methods

    private static string? ToText(object? value)
    {
        try
        {
            return value?.ToString();
        }
        catch (Exception)
        {
            // The method is code of the application, and an error is printed while a failure is handled.
            return null;
        }
    }

    #endregion
}
