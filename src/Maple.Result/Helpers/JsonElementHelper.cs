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
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Unicode;

namespace Maple.Results.Helpers;

/// <summary>
///     Handles the texts of a <see cref="JsonElement" /> that cannot be read: valid <i>JSON</i> syntax that is not valid Unicode, i.e., the
///     escape of a lone surrogate (e.g., <c>\ud800</c>) or invalid <i>UTF-8</i>.
/// </summary>
/// <remarks>
///     A <see cref="JsonDocument" /> accepts such a text, and only reading it throws an <see cref="InvalidOperationException" />. The raw
///     text is checked before it is read, as an object can have any number of them, and catching an exception for each one is slow.
/// </remarks>
internal static class JsonElementHelper
{
    #region consts

    // The length of an escape of a character by its code (e.g., \ud800), and of any other one (e.g., \n).
    private const int CodeEscapeLength = 6;
    private const int ShortEscapeLength = 2;

    #endregion

    /// <summary>
    ///     Returns the text of the element as <see cref="JsonElement.ToString" /> does, or its <i>JSON</i> if it is a text that cannot be read
    ///     (e.g., <c>"\ud800"</c>, with the quotes and the escape). Invalid <i>UTF-8</i> becomes <c>U+FFFD</c>.
    /// </summary>
    internal static string ToText(JsonElement element)
    {
        if (TryGetText(element, out var text))
            return text;

        var hasRawText = element.ValueKind is JsonValueKind.String or JsonValueKind.Array or JsonValueKind.Object;

        if (!hasRawText)
            return element.ToString();

        // The text of a list or an object is its JSON, whether it can be read or not.
        var json = JsonMarshal.GetRawUtf8Value(element);

        return Encoding.UTF8.GetString(json);
    }

    /// <summary>
    ///     Gets the name of the member of an object.
    /// </summary>
    /// <returns><see langword="false" /> if the name cannot be read.</returns>
    internal static bool TryGetName(JsonProperty property, [NotNullWhen(true)] out string? name)
    {
        var rawName = JsonMarshal.GetRawUtf8PropertyName(property);

        name = IsReadable(rawName)
            ? property.Name
            : null;

        return name is not null;
    }

    /// <summary>
    ///     Gets the text of the element.
    /// </summary>
    /// <returns><see langword="false" /> if the element is not a text, or is one that cannot be read.</returns>
    internal static bool TryGetText(JsonElement element, [NotNullWhen(true)] out string? text)
    {
        text = null;

        if (element.ValueKind != JsonValueKind.String)
            return false;

        var rawText = JsonMarshal.GetRawUtf8Value(element);

        text = IsReadable(rawText)
            ? element.GetString()
            : null;

        return text is not null;
    }

    #region helper methods

    // Whether the raw text has the escape of a high surrogate without a low one after it, or of a low one alone.
    private static bool HasLoneSurrogate(ReadOnlySpan<byte> rawText)
    {
        var index = rawText.IndexOf((byte)'\\');

        while (index >= 0)
        {
            rawText = rawText[index..];

            if (!TryReadCodeEscape(rawText, out var character))
            {
                // Another escape, e.g., \n or \\: a backslash that is escaped does not start the next one.
                rawText = rawText[ShortEscapeLength..];
            }
            else
            {
                rawText = rawText[CodeEscapeLength..];

                if (char.IsSurrogate(character))
                {
                    var isPair = char.IsHighSurrogate(character)
                        && TryReadCodeEscape(rawText, out var nextCharacter)
                        && char.IsLowSurrogate(nextCharacter);

                    if (!isPair)
                        return true;

                    rawText = rawText[CodeEscapeLength..];
                }
            }

            index = rawText.IndexOf((byte)'\\');
        }

        return false;
    }

    // Only for a text or a name, never for a list or an object: its raw text also has the comments that its document skipped, and they can
    // have any backslash.
    private static bool IsReadable(ReadOnlySpan<byte> rawText)
    {
        return Utf8.IsValid(rawText)
            && !HasLoneSurrogate(rawText);
    }

    // Reads the escape of a character by its code (\u and four hexadecimal digits) at the start of the text.
    private static bool TryReadCodeEscape(ReadOnlySpan<byte> rawText, out char character)
    {
        character = default;

        if (!rawText.StartsWith(@"\u"u8))
            return false;

        // The parser has checked that the four digits are there.
        var digits = rawText[ShortEscapeLength..CodeEscapeLength];
        var code = ushort.Parse(digits, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
        character = (char)code;

        return true;
    }

    #endregion
}
