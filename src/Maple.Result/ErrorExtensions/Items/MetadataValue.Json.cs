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
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Maple.Results;

public readonly partial struct MetadataValue
{
    #region consts

    // The deepest nesting of lists and objects that is written and read.
    private const int MaxDepth = 1000;

    private static readonly JsonDocumentOptions ReaderOptions = new() { MaxDepth = MaxDepth };

    // The relaxed encoder escapes only what JSON requires. The written text is a value of its own, which is never put into HTML as it is.
    private static readonly JsonWriterOptions WriterOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, MaxDepth = MaxDepth };

    #endregion

    /// <summary>
    ///     Creates a value from a JSON element. An object keeps the last value of a name that is repeated.
    /// </summary>
    internal static MetadataValue FromElement(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.True => FromBoolean(true),
            JsonValueKind.False => FromBoolean(false),
            JsonValueKind.Number => FromNumberElement(element),
            JsonValueKind.String => FromStringElement(element),
            JsonValueKind.Array => FromArrayElement(element),
            JsonValueKind.Object => FromObjectElement(element),
            _ => Null
        };
    }

    /// <summary>
    ///     Writes the value as JSON. The members of an object are written in the ordinal order of their names, so that equal values have
    ///     the same JSON.
    /// </summary>
    internal string ToJson()
    {
        var buffer = new ArrayBufferWriter<byte>();

        using (var writer = new Utf8JsonWriter(buffer, WriterOptions))
        {
            WriteTo(writer);
        }

        return Encoding.UTF8.GetString(buffer.WrittenSpan);
    }

    /// <summary>
    ///     Writes named values as a JSON object, in the ordinal order of their names.
    /// </summary>
    internal static string ToJson(IReadOnlyDictionary<string, MetadataValue> members)
    {
        var buffer = new ArrayBufferWriter<byte>();

        using (var writer = new Utf8JsonWriter(buffer, WriterOptions))
        {
            WriteMembers(writer, members);
        }

        return Encoding.UTF8.GetString(buffer.WrittenSpan);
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
    ///     Creates a value from an object of a type that a value is converted from, a <see cref="MetadataValue" />, a
    ///     <see cref="JsonElement" />, or a sequence or a dictionary of such objects.
    /// </summary>
    /// <returns><see langword="false" /> if the object, or an object in it, is of another type.</returns>
    internal static bool TryFromObject(object? value, out MetadataValue result)
    {
        MetadataValue? converted = value switch
        {
            null => Null,
            MetadataValue metadataValue => metadataValue,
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
            JsonElement element => FromElement(element),
            IEnumerable<KeyValuePair<string, object?>> members => FromPlainMembers(members),
            IEnumerable<object?> items => FromPlainItems(items),
            _ => null
        };

        result = converted.GetValueOrDefault();

        return converted.HasValue;
    }

    /// <summary>
    ///     Reads a value from its JSON.
    /// </summary>
    /// <returns><see langword="false" /> if the text is <see langword="null" /> or is not JSON.</returns>
    internal static bool TryParse(string? json, out MetadataValue value)
    {
        value = default;

        // A text of white space only is never JSON: it is answered here, so that no exception is thrown and caught for it.
        if (string.IsNullOrWhiteSpace(json))
            return false;

        try
        {
            using var document = JsonDocument.Parse(json, ReaderOptions);
            value = FromElement(document.RootElement);

            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    #region helper methods

    private static MetadataValue FromArrayElement(JsonElement element)
    {
        var length = element.GetArrayLength();
        var items = new MetadataValue[length];
        var index = 0;

        foreach (var item in element.EnumerateArray())
        {
            items[index] = FromElement(item);
            index++;
        }

        return FromItems(items);
    }

    private static MetadataValue FromNumberElement(JsonElement element)
    {
        var text = element.GetRawText();

        return new MetadataValue(MetadataValueKind.Number, text);
    }

    private static MetadataValue FromObjectElement(JsonElement element)
    {
        var members = new Dictionary<string, MetadataValue>(StringComparer.Ordinal);

        foreach (var property in element.EnumerateObject())
        {
            var value = FromElement(property.Value);
            members[property.Name] = value;
        }

        return FromMembers(members);
    }

    private static MetadataValue? FromPlainItems(IEnumerable<object?> items)
    {
        var converted = new List<MetadataValue>();

        foreach (var item in items)
        {
            if (!TryFromObject(item, out var value))
                return null;

            converted.Add(value);
        }

        var array = converted.ToArray();

        return FromItems(array);
    }

    private static MetadataValue? FromPlainMembers(IEnumerable<KeyValuePair<string, object?>> members)
    {
        var converted = new Dictionary<string, MetadataValue>(StringComparer.Ordinal);

        foreach (var (name, member) in members)
        {
            if (name is null)
                return null;

            if (!TryFromObject(member, out var value))
                return null;

            converted[name] = value;
        }

        return FromMembers(converted);
    }

    private static MetadataValue FromStringElement(JsonElement element)
    {
        var text = element.GetString();

        return FromText(text);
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
        var plain = new Dictionary<string, object?>(StringComparer.Ordinal);

        foreach (var (name, value) in Members)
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

        if (decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
            return number;

        var floatingPoint = double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);

        if (double.IsFinite(floatingPoint))
            return floatingPoint;

        return text;
    }

    private static void WriteMembers(Utf8JsonWriter writer, IReadOnlyDictionary<string, MetadataValue> members)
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
            members[name].WriteTo(writer);
        }

        writer.WriteEndObject();
    }

    private void WriteTo(Utf8JsonWriter writer)
    {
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
                    item.WriteTo(writer);

                writer.WriteEndArray();
                break;

            default:
                WriteMembers(writer, Members);
                break;
        }
    }

    #endregion
}
