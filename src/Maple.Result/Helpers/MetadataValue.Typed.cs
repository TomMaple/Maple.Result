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
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json;

namespace Maple.Results.Helpers;

// The JSON of the values with their types, which is the text of a metadata item: another .NET process reads a value as the type that it had.
internal readonly partial struct MetadataValue
{
    #region consts

    // The names of the format start with a dollar sign, as those of the entry of an extension item do.
    private const string MembersMember = "$members";
    private const string TextMember = "$text";
    private const string TypeMember = "$type";

    // The types whose values are written with the name of the type, each with the method that reads the text of a value. The name is only
    // compared with these names: it is never turned into a type.
    private static readonly Dictionary<string, TypedReader> TypedReaders = new(StringComparer.Ordinal)
    {
        [typeof(char).FullName!] = static text => ReadTyped<char>(text, MetadataValueKind.String),
        [typeof(sbyte).FullName!] = static text => ReadTyped<sbyte>(text, MetadataValueKind.Number),
        [typeof(byte).FullName!] = static text => ReadTyped<byte>(text, MetadataValueKind.Number),
        [typeof(short).FullName!] = static text => ReadTyped<short>(text, MetadataValueKind.Number),
        [typeof(ushort).FullName!] = static text => ReadTyped<ushort>(text, MetadataValueKind.Number),
        [typeof(int).FullName!] = static text => ReadTyped<int>(text, MetadataValueKind.Number),
        [typeof(uint).FullName!] = static text => ReadTyped<uint>(text, MetadataValueKind.Number),
        [typeof(long).FullName!] = static text => ReadTyped<long>(text, MetadataValueKind.Number),
        [typeof(ulong).FullName!] = static text => ReadTyped<ulong>(text, MetadataValueKind.Number),
        [typeof(float).FullName!] = ReadTypedFloat<float>,
        [typeof(double).FullName!] = ReadTypedFloat<double>,
        [typeof(decimal).FullName!] = static text => ReadTyped<decimal>(text, MetadataValueKind.Number),
        [typeof(DateTimeOffset).FullName!] = static text => ReadTyped<DateTimeOffset>(text, MetadataValueKind.String),
        [typeof(DateTime).FullName!] = static text => ReadTyped<DateTime>(text, MetadataValueKind.String),
        [typeof(DateOnly).FullName!] = static text => ReadTyped<DateOnly>(text, MetadataValueKind.String),
        [typeof(TimeOnly).FullName!] = static text => ReadTyped<TimeOnly>(text, MetadataValueKind.String),
        [typeof(TimeSpan).FullName!] = static text => ReadTyped<TimeSpan>(text, MetadataValueKind.String),
        [typeof(Guid).FullName!] = static text => ReadTyped<Guid>(text, MetadataValueKind.String)
    };

    #endregion

    /// <summary>
    ///     Writes named values as a JSON object with the types of the values, in the ordinal order of their names.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         Nothing, a boolean and a text are written as JSON holds them, a list as an array and an object as an object. A value that
    ///         was converted from another type (e.g., a number, a date or a <see cref="Guid" />) is written as an object with the full name
    ///         of the type and the text of the value: <c>{"$type":"System.Int32","$text":"100"}</c>.
    ///     </para>
    ///     <para>
    ///         An object that has a member of one of the names of the format is written in a wrapper, <c>{"$members":{…}}</c>, so that it is
    ///         not read as a value with its type.
    ///     </para>
    /// </remarks>
    internal static string ToTypedJson(IReadOnlyDictionary<string, MetadataValue> members)
    {
        var buffer = new ArrayBufferWriter<byte>();

        using (var writer = new Utf8JsonWriter(buffer, WriterOptions))
        {
            WriteMembers(writer, members, true);
        }

        return Encoding.UTF8.GetString(buffer.WrittenSpan);
    }

    /// <summary>
    ///     Reads named values from a JSON object, as <see cref="ToTypedJson" /> writes them, in the order of the text.
    /// </summary>
    /// <remarks>
    ///     A value that was written with its type is read as that type; with the name of a type that is neither built in nor in the
    ///     <paramref name="registry" />, or with a text that the type cannot read, it is an <see cref="UnresolvedMetadataValue" />. A
    ///     value without a type is read as a plain value (see <see cref="ToPlainValue" />), a list as a read-only list and an object as a
    ///     read-only dictionary.
    /// </remarks>
    /// <returns>
    ///     <see langword="false" /> if the text is <see langword="null" />, is not a JSON object, has a text or a name that is not valid
    ///     Unicode, or is nested deeper than a value is created with.
    /// </returns>
    internal static bool TryParseTypedMembers(string? json, [NotNullWhen(true)] out List<KeyValuePair<string, object?>>? members,
        MetadataTypeRegistry? registry = null)
    {
        members = null;

        // A text of white space only is never JSON: it is answered here, so that no exception is thrown and caught for it.
        if (string.IsNullOrWhiteSpace(json))
            return false;

        try
        {
            using var document = JsonDocument.Parse(json, ReaderOptions);
            var root = document.RootElement;

            if (root.ValueKind != JsonValueKind.Object)
                return false;

            var read = new List<KeyValuePair<string, object?>>();

            foreach (var property in root.EnumerateObject())
            {
                // A value is one level deep in the text of its item.
                if (!TryReadTyped(property.Value, 1, registry, out var value))
                    return false;

                var member = new KeyValuePair<string, object?>(property.Name, value);
                read.Add(member);
            }

            members = read;

            return true;
        }
        catch (Exception exception) when (IsUnreadableJson(exception))
        {
            return false;
        }
    }

    #region helper methods

    private static bool IsTypedValue(JsonElement element, [NotNullWhen(true)] out string? typeName, [NotNullWhen(true)] out string? text)
    {
        typeName = null;
        text = null;

        if (element.GetPropertyCount() != 2)
            return false;

        return TryGetText(element, TypeMember, out typeName)
            && TryGetText(element, TextMember, out text);
    }

    private static object? ReadTyped<TValue>(string text, MetadataValueKind kind)
        where TValue : struct
    {
        var value = new MetadataValue(kind, text);

        return value.TryGet<TValue>(out var result)
            ? result
            : null;
    }

    // A number that is not finite is written as its name (NaN, Infinity or -Infinity), which the type reads as it reads its digits.
    private static object? ReadTypedFloat<TFloat>(string text)
        where TFloat : struct, IFloatingPointIeee754<TFloat>
    {
        return TFloat.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result)
            ? result
            : null;
    }

    private static object ReadTypedValue(string typeName, string text, MetadataTypeRegistry? registry)
    {
        if (TypedReaders.TryGetValue(typeName, out var reader)
            && reader(text) is { } builtIn)
        {
            return builtIn;
        }

        if (registry is not null
            && registry.TryGet(typeName, out var registered)
            && registered.TryParse(text, out var value))
        {
            return value;
        }

        // A type that is not known here, or a text that its type cannot read, is kept: nothing is lost, and nothing throws.
        return new UnresolvedMetadataValue(typeName, text);
    }

    private static bool TryGetText(JsonElement element, string name, [NotNullWhen(true)] out string? text)
    {
        var isText = element.TryGetProperty(name, out var property)
            && property.ValueKind == JsonValueKind.String;

        text = isText
            ? property.GetString()
            : null;

        return text is not null;
    }

    private static bool TryReadTyped(JsonElement element, int depth, MetadataTypeRegistry? registry, out object? value)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Array:
                return TryReadTypedList(element, depth, registry, out value);

            case JsonValueKind.Object:
                return TryReadTypedObject(element, depth, registry, out value);

            case JsonValueKind.Number:
                // A number without a type is the plain value of its digits.
                value = FromNumberElement(element).ToPlainValue();
                return true;

            case JsonValueKind.String:
                value = element.GetString();
                return true;

            case JsonValueKind.True:
            case JsonValueKind.False:
                value = element.GetBoolean();
                return true;

            default:
                value = null;
                return true;
        }
    }

    private static bool TryReadTypedList(JsonElement element, int depth, MetadataTypeRegistry? registry, out object? value)
    {
        value = null;

        if (depth > MaxDepth)
            return false;

        var length = element.GetArrayLength();
        var items = new object?[length];
        var index = 0;

        foreach (var item in element.EnumerateArray())
        {
            if (!TryReadTyped(item, depth + 1, registry, out var read))
                return false;

            items[index] = read;
            index++;
        }

        value = new ReadOnlyCollection<object?>(items);

        return true;
    }

    private static bool TryReadTypedObject(JsonElement element, int depth, MetadataTypeRegistry? registry, out object? value)
    {
        if (IsTypedValue(element, out var typeName, out var text))
        {
            value = ReadTypedValue(typeName, text, registry);
            return true;
        }

        value = null;

        if (depth > MaxDepth)
            return false;

        // The wrapper of an object that has a member of one of the names of the format holds the members; it is not a level of its own.
        var hasWrapped = element.TryGetProperty(MembersMember, out var wrapped);
        var isWrapper = hasWrapped
            && element.GetPropertyCount() == 1
            && wrapped.ValueKind == JsonValueKind.Object;

        var source = isWrapper
            ? wrapped
            : element;

        var count = source.GetPropertyCount();
        var members = new Dictionary<string, object?>(count, StringComparer.Ordinal);

        foreach (var property in source.EnumerateObject())
        {
            if (!TryReadTyped(property.Value, depth + 1, registry, out var member))
                return false;

            members[property.Name] = member;
        }

        value = new ReadOnlyDictionary<string, object?>(members);

        return true;
    }

    private static void WriteObject(Utf8JsonWriter writer, ReadOnlyDictionary<string, MetadataValue> members, bool withTypes)
    {
        // With types, an object that has a member of one of these names would be read as a value with its type, or as a wrapper.
        var isWrapped = withTypes
            && (members.ContainsKey(TypeMember) || members.ContainsKey(MembersMember));

        if (!isWrapped)
        {
            WriteMembers(writer, members, withTypes);
            return;
        }

        writer.WriteStartObject();
        writer.WritePropertyName(MembersMember);
        WriteMembers(writer, members, true);
        writer.WriteEndObject();
    }

    private void WriteWithType(Utf8JsonWriter writer, string typeName)
    {
        writer.WriteStartObject();
        writer.WriteString(TypeMember, typeName);
        writer.WriteString(TextMember, Text);
        writer.WriteEndObject();
    }

    #endregion

    #region nested types

    private delegate object? TypedReader(string text);

    #endregion
}
