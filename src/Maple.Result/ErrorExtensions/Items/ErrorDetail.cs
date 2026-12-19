// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Validators;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace Maple.Results;

/// <summary>
///     The structure for an individual error occurrence that contains a problem detail.
/// </summary>
/// <remarks>
///     <para>The record is immutable: its properties are get-only.</para>
///     <para>
///         The <see cref="PropertyPointer" /> is a JSON Pointer (<i>RFC 6901</i>) to the value in the input that was validated, as the client sent
///         it, whatever the transport: a JSON body (<c>/address/street</c>), the query string (<c>/page</c>, <c>/ids/1</c> for the second
///         <c>ids</c> parameter), a message (<c>/items/1/sku</c>) or a header (<c>/Idempotency-Key</c>). It is <see langword="null" /> for a
///         rule across several values.
///     </para>
///     <para>
///         A name taken from the input has to be escaped: <c>~</c> as <c>~0</c> first, then <c>/</c> as <c>~1</c>. Otherwise, a name with a
///         <c>~</c> makes the constructor throw, and a name with a <c>/</c> gives a wrong pointer. <see cref="Pointer(ReadOnlySpan{object})" />
///         builds an escaped pointer: <c>ErrorDetail.Pointer("items", 0, name)</c>.
///     </para>
///     <para>
///         For more details about JSON Pointers, see: <see href="https://datatracker.ietf.org/doc/html/rfc6901" />.
///     </para>
/// </remarks>
/// <param name="PropertyPointer">
///     The JSON Pointer which identifies the invalid value in the input data: <see langword="null" />, empty (the whole input), a pointer that
///     starts with <c>/</c> (e.g., <c>/email</c>, <c>/items/0/name</c>), or its URI fragment form (e.g., <c>#/email</c>). It is stored as it is
///     given, so <c>/email</c> and <c>#/email</c> are different values.
/// </param>
/// <param name="Detail">
///     The human-readable explanation specific to this individual error occurrence; not empty or whitespace-only. It is not trimmed.
/// </param>
/// <param name="DetailTemplated">The message template with the human-readable explanation.</param>
/// <exception cref="ArgumentNullException">If the <paramref name="Detail" /> is <see langword="null" />.</exception>
/// <exception cref="ArgumentException">
///     If the <paramref name="PropertyPointer" /> is not a JSON Pointer (e.g., <c>Email</c> or <c>Items[0].Name</c>), or contains a <c>~</c>
///     that is not followed by <c>0</c> or <c>1</c>; or if the <paramref name="Detail" /> is empty or whitespace-only.
/// </exception>
public sealed record ErrorDetail(string? PropertyPointer, string Detail, TemplatedMessage? DetailTemplated = null)
{
    /// <summary>
    ///     The JSON Pointer which identifies the invalid value in the input data: <see langword="null" />, or a JSON Pointer in the string form
    ///     (e.g., <c>/email</c>) or in the URI fragment form (e.g., <c>#/email</c>), as it was given.
    /// </summary>
    public string? PropertyPointer { get; } = JsonPointerValidator.Validate(PropertyPointer, nameof(PropertyPointer));

    /// <summary>
    ///     The human-readable explanation specific to this individual error occurrence (never <see langword="null" />, empty or whitespace-only).
    /// </summary>
    public string Detail { get; } = ValidateDetail(Detail, nameof(Detail));

    /// <summary>
    ///     The message template with the human-readable explanation.
    /// </summary>
    public TemplatedMessage? DetailTemplated { get; } = DetailTemplated;

    /// <summary>
    ///     Determines whether the value is a JSON Pointer (<i>RFC 6901</i>) that the constructor of <see cref="ErrorDetail" /> accepts as the
    ///     <see cref="PropertyPointer" />.
    /// </summary>
    /// <param name="pointer">The value to check, e.g., the pointer of an error occurrence received from another service.</param>
    /// <returns>
    ///     <see langword="true" /> if the <paramref name="pointer" /> is a JSON Pointer in the string form (empty, or starting with <c>/</c>,
    ///     e.g., <c>/email</c>) or in the URI fragment form (e.g., <c>#/email</c>); <see langword="false" /> if it is not (e.g., <c>email</c>,
    ///     <c>Items[0].Name</c> or <c>/a~2b</c>), or if it is <see langword="null" />.
    /// </returns>
    /// <remarks>
    ///     <para>
    ///         <see langword="null" /> is “no pointer”, which the constructor accepts, but there is nothing to check, so the result is
    ///         <see langword="false" />. The result of <see cref="Pointer(ReadOnlySpan{object})" /> is always valid.
    ///     </para>
    ///     <para>This method never throws, and a rejected value is checked without throwing an exception internally.</para>
    /// </remarks>
    public static bool IsValidPointer([NotNullWhen(true)] string? pointer)
    {
        return pointer is not null
               && JsonPointerValidator.IsValid(pointer);
    }

