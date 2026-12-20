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
using System.Globalization;
using System.Text;

namespace Maple.Results.Helpers;

/// <summary>
///     Builds a JSON Pointer (<i>RFC 6901</i>) in the string form from names and array indexes, for
///     <see cref="ErrorDetail.Pointer(ReadOnlySpan{object})" />.
/// </summary>
internal static class JsonPointerBuilder
{
    /// <summary>
    ///     Returns the pointer of the <paramref name="segments" />: a <see cref="string" /> is a name, which is escaped (<c>~</c> as <c>~0</c>
    ///     first, then <c>/</c> as <c>~1</c>), and a value of a built-in integer type is an array index, written in decimal with the invariant
    ///     culture.
    /// </summary>
    /// <param name="segments">The names and the indexes, in order.</param>
    /// <param name="parameterName">The name of the parameter of the caller that holds the segments, for the exceptions.</param>
    /// <returns>The pointer, e.g., <c>/items/0/name</c>; empty when there are no segments.</returns>
    /// <exception cref="ArgumentNullException">If a segment is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException">If an index is negative.</exception>
    /// <exception cref="ArgumentException">If a segment is not a <see cref="string" /> or a built-in integer type.</exception>
    internal static string Build(ReadOnlySpan<object> segments, string parameterName)
    {
        var builder = new StringBuilder();

        foreach (var segment in segments)
        {
            builder.Append('/');

            switch (segment)
            {
                case null:
                    throw new ArgumentNullException(parameterName, "A segment of a JSON Pointer must not be null.");

                case string name:
                    var escapedName = name
                        .Replace("~", "~0", StringComparison.Ordinal)
                        .Replace("/", "~1", StringComparison.Ordinal);

                    builder.Append(escapedName);
                    break;

                case sbyte or byte or short or ushort or int or uint or long or ulong or nint or nuint:
                    var index = FormatIndex(segment, parameterName);
                    builder.Append(index);
                    break;

                default:
                    // A collection passed as one segment, e.g., a List<int> of indexes, which no overload takes.
                    var spreadHint = segment is IEnumerable
                        ? " To pass the elements of a collection as segments, spread it into a collection expression, e.g., [.. segments] or "
                          + "[\"items\", .. segments]."
                        : "";

                    throw new ArgumentException(
                        $"A segment of a JSON Pointer must be a string or an integer (e.g., an int or a long), not ‘{segment.GetType()}’.{spreadHint}",
                        parameterName);
            }
        }

        return builder.ToString();
    }

    #region helper methods

    /// <summary>
    ///     Writes an index of a built-in integer type in decimal, with the invariant culture.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">If the index is negative.</exception>
    private static string FormatIndex(object index, string parameterName)
    {
        var isNegative = index switch
        {
            sbyte value => value < 0,
            short value => value < 0,
            int value => value < 0,
            long value => value < 0,
            nint value => value < 0,
            _ => false
        };

        if (isNegative)
            throw new ArgumentOutOfRangeException(parameterName, index, "The index in a JSON Pointer must not be negative.");

        return ((IFormattable)index).ToString(null, CultureInfo.InvariantCulture);
    }

    #endregion
}
