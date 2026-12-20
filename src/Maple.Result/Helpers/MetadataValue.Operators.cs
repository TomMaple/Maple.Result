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

namespace Maple.Results.Helpers;

internal readonly partial struct MetadataValue
{
    #region implicit operators

    /// <summary>
    ///     Converts a <see cref="bool" /> to a value.
    /// </summary>
    /// <param name="value">The boolean.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.Boolean" />.</returns>
    public static implicit operator MetadataValue(bool value)
    {
        return FromBoolean(value);
    }

    /// <summary>
    ///     Converts a <see cref="byte" /> to a value.
    /// </summary>
    /// <param name="value">The number.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.Number" />.</returns>
    public static implicit operator MetadataValue(byte value)
    {
        return FromNumber(value);
    }

    /// <summary>
    ///     Converts a <see cref="char" /> to a value: a text of one character.
    /// </summary>
    /// <param name="value">The character.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.String" />.</returns>
    public static implicit operator MetadataValue(char value)
    {
        return FromCharacter(value);
    }

    /// <summary>
    ///     Converts a <see cref="DateOnly" /> to a value: a text in the ISO 8601 format, e.g., <c>2026-12-18</c>.
    /// </summary>
    /// <param name="value">The date.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.String" />.</returns>
    public static implicit operator MetadataValue(DateOnly value)
    {
        return FromFormatted(value, DateOnlyFormat);
    }

    /// <summary>
    ///     Converts a <see cref="DateTime" /> to a value: a text in the ISO 8601 format, e.g., <c>2026-12-18T09:30:15Z</c>.
    /// </summary>
    /// <remarks>
    ///     The text ends with <c>Z</c> for a UTC time and with the offset for a local time; an unspecified time has neither. The fraction of a
    ///     second is written without its trailing zeros. <see cref="TryGet{T}" /> reads the same date, time and <see cref="DateTime.Kind" />.
    /// </remarks>
    /// <param name="value">The date and time.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.String" />.</returns>
    public static implicit operator MetadataValue(DateTime value)
    {
        return FromFormatted(value, DateTimeFormat);
    }

    /// <summary>
    ///     Converts a <see cref="DateTimeOffset" /> to a value: a text in the ISO 8601 format, with its offset, e.g., <c>2026-12-18T09:30:15+01:00</c>.
    /// </summary>
    /// <remarks>
    ///     The fraction of a second is written without its trailing zeros.
    /// </remarks>
    /// <param name="value">The date and time.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.String" />.</returns>
    public static implicit operator MetadataValue(DateTimeOffset value)
    {
        return FromFormatted(value, DateTimeOffsetFormat);
    }

    /// <summary>
    ///     Converts a <see cref="decimal" /> to a value, with its trailing zeros (e.g., <c>12.50</c>).
    /// </summary>
    /// <param name="value">The number.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.Number" />.</returns>
    public static implicit operator MetadataValue(decimal value)
    {
        return FromNumber(value);
    }

    /// <summary>
    ///     Converts a <see cref="double" /> to a value: the shortest number that is read back as the same <see cref="double" />.
    /// </summary>
    /// <remarks>
    ///     A number that is not finite is held as the text <c>NaN</c>, <c>Infinity</c> or <c>-Infinity</c>, as JSON has no number for it.
    /// </remarks>
    /// <param name="value">The number.</param>
    /// <returns>
    ///     A value of the kind <see cref="MetadataValueKind.Number" />, or of the kind <see cref="MetadataValueKind.String" /> for a number
    ///     that is not finite.
    /// </returns>
    public static implicit operator MetadataValue(double value)
    {
        return FromFloat(value);
    }

    /// <summary>
    ///     Converts a <see cref="Guid" /> to a value: a text of 32 digits in five groups, e.g., <c>d2719b0e-4b1c-4f6e-9a57-0c7f3f1f2a10</c>.
    /// </summary>
    /// <param name="value">The identifier.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.String" />.</returns>
    public static implicit operator MetadataValue(Guid value)
    {
        return FromFormatted(value, GuidFormat);
    }

    /// <summary>
    ///     Converts a <see cref="short" /> to a value.
    /// </summary>
    /// <param name="value">The number.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.Number" />.</returns>
    public static implicit operator MetadataValue(short value)
    {
        return FromNumber(value);
    }

    /// <summary>
    ///     Converts an <see cref="int" /> to a value.
    /// </summary>
    /// <param name="value">The number.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.Number" />.</returns>
    public static implicit operator MetadataValue(int value)
    {
        return FromNumber(value);
    }

    /// <summary>
    ///     Converts a <see cref="long" /> to a value.
    /// </summary>
    /// <param name="value">The number.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.Number" />.</returns>
    public static implicit operator MetadataValue(long value)
    {
        return FromNumber(value);
    }

    /// <summary>
    ///     Converts an <see cref="sbyte" /> to a value.
    /// </summary>
    /// <param name="value">The number.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.Number" />.</returns>
    public static implicit operator MetadataValue(sbyte value)
    {
        return FromNumber(value);
    }

    /// <summary>
    ///     Converts a <see cref="float" /> to a value: the shortest number that is read back as the same <see cref="float" />.
    /// </summary>
    /// <remarks>
    ///     A number that is not finite is held as the text <c>NaN</c>, <c>Infinity</c> or <c>-Infinity</c>, as JSON has no number for it.
    /// </remarks>
    /// <param name="value">The number.</param>
    /// <returns>
    ///     A value of the kind <see cref="MetadataValueKind.Number" />, or of the kind <see cref="MetadataValueKind.String" /> for a number
    ///     that is not finite.
    /// </returns>
    public static implicit operator MetadataValue(float value)
    {
        return FromFloat(value);
    }

    /// <summary>
    ///     Converts a <see cref="string" /> to a value.
    /// </summary>
    /// <param name="value">The text, or <see langword="null" /> for no value.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.String" />, or <see cref="Null" /> for a <see langword="null" /> text.</returns>
    public static implicit operator MetadataValue(string? value)
    {
        return FromText(value);
    }

    /// <summary>
    ///     Converts a <see cref="TimeOnly" /> to a value: a text in the ISO 8601 format, e.g., <c>09:30:15</c>.
    /// </summary>
    /// <remarks>
    ///     The fraction of a second is written without its trailing zeros.
    /// </remarks>
    /// <param name="value">The time of day.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.String" />.</returns>
    public static implicit operator MetadataValue(TimeOnly value)
    {
        return FromFormatted(value, TimeOnlyFormat);
    }

    /// <summary>
    ///     Converts a <see cref="TimeSpan" /> to a value: a text in the constant format of .NET, e.g., <c>00:00:30</c> or <c>1.02:03:04.5000000</c>.
    /// </summary>
    /// <param name="value">The duration.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.String" />.</returns>
    public static implicit operator MetadataValue(TimeSpan value)
    {
        return FromFormatted(value, TimeSpanFormat);
    }

    /// <summary>
    ///     Converts a <see cref="ushort" /> to a value.
    /// </summary>
    /// <param name="value">The number.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.Number" />.</returns>
    public static implicit operator MetadataValue(ushort value)
    {
        return FromNumber(value);
    }

    /// <summary>
    ///     Converts a <see cref="uint" /> to a value.
    /// </summary>
    /// <param name="value">The number.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.Number" />.</returns>
    public static implicit operator MetadataValue(uint value)
    {
        return FromNumber(value);
    }

    /// <summary>
    ///     Converts a <see cref="ulong" /> to a value.
    /// </summary>
    /// <param name="value">The number.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.Number" />.</returns>
    public static implicit operator MetadataValue(ulong value)
    {
        return FromNumber(value);
    }

    #endregion
}