    /// <summary>
    ///     Builds a JSON Pointer (<i>RFC 6901</i>) in the string form from names and array indexes, escaping the names, e.g., for the
    ///     <see cref="PropertyPointer" />.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         A <see cref="string" /> segment is a name: <c>~</c> is written as <c>~0</c> first, then <c>/</c> as <c>~1</c>. An empty name is a
    ///         valid segment. A segment of a built-in integer type (<see cref="sbyte" />, <see cref="byte" />, <see cref="short" />,
    ///         <see cref="ushort" />, <see cref="int" />, <see cref="uint" />, <see cref="long" />, <see cref="ulong" />, <see cref="nint" /> or
    ///         <see cref="nuint" />) is an array index: it must not be negative, and it is written in decimal with the invariant culture.
    ///         A <see cref="char" /> or an enumeration value is not an index.
    ///     </para>
    ///     <para>
    ///         The result is always accepted by the constructor of <see cref="ErrorDetail" />. Without segments, it is the empty pointer, which
    ///         points to the whole input.
    ///     </para>
    /// </remarks>
    /// <param name="segments">The names (<see cref="string" />) and the indexes (any built-in integer type, e.g., <see cref="int" />), in order.</param>
    /// <returns>The pointer, e.g., <c>/items/0/name</c>; empty when there are no segments.</returns>
    /// <exception cref="ArgumentNullException">If a segment is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException">If an index is negative.</exception>
    /// <exception cref="ArgumentException">
    ///     If a segment is not a <see cref="string" /> or a built-in integer type (e.g., a <see cref="char" />, an enumeration value or a
    ///     <see cref="double" />).
    /// </exception>
    public static string Pointer(params ReadOnlySpan<object> segments)
    {
        var builder = new StringBuilder();

        foreach (var segment in segments)
        {
            builder.Append('/');

            switch (segment)
            {
                case null:
                    throw new ArgumentNullException(nameof(segments), "A segment of a JSON Pointer must not be null.");
                case string name:
                    var escapedName = name
                        .Replace("~", "~0", StringComparison.Ordinal)
                        .Replace("/", "~1", StringComparison.Ordinal);
                    builder.Append(escapedName);
                    break;
                case sbyte or byte or short or ushort or int or uint or long or ulong or nint or nuint:
                    var index = FormatIndex(segment, nameof(segments));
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
                        nameof(segments));
            }
        }

        return builder.ToString();
    }

    /// <summary>
    ///     Builds a JSON Pointer (<i>RFC 6901</i>) in the string form from a collection of names and array indexes, escaping the names, e.g., a
    ///     path collected while walking the input.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         The segments are the same as for <see cref="Pointer(ReadOnlySpan{object})" />. The collection is enumerated once. A collection of a
    ///         value type (e.g., a <see cref="List{T}" /> of <see cref="int" />) does not convert to <see cref="IEnumerable{T}" /> of
    ///         <see cref="object" />: spread it into a collection expression (<c>ErrorDetail.Pointer([.. indexes])</c>), which is also the way to
    ///         put names before a collection (<c>ErrorDetail.Pointer(["items", .. path])</c>).
    ///     </para>
    /// </remarks>
    /// <param name="segments">The names (<see cref="string" />) and the indexes (any built-in integer type, e.g., <see cref="int" />), in order.</param>
    /// <returns>The pointer, e.g., <c>/items/0/name</c>; empty when the collection is empty.</returns>
    /// <exception cref="ArgumentNullException">If the <paramref name="segments" /> or a segment is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException">If an index is negative.</exception>
    /// <exception cref="ArgumentException">
    ///     If a segment is not a <see cref="string" /> or a built-in integer type (e.g., a <see cref="char" />, an enumeration value or a
    ///     <see cref="double" />).
    /// </exception>
    public static string Pointer(IEnumerable<object> segments)
    {
        ArgumentNullException.ThrowIfNull(segments);

        ReadOnlySpan<object> copy = [.. segments];

        return Pointer(copy);
    }

    internal static string ValidateDetail(string detail, string parameterName)
    {
        ArgumentNullException.ThrowIfNull(detail, parameterName);

        if (string.IsNullOrWhiteSpace(detail))
            throw new ArgumentException("The detail of an error occurrence must not be empty or whitespace-only.", parameterName);

        return detail;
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
