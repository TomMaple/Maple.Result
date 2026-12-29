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
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Maple.Results.Helpers;

internal readonly partial struct MetadataValue
{
    #region consts

    // The deepest nesting of lists and objects that a value is created with, the value itself being at the depth of zero. A list or an
    // object that is deeper is not converted, which also stops at a list that holds itself. It is the default limit of System.Text.Json.
    private const int MaxDepth = 64;

    // The deepest nesting that System.Text.Json allows. The text is parsed and written with it, so that only MaxDepth decides.
    private const int MaxJsonDepth = 1000;

    private static readonly JsonDocumentOptions ReaderOptions = new() { MaxDepth = MaxJsonDepth };

    // The relaxed encoder escapes only what JSON requires. The written text is a value of its own, which is never put into HTML as it is.
    private static readonly JsonWriterOptions WriterOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        MaxDepth = MaxJsonDepth
    };

    #endregion

    /// <summary>
    ///     Writes the value as JSON. The members of an object are written in the ordinal order of their names, so that equal values have
    ///     the same JSON.
    /// </summary>
    internal string ToJson()
    {
        var buffer = new ArrayBufferWriter<byte>();

        using (var writer = new Utf8JsonWriter(buffer, WriterOptions))
        {
            WriteTo(writer, false);
        }

        return Encoding.UTF8.GetString(buffer.WrittenSpan);
    }

    /// <summary>
    ///     Writes a plain value as JSON (see <see cref="ToPlainValue" />), also a list or a dictionary with text keys of plain values. The
    ///     members of an object are written in the ordinal order of their names.
    /// </summary>
    /// <returns>The JSON; <c>null</c> for an object that no value is created from (see <see cref="TryFromObject" />).</returns>
    internal static string ToJson(object? plainValue)
    {
        TryFromObject(plainValue, out var value);
        return value.ToJson();
    }

    /// <summary>
    ///     Returns the value as a plain value: <see langword="null" />, a <see cref="bool" />, a <see cref="string" />, a number (the first
    ///     of <see cref="long" />, <see cref="ulong" />, <see cref="decimal" /> and <see cref="double" /> that holds it; its digits as a
    ///     <see cref="string" /> if none does), a read-only list or a read-only dictionary of such values.
    /// </summary>
    internal object? ToPlainValue()
    {
        return Kind switch
        {
            MetadataValueKind.Boolean => IsTrue,
            MetadataValueKind.Number => ToPlainNumber(),
            MetadataValueKind.List => ToPlainList(),
            MetadataValueKind.Object => ToPlainMembers(),
            _ => Text
        };
    }

    /// <summary>
    ///     Creates a value from an object of a type that a value is converted from, a <see cref="JsonElement" />, or a list or a dictionary
    ///     with text keys of such objects (any <see cref="IEnumerable" /> or <see cref="IDictionary" />, which is enumerated).
    /// </summary>
    /// <param name="value">The object.</param>
    /// <param name="result">The value; the one of no value if the object is not converted.</param>
    /// <param name="depth">
    ///     The level of the object in what an extension item writes. A value of an item is one level deep; an object that is nested in
    ///     what the item writes is given with its own level, so that the levels above it count too.
    /// </param>
    /// <param name="conversion">
    ///     How a value of an enum or of a registered type is converted; <see langword="null" /> if no value is created from it.
    /// </param>
    /// <returns>
    ///     <see langword="false" /> if the object, or an object in it, is of another type or is a <see cref="JsonElement" /> with a text or a
    ///     name that is not valid Unicode, if a list or a dictionary throws while it is enumerated, or if its lists and dictionaries are nested
    ///     deeper than a value is created with.
    /// </returns>
    internal static bool TryFromObject(object? value, out MetadataValue result, int depth = 1, MetadataConversion? conversion = null)
    {
        var converted = FromObject(value, depth, conversion);
        result = converted.GetValueOrDefault();

        return converted.HasValue;
    }

    /// <summary>
    ///     Reads a value from its JSON.
    /// </summary>
    /// <returns>
    ///     <see langword="false" /> if the text is <see langword="null" />, is not JSON, has a text or a name that is not valid Unicode, or is
    ///     nested deeper than a value is created with.
    /// </returns>
    internal static bool TryParse(string? json, out MetadataValue value)
    {
        value = default;

        // A text of white space only is never JSON: it is answered here, so that no exception is thrown and caught for it.
        if (string.IsNullOrWhiteSpace(json))
            return false;

        try
        {
            using var document = JsonDocument.Parse(json, ReaderOptions);
            var parsed = FromElement(document.RootElement, 0);
            value = parsed.GetValueOrDefault();

            return parsed.HasValue;
        }
        catch (Exception exception) when (IsUnreadableJson(exception))
        {
            return false;
        }
    }

    #region helper methods

    private static MetadataValue? FromArrayElement(JsonElement element, int depth)
    {
        if (depth > MaxDepth)
            return null;

        var length = element.GetArrayLength();
        var items = new MetadataValue[length];
        var index = 0;

        foreach (var item in element.EnumerateArray())
        {
            var value = FromElement(item, depth + 1);

            if (value is null)
                return null;

            items[index] = value.GetValueOrDefault();
            index++;
        }

        return FromItems(items);
    }

    // A collection is code of the application, and an error is written while a failure is handled: no value is created from a collection that
    // throws while it is enumerated. The conversion of an element is not covered, as an element of a disposed JsonDocument is a mistake of
    // the calling code, which is not hidden. The same goes for FromPlainItems and FromPlainMembers.
    private static MetadataValue? FromDictionary(IDictionary dictionary, int depth, MetadataConversion? conversion)
    {
        if (depth > MaxDepth)
            return null;

        var isConverting = false;

        try
        {
            var converted = new Dictionary<string, MetadataValue>(dictionary.Count, StringComparer.Ordinal);

            foreach (DictionaryEntry entry in dictionary)
            {
                if (entry.Key is not string name)
                    return null;

                isConverting = true;
                var value = FromObject(entry.Value, depth + 1, conversion);
                isConverting = false;

                if (value is null)
                    return null;

                converted[name] = value.GetValueOrDefault();
            }

            return FromMembers(converted);
        }
        catch (Exception) when (!isConverting)
        {
            return null;
        }
    }

    // No value is created from an element with a text or a name that cannot be read, at any depth. An object keeps the last value of a name
    // that is repeated.
    private static MetadataValue? FromElement(JsonElement element, int depth)
    {
        return element.ValueKind switch
        {
            JsonValueKind.True => FromBoolean(true),
            JsonValueKind.False => FromBoolean(false),
            JsonValueKind.Number => FromNumberElement(element),
            JsonValueKind.String => FromStringElement(element),
            JsonValueKind.Array => FromArrayElement(element, depth),
            JsonValueKind.Object => FromObjectElement(element, depth),
            _ => Null
        };
    }

    private static MetadataValue FromNumberElement(JsonElement element)
    {
        var text = element.GetRawText();
        return new MetadataValue(MetadataValueKind.Number, text);
    }

    private static MetadataValue? FromObject(object? value, int depth, MetadataConversion? conversion)
    {
        var isConverted = false;
        MetadataValue? converted = null;

        // A registered type is looked for first, as it may be a list or a dictionary too.
        if (value is not null
            && conversion is not null)
        {
            isConverted = TryConvert(value, depth, conversion, out converted);
        }

        if (isConverted)
            return converted;

        return value switch
        {
            null => Null,
            string text => text,
            bool boolean => boolean,
            char character => character,
            sbyte number => number,
            byte number => number,
            short number => number,
            ushort number => number,
            int number => number,
            uint number => number,
            long number => number,
            ulong number => number,
            float number => number,
            double number => number,
            decimal number => number,
            DateTimeOffset dateTimeOffset => dateTimeOffset,
            DateTime dateTime => dateTime,
            DateOnly date => date,
            TimeOnly time => time,
            TimeSpan duration => duration,
            Guid identifier => identifier,
            UnresolvedMetadataValue unresolved => FromUnresolved(unresolved),
            JsonElement element => FromElement(element, depth),
            IDictionary dictionary => FromDictionary(dictionary, depth, conversion),
            IEnumerable<KeyValuePair<string, object?>> members => FromPlainMembers(members, depth, conversion),
            IEnumerable items => FromPlainItems(items, depth, conversion),
            _ => null
        };
    }

    private static MetadataValue? FromObjectElement(JsonElement element, int depth)
    {
        if (depth > MaxDepth)
            return null;

        var count = element.GetPropertyCount();
        var members = new Dictionary<string, MetadataValue>(count, StringComparer.Ordinal);

        foreach (var property in element.EnumerateObject())
        {
            if (!JsonElementHelper.TryGetName(property, out var name))
                return null;

            var value = FromElement(property.Value, depth + 1);

            if (value is null)
                return null;

            members[name] = value.GetValueOrDefault();
        }

        return FromMembers(members);
    }

    private static MetadataValue? FromPlainItems(IEnumerable items, int depth, MetadataConversion? conversion)
    {
        if (depth > MaxDepth)
            return null;

        var isConverting = false;

        try
        {
            var converted = new List<MetadataValue>();

            foreach (var item in items)
            {
                isConverting = true;
                var value = FromObject(item, depth + 1, conversion);
                isConverting = false;

                if (value is null)
                    return null;

                var convertedItem = value.GetValueOrDefault();
                converted.Add(convertedItem);
            }

            var array = converted.ToArray();

            return FromItems(array);
        }
        catch (Exception) when (!isConverting)
        {
            return null;
        }
    }

    private static MetadataValue? FromPlainMembers(IEnumerable<KeyValuePair<string, object?>> members, int depth, MetadataConversion? conversion)
    {
        if (depth > MaxDepth)
            return null;

        var isConverting = false;

        try
        {
            // A source that exposes its count gives the capacity; for any other one (e.g., a lazy sequence), the dictionary grows.
            var count = members is IReadOnlyCollection<KeyValuePair<string, object?>> collection
                ? collection.Count
                : 0;

            var converted = new Dictionary<string, MetadataValue>(count, StringComparer.Ordinal);

            foreach (var (name, member) in members)
            {
                if (name is null)
                    return null;

                isConverting = true;
                var value = FromObject(member, depth + 1, conversion);
                isConverting = false;

                if (value is null)
                    return null;

                converted[name] = value.GetValueOrDefault();
            }

            return FromMembers(converted);
        }
        catch (Exception) when (!isConverting)
        {
            return null;
        }
    }

    private static MetadataValue? FromStringElement(JsonElement element)
    {
        // Not a conditional expression: its null would be converted to a value, as a text is.
        if (!JsonElementHelper.TryGetText(element, out var text))
            return null;

        return FromText(text);
    }

    private static bool IsSameNumber(decimal number, double floatingPoint)
    {
        // The decimal is read as a double from its text, as the number was, so that both are rounded the same way.
        var decimalText = number.ToString(CultureInfo.InvariantCulture);
        var decimalAsDouble = double.Parse(decimalText, NumberStyles.Float, CultureInfo.InvariantCulture);

        return decimalAsDouble.Equals(floatingPoint);
    }

    // A text is not JSON (JsonException), is not valid UTF-16 itself (ArgumentException), or has a text or a name that is not valid Unicode
    // (InvalidOperationException).
    private static bool IsUnreadableJson(Exception exception)
    {
        return exception is JsonException or ArgumentException or InvalidOperationException;
    }

    private ReadOnlyCollection<object?> ToPlainList()
    {
        var items = Items;
        var plain = new object?[items.Count];

        for (var index = 0; index < plain.Length; index++)
            plain[index] = items[index].ToPlainValue();

        return new ReadOnlyCollection<object?>(plain);
    }

    private ReadOnlyDictionary<string, object?> ToPlainMembers()
    {
        var members = Members;
        var plain = new Dictionary<string, object?>(members.Count, StringComparer.Ordinal);

        foreach (var (name, value) in members)
            plain[name] = value.ToPlainValue();

        return new ReadOnlyDictionary<string, object?>(plain);
    }

    private object ToPlainNumber()
    {
        var text = (string)_content!;

        if (long.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var int64))
            return int64;

        if (ulong.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var uint64))
            return uint64;

        var floatingPoint = double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);

        // A decimal keeps the digits of a number (e.g., 12.50), but it rounds what is smaller than its 28 decimal places: 1E-30 would be 0.
        // So it is the plain value only when it is still the number of the text.
        var isDecimal = decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number)
            && IsSameNumber(number, floatingPoint);

        if (isDecimal)
            return number;

        if (double.IsFinite(floatingPoint))
            return floatingPoint;

        return text;
    }

    private static void WriteMembers(Utf8JsonWriter writer, IReadOnlyDictionary<string, MetadataValue> members, bool withTypes)
    {
        var names = new string[members.Count];
        var index = 0;

        foreach (var name in members.Keys)
        {
            names[index] = name;
            index++;
        }

        Array.Sort(names, StringComparer.Ordinal);
        writer.WriteStartObject();

        foreach (var name in names)
        {
            writer.WritePropertyName(name);
            members[name].WriteTo(writer, withTypes);
        }

        writer.WriteEndObject();
    }

    private void WriteTo(Utf8JsonWriter writer, bool withTypes)
    {
        var typeName = withTypes
            ? _typeName
            : null;

        if (typeName is not null)
        {
            WriteWithType(writer, typeName);
            return;
        }

        switch (Kind)
        {
            case MetadataValueKind.Null:
                writer.WriteNullValue();
                break;

            case MetadataValueKind.Boolean:
                writer.WriteBooleanValue(IsTrue);
                break;

            case MetadataValueKind.Number:
                // The digits are written as they are held, so that a number keeps its form (e.g., 12.50 or 1E+2).
                writer.WriteRawValue(Text!, true);
                break;

            case MetadataValueKind.String:
                writer.WriteStringValue(Text);
                break;

            case MetadataValueKind.List:
                writer.WriteStartArray();

                foreach (var item in Items)
                    item.WriteTo(writer, withTypes);

                writer.WriteEndArray();
                break;

            default:
                WriteObject(writer, Members, withTypes);
                break;
        }
    }

    #endregion
}
