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
using System.Globalization;
using System.Linq;
using System.Numerics;

namespace Maple.Results;

/// <summary>
///     A value of the <see cref="Metadata" /> or the <see cref="InternalMetadata" /> of an <see cref="Error" />: nothing, a boolean, a number,
///     a text, a list of values, or an object with named values.
/// </summary>
/// <remarks>
///     <para>
///         A value is created by an implicit conversion from a <see cref="string" />, a <see cref="bool" />, a <see cref="char" />, a
///         numeric type, a <see cref="DateTimeOffset" />, a <see cref="DateTime" />, a <see cref="DateOnly" />, a <see cref="TimeOnly" />, a
///         <see cref="TimeSpan" /> or a <see cref="Guid" />, and by <see cref="List(ReadOnlySpan{MetadataValue})" /> and
///         <see cref="Object(ReadOnlySpan{ValueTuple{string, MetadataValue}})" />. A value of any other type does not compile, so that no
///         value is rejected while an error is built.
///     </para>
///     <para>
///         A value holds what JSON can hold, so it is the same before and after it is written and read: a number is kept as its digits,
///         and a character, a date, a time, a duration and an identifier are kept as a text in one invariant format.
///         <see cref="TryGet{T}" /> reads a value as the type that the caller asks for.
///     </para>
///     <para>
///         Two values are equal when they are of the same kind and hold the same content. Texts are compared by their characters, and
///         numbers by their digits: <c>100</c> is equal to <c>100L</c> and to the <see cref="double" /> <c>100.0</c>, whose digits are
///         <c>100</c>, but not to the <see cref="decimal" /> <c>100.0m</c>, which keeps its zero, or to the text <c>"100"</c>. Lists are
///         compared in their order, and objects whatever the order of their members.
///     </para>
///     <para>A value is immutable.</para>
/// </remarks>
public readonly partial struct MetadataValue : IEquatable<MetadataValue>
{
    #region consts

    private const string DateOnlyFormat = "yyyy-MM-dd";
    private const string DateTimeFormat = "yyyy-MM-dd'T'HH:mm:ss.FFFFFFFK";
    private const string DateTimeOffsetFormat = "yyyy-MM-dd'T'HH:mm:ss.FFFFFFFzzz";
    private const string DateTimeOffsetUtcFormat = "yyyy-MM-dd'T'HH:mm:ss.FFFFFFF'Z'";
    private const string FalseText = "false";
    private const string GuidFormat = "D";
    private const string RoundTripFormat = "R";
    private const string TimeOnlyFormat = "HH:mm:ss.FFFFFFF";
    private const string TimeSpanFormat = "c";
    private const string TrueText = "true";

    private static readonly string[] DateTimeOffsetFormats = [DateTimeOffsetFormat, DateTimeOffsetUtcFormat];

    // The types that TryGet reads, each with the method that reads it.
    private static readonly Dictionary<Type, Delegate> Readers = new()
    {
        [typeof(MetadataValue)] = (Reader<MetadataValue>)TryReadValue,
        [typeof(string)] = (Reader<string>)TryReadString,
        [typeof(bool)] = (Reader<bool>)TryReadBoolean,
        [typeof(char)] = (Reader<char>)TryReadChar,
        [typeof(sbyte)] = (Reader<sbyte>)TryReadInteger<sbyte>,
        [typeof(byte)] = (Reader<byte>)TryReadInteger<byte>,
        [typeof(short)] = (Reader<short>)TryReadInteger<short>,
        [typeof(ushort)] = (Reader<ushort>)TryReadInteger<ushort>,
        [typeof(int)] = (Reader<int>)TryReadInteger<int>,
        [typeof(uint)] = (Reader<uint>)TryReadInteger<uint>,
        [typeof(long)] = (Reader<long>)TryReadInteger<long>,
        [typeof(ulong)] = (Reader<ulong>)TryReadInteger<ulong>,
        [typeof(float)] = (Reader<float>)TryReadFloat<float>,
        [typeof(double)] = (Reader<double>)TryReadFloat<double>,
        [typeof(decimal)] = (Reader<decimal>)TryReadDecimal,
        [typeof(DateTimeOffset)] = (Reader<DateTimeOffset>)TryReadDateTimeOffset,
        [typeof(DateTime)] = (Reader<DateTime>)TryReadDateTime,
        [typeof(DateOnly)] = (Reader<DateOnly>)TryReadDateOnly,
        [typeof(TimeOnly)] = (Reader<TimeOnly>)TryReadTimeOnly,
        [typeof(TimeSpan)] = (Reader<TimeSpan>)TryReadTimeSpan,
        [typeof(Guid)] = (Reader<Guid>)TryReadGuid,
        [typeof(bool?)] = (Reader<bool?>)TryReadNullable<bool>,
        [typeof(char?)] = (Reader<char?>)TryReadNullable<char>,
        [typeof(sbyte?)] = (Reader<sbyte?>)TryReadNullable<sbyte>,
        [typeof(byte?)] = (Reader<byte?>)TryReadNullable<byte>,
        [typeof(short?)] = (Reader<short?>)TryReadNullable<short>,
        [typeof(ushort?)] = (Reader<ushort?>)TryReadNullable<ushort>,
        [typeof(int?)] = (Reader<int?>)TryReadNullable<int>,
        [typeof(uint?)] = (Reader<uint?>)TryReadNullable<uint>,
        [typeof(long?)] = (Reader<long?>)TryReadNullable<long>,
        [typeof(ulong?)] = (Reader<ulong?>)TryReadNullable<ulong>,
        [typeof(float?)] = (Reader<float?>)TryReadNullable<float>,
        [typeof(double?)] = (Reader<double?>)TryReadNullable<double>,
        [typeof(decimal?)] = (Reader<decimal?>)TryReadNullable<decimal>,
        [typeof(DateTimeOffset?)] = (Reader<DateTimeOffset?>)TryReadNullable<DateTimeOffset>,
        [typeof(DateTime?)] = (Reader<DateTime?>)TryReadNullable<DateTime>,
        [typeof(DateOnly?)] = (Reader<DateOnly?>)TryReadNullable<DateOnly>,
        [typeof(TimeOnly?)] = (Reader<TimeOnly?>)TryReadNullable<TimeOnly>,
        [typeof(TimeSpan?)] = (Reader<TimeSpan?>)TryReadNullable<TimeSpan>,
        [typeof(Guid?)] = (Reader<Guid?>)TryReadNullable<Guid>,
        [typeof(IReadOnlyList<MetadataValue>)] = (Reader<IReadOnlyList<MetadataValue>>)TryReadList,
        [typeof(IReadOnlyDictionary<string, MetadataValue>)] = (Reader<IReadOnlyDictionary<string, MetadataValue>>)TryReadObject
    };

    #endregion

    #region fields

    // The text of a boolean, a number or a text; the items of a list; the members of an object; null for no value.
    private readonly object? _content;

    #endregion

    #region constructors

    private MetadataValue(MetadataValueKind kind, object? content)
    {
        Kind = kind;
        _content = content;
    }

    #endregion

    /// <summary>
    ///     What the value holds.
    /// </summary>
    public MetadataValueKind Kind { get; }

    /// <summary>
    ///     The value that holds nothing, which is also the default of a <see cref="MetadataValue" />.
    /// </summary>
    public static MetadataValue Null => default;

    private bool IsTrue => ReferenceEquals(_content, TrueText);

    private ReadOnlyCollection<MetadataValue> Items => (ReadOnlyCollection<MetadataValue>)_content!;

    private ReadOnlyDictionary<string, MetadataValue> Members => (ReadOnlyDictionary<string, MetadataValue>)_content!;

    private string? NumberText
        => Kind == MetadataValueKind.Number
            ? Text
            : null;

    private string? StringText
        => Kind == MetadataValueKind.String
            ? Text
            : null;

    private string? Text => _content as string;

    /// <summary>
    ///     Determines whether the value is equal to the <paramref name="other" /> one: of the same kind, with the same content.
    /// </summary>
    /// <param name="other">The value to compare with.</param>
    /// <returns><see langword="true" /> if the values are equal; otherwise, <see langword="false" />.</returns>
    public bool Equals(MetadataValue other)
    {
        if (Kind != other.Kind)
            return false;

        return Kind switch
        {
            MetadataValueKind.List => Items.SequenceEqual(other.Items),
            MetadataValueKind.Object => HaveSameMembers(Members, other.Members),
            _ => string.Equals(Text, other.Text, StringComparison.Ordinal)
        };
    }

    /// <summary>
    ///     Determines whether the <paramref name="obj" /> is a <see cref="MetadataValue" /> that is equal to this one.
    /// </summary>
    /// <param name="obj">The object to compare with.</param>
    /// <returns><see langword="true" /> if the <paramref name="obj" /> is an equal value; otherwise, <see langword="false" />.</returns>
    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        return obj is MetadataValue other
            && Equals(other);
    }

    /// <summary>
    ///     Returns the hash code of the value, which is the same for equal values.
    /// </summary>
    /// <returns>The hash code.</returns>
    public override int GetHashCode()
    {
        return Kind switch
        {
            MetadataValueKind.List => GetHashCodeOfItems(),
            MetadataValueKind.Object => GetHashCodeOfMembers(),
            _ => HashCode.Combine(Kind, Text)
        };
    }

    /// <summary>
    ///     Creates a list of values.
    /// </summary>
    /// <param name="items">The values, in the order of the list.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.List" />.</returns>
    public static MetadataValue List(params ReadOnlySpan<MetadataValue> items)
    {
        var copy = items.ToArray();

        return FromItems(copy);
    }

    /// <summary>
    ///     Creates a list of the values of a sequence.
    /// </summary>
    /// <param name="items">The values, in the order of the list. They are copied.</param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.List" />.</returns>
    /// <exception cref="ArgumentNullException">If <paramref name="items" /> is <see langword="null" />.</exception>
    public static MetadataValue List(IEnumerable<MetadataValue> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        var copy = items.ToArray();

        return FromItems(copy);
    }

    /// <summary>
    ///     Creates an object of named values.
    /// </summary>
    /// <param name="members">
    ///     The members of the object: their names and values. A name is compared with its case, and a name that is repeated keeps its last
    ///     value.
    /// </param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.Object" />.</returns>
    /// <exception cref="ArgumentException">If the name of a member is <see langword="null" />.</exception>
    public static MetadataValue Object(params ReadOnlySpan<(string Name, MetadataValue Value)> members)
    {
        var copy = new Dictionary<string, MetadataValue>(members.Length, StringComparer.Ordinal);

        foreach (var (name, value) in members)
        {
            if (name is null)
                throw new ArgumentException("The name of a member is null.", nameof(members));

            copy[name] = value;
        }

        return FromMembers(copy);
    }

    /// <summary>
    ///     Creates an object of the named values of a sequence.
    /// </summary>
    /// <param name="members">
    ///     The members of the object: their names and values, which are copied. A name is compared with its case, and a name that is
    ///     repeated keeps its last value.
    /// </param>
    /// <returns>A value of the kind <see cref="MetadataValueKind.Object" />.</returns>
    /// <exception cref="ArgumentNullException">If <paramref name="members" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">If the name of a member is <see langword="null" />.</exception>
    public static MetadataValue Object(IEnumerable<KeyValuePair<string, MetadataValue>> members)
    {
        ArgumentNullException.ThrowIfNull(members);

        var copy = new Dictionary<string, MetadataValue>(StringComparer.Ordinal);

        foreach (var (name, value) in members)
        {
            if (name is null)
                throw new ArgumentException("The name of a member is null.", nameof(members));

            copy[name] = value;
        }

        return FromMembers(copy);
    }

    /// <summary>
    ///     Returns the value as a text: the text itself, the digits of a number, <c>true</c> or <c>false</c>, the JSON of a list or an
    ///     object, and an empty text for no value.
    /// </summary>
    /// <returns>The text of the value.</returns>
    public override string ToString()
    {
        return Kind switch
        {
            MetadataValueKind.List or MetadataValueKind.Object => ToJson(),
            _ => Text ?? string.Empty
        };
    }

    /// <summary>
    ///     Reads the value as a <typeparamref name="T" />.
    /// </summary>
    /// <remarks>
    ///     <para>What a value is read as depends on its kind:</para>
    ///     <list type="bullet">
    ///         <item>
    ///             a boolean as a <see cref="bool" />;
    ///         </item>
    ///         <item>
    ///             a number as any numeric type that holds it without a loss: <c>100</c> as an <see cref="int" />, a <see cref="long" />,
    ///             a <see cref="double" /> or a <see cref="decimal" />, but <c>2.5</c> not as an <see cref="int" />, and <c>300</c> not as
    ///             a <see cref="byte" />. A <see cref="float" /> or a <see cref="double" /> gets the nearest number that it can hold;
    ///         </item>
    ///         <item>
    ///             a text as a <see cref="string" />, and as the type whose invariant format it has: a <see cref="char" /> (one
    ///             character), a <see cref="DateTimeOffset" /> (with an offset or <c>Z</c>), a <see cref="DateTime" />, a
    ///             <see cref="DateOnly" />, a <see cref="TimeOnly" />, a <see cref="TimeSpan" /> or a <see cref="Guid" />. The texts
    ///             <c>NaN</c>, <c>Infinity</c> and <c>-Infinity</c> are read as a <see cref="float" /> or a <see cref="double" />;
    ///         </item>
    ///         <item>
    ///             a list as an <see cref="IReadOnlyList{T}" /> of <see cref="MetadataValue" />;
    ///         </item>
    ///         <item>
    ///             an object as an <see cref="IReadOnlyDictionary{TKey, TValue}" /> of <see cref="string" /> and
    ///             <see cref="MetadataValue" />;
    ///         </item>
    ///         <item>
    ///             any value, also one that holds nothing, as a <see cref="MetadataValue" />.
    ///         </item>
    ///     </list>
    ///     <para>
    ///         A value type is also read as its nullable form (e.g., an <see cref="int" /> as an <c>int?</c>). A value is not read as
    ///         any other type, e.g., an <see cref="object" />, an interface or an enum.
    ///     </para>
    ///     <para>
    ///         A number is never read as a text, and a text of digits never as a number; a value that holds nothing is read only as a
    ///         <see cref="MetadataValue" />. This method never throws.
    ///     </para>
    /// </remarks>
    /// <typeparam name="T">The type to read the value as.</typeparam>
    /// <param name="value">The value that was read, or the default of <typeparamref name="T" /> if it cannot be read as one.</param>
    /// <returns>
    ///     <see langword="true" /> if the value was read as a <typeparamref name="T" />; otherwise, <see langword="false" />.
    /// </returns>
    public bool TryGet<T>([MaybeNullWhen(false)] out T value)
    {
        if (Readers.TryGetValue(typeof(T), out var reader))
            return ((Reader<T>)reader)(this, out value);

        value = default;

        return false;
    }

    /// <summary>
    ///     Determines whether two values are equal: of the same kind, with the same content.
    /// </summary>
    /// <param name="left">The first value.</param>
    /// <param name="right">The second value.</param>
    /// <returns><see langword="true" /> if the values are equal; otherwise, <see langword="false" />.</returns>
    public static bool operator ==(MetadataValue left, MetadataValue right)
    {
        return left.Equals(right);
    }

    /// <summary>
    ///     Determines whether two values are different: of another kind, or with another content.
    /// </summary>
    /// <param name="left">The first value.</param>
    /// <param name="right">The second value.</param>
    /// <returns><see langword="true" /> if the values are different; otherwise, <see langword="false" />.</returns>
    public static bool operator !=(MetadataValue left, MetadataValue right)
    {
        return !left.Equals(right);
    }

    #region helper methods

    private static MetadataValue FromBoolean(bool value)
    {
        var text = value
            ? TrueText
            : FalseText;

        return new MetadataValue(MetadataValueKind.Boolean, text);
    }

    private static MetadataValue FromCharacter(char character)
    {
        var text = character.ToString();

        return new MetadataValue(MetadataValueKind.String, text);
    }

    private static MetadataValue FromFloat<TFloat>(TFloat number)
        where TFloat : struct, IFloatingPointIeee754<TFloat>
    {
        // JSON has no number for a value that is not finite, so it is held as its name (NaN, Infinity or -Infinity).
        var kind = TFloat.IsFinite(number)
            ? MetadataValueKind.Number
            : MetadataValueKind.String;
        var text = number.ToString(RoundTripFormat, CultureInfo.InvariantCulture);

        return new MetadataValue(kind, text);
    }

    private static MetadataValue FromFormatted<TValue>(TValue value, string? format)
        where TValue : struct, IFormattable
    {
        var text = value.ToString(format, CultureInfo.InvariantCulture);

        return new MetadataValue(MetadataValueKind.String, text);
    }

    internal static MetadataValue FromItems(MetadataValue[] items)
    {
        var content = new ReadOnlyCollection<MetadataValue>(items);

        return new MetadataValue(MetadataValueKind.List, content);
    }

    internal static MetadataValue FromMembers(Dictionary<string, MetadataValue> members)
    {
        var content = new ReadOnlyDictionary<string, MetadataValue>(members);

        return new MetadataValue(MetadataValueKind.Object, content);
    }

    private static MetadataValue FromNumber<TNumber>(TNumber number)
        where TNumber : struct, IFormattable
    {
        var text = number.ToString(null, CultureInfo.InvariantCulture);

        return new MetadataValue(MetadataValueKind.Number, text);
    }

    private static MetadataValue FromText(string? text)
    {
        return text is null
            ? Null
            : new MetadataValue(MetadataValueKind.String, text);
    }

    private int GetHashCodeOfItems()
    {
        var hash = new HashCode();
        hash.Add(Kind);

        foreach (var item in Items)
            hash.Add(item);

        return hash.ToHashCode();
    }

    private int GetHashCodeOfMembers()
    {
        // The members are combined with an operation whose result does not depend on their order.
        var hash = 0;

        foreach (var (name, value) in Members)
            hash ^= HashCode.Combine(name, value);

        return HashCode.Combine(Kind, hash);
    }

    private static bool HaveSameMembers(ReadOnlyDictionary<string, MetadataValue> left, ReadOnlyDictionary<string, MetadataValue> right)
    {
        if (left.Count != right.Count)
            return false;

        foreach (var (name, value) in left)
        {
            var isSame = right.TryGetValue(name, out var other)
                && value.Equals(other);

            if (!isSame)
                return false;
        }

        return true;
    }

    private static bool TryReadBoolean(MetadataValue value, out bool result)
    {
        result = value.IsTrue;
        return value.Kind == MetadataValueKind.Boolean;
    }

    private static bool TryReadChar(MetadataValue value, out char result)
    {
        if (value.StringText is not { Length: 1 } text)
        {
            result = default;
            return false;
        }

        result = text[0];

        return true;
    }

    private static bool TryReadDateOnly(MetadataValue value, out DateOnly result)
    {
        return DateOnly.TryParseExact(value.StringText, DateOnlyFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
    }

    private static bool TryReadDateTime(MetadataValue value, out DateTime result)
    {
        return DateTime.TryParseExact(value.StringText, DateTimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out result);
    }

    private static bool TryReadDateTimeOffset(MetadataValue value, out DateTimeOffset result)
    {
        return DateTimeOffset.TryParseExact(value.StringText, DateTimeOffsetFormats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal,
            out result);
    }

    private static bool TryReadDecimal(MetadataValue value, out decimal result)
    {
        return decimal.TryParse(value.NumberText, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
    }

    private static bool TryReadFloat<TFloat>(MetadataValue value, out TFloat result)
        where TFloat : struct, IFloatingPointIeee754<TFloat>
    {
        if (!TFloat.TryParse(value.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
            return false;

        // A number that is too large for the type is parsed as an infinity, and only a text holds a value that is not finite.
        var expectedKind = TFloat.IsFinite(result)
            ? MetadataValueKind.Number
            : MetadataValueKind.String;

        if (value.Kind == expectedKind)
            return true;

        result = default;

        return false;
    }

    private static bool TryReadGuid(MetadataValue value, out Guid result)
    {
        return Guid.TryParseExact(value.StringText, GuidFormat, out result);
    }

    private static bool TryReadInteger<TInteger>(MetadataValue value, out TInteger result)
        where TInteger : struct, IBinaryInteger<TInteger>, IMinMaxValue<TInteger>
    {
        var text = value.NumberText;

        if (TInteger.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out result))
            return true;

        // Another producer may write an integer with an exponent or with a fraction of zeros (e.g., 1E+2 or 100.0).
        var isNumber = decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number);
        var minimum = decimal.CreateChecked(TInteger.MinValue);
        var maximum = decimal.CreateChecked(TInteger.MaxValue);
        var isInteger = isNumber
            && number == decimal.Truncate(number)
            && number >= minimum
            && number <= maximum;

        if (isInteger)
            result = TInteger.CreateChecked(number);

        return isInteger;
    }

    private static bool TryReadList(MetadataValue value, [MaybeNullWhen(false)] out IReadOnlyList<MetadataValue> result)
    {
        result = value.Kind == MetadataValueKind.List
            ? value.Items
            : null;

        return result is not null;
    }

    private static bool TryReadNullable<TValue>(MetadataValue value, out TValue? result)
        where TValue : struct
    {
        result = value.TryGet<TValue>(out var read)
            ? read
            : null;

        return result.HasValue;
    }

    private static bool TryReadObject(MetadataValue value, [MaybeNullWhen(false)] out IReadOnlyDictionary<string, MetadataValue> result)
    {
        result = value.Kind == MetadataValueKind.Object
            ? value.Members
            : null;

        return result is not null;
    }

    private static bool TryReadString(MetadataValue value, [MaybeNullWhen(false)] out string result)
    {
        result = value.StringText;
        return result is not null;
    }

    private static bool TryReadTimeOnly(MetadataValue value, out TimeOnly result)
    {
        return TimeOnly.TryParseExact(value.StringText, TimeOnlyFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
    }

    private static bool TryReadTimeSpan(MetadataValue value, out TimeSpan result)
    {
        return TimeSpan.TryParseExact(value.StringText, TimeSpanFormat, CultureInfo.InvariantCulture, out result);
    }

    private static bool TryReadValue(MetadataValue value, out MetadataValue result)
    {
        result = value;
        return true;
    }

    #endregion

    #region nested types

    private delegate bool Reader<T>(MetadataValue value, [MaybeNullWhen(false)] out T result);

    #endregion
}
