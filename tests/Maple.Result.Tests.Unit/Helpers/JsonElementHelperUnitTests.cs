// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Helpers;
using System;
using System.Linq;
using System.Text.Json;

namespace Maple.Results.Tests.Unit.Helpers;

// What the items and an error do with a text that cannot be read is covered through the public members: UnreadableJsonTextUnitTests. These
// tests cover which texts can be read.
public sealed class JsonElementHelperUnitTests
{
    /// <summary>
    ///     The JSON texts, without their quotes, that <see cref="JsonElement.GetString" /> reads, and what it reads.
    /// </summary>
    public static TheoryData<string, string> ReadableTexts
        => new()
        {
            { "", "" },
            { "text", "text" },
            { "\U0001F600", "\U0001F600" },

            // other escapes, also of the characters around the surrogates
            { @"\n\""\/", "\n\"/" },
            { @"\u0041\ud7ff\ue000", "A\ud7ff\ue000" },

            // a pair, in both cases of the digits, and several ones
            { @"\ud83d\ude00", "\U0001F600" },
            { @"\uD83D\uDE00", "\U0001F600" },
            { @"a\ud83d\ude00b\ud83d\ude00", "a\U0001F600b\U0001F600" },

            // a backslash that is escaped, and then the letters of an escape
            { @"\\ud800", @"\ud800" },
            { @"\\\ud83d\ude00", "\\\U0001F600" }
        };

    /// <summary>
    ///     The JSON texts, without their quotes, with a lone surrogate.
    /// </summary>
    public static TheoryData<string> TextsWithLoneSurrogate
        =>
        [
            // a high one: alone, before a text, before another escape
            @"\ud800",
            @"\uDBFF",
            @"\ud800 text",
            @"\ud800\n",
            @"\ud800\u0041",
            @"\ud800\\udc00",

            // a low one, and a pair in the wrong order
            @"\udc00",
            @"\uDFFF",
            @"\udc00\ud800",

            // next to a pair
            @"\ud83d\ude00\ud800",
            @"\ud83d\ud83d\ude00",
            @"\ud83d\ude00\ude00",

            // after a backslash that is escaped
            @"\\\ud800"
        ];

    #region ToText

    [Fact]
    public void ToText_DefaultElement_ReturnsAnEmptyText()
    {
        // Act
        var text = JsonElementHelper.ToText(default);

        // Assert
        text.ShouldBe("");
    }

    [Fact]
    public void ToText_ElementOfDisposedDocument_ThrowsObjectDisposedException()
    {
        // Arrange
        var document = JsonDocument.Parse("\"a\"");
        var element = document.RootElement;
        document.Dispose();

        // Act
        var exception = Record.Exception(() => JsonElementHelper.ToText(element));

        // Assert
        exception.ShouldBeOfType<ObjectDisposedException>();
    }

    #endregion

    #region TryGetName

    [Theory]
    [MemberData(nameof(ReadableTexts))]
    public void TryGetName_ReadableName_ReturnsIt(string text, string expected)
    {
        // Arrange
        var property = ParseMember(text);

        // Act
        var isRead = JsonElementHelper.TryGetName(property, out var name);

        // Assert
        isRead.ShouldBeTrue();
        name.ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(TextsWithLoneSurrogate))]
    public void TryGetName_LoneSurrogate_ReturnsFalse(string text)
    {
        // Arrange
        var property = ParseMember(text);

        // Act
        var isRead = JsonElementHelper.TryGetName(property, out var name);

        // Assert
        isRead.ShouldBeFalse();
        name.ShouldBeNull();
    }

    #endregion

    #region TryGetText

    [Theory]
    [MemberData(nameof(ReadableTexts))]
    public void TryGetText_ReadableText_ReturnsIt(string text, string expected)
    {
        // Arrange
        var element = Parse($"\"{text}\"");

        // Act
        var isRead = JsonElementHelper.TryGetText(element, out var result);

        // Assert
        isRead.ShouldBeTrue();
        result.ShouldBe(expected);
    }

    [Theory]
    [MemberData(nameof(TextsWithLoneSurrogate))]
    public void TryGetText_LoneSurrogate_ReturnsFalse(string text)
    {
        // Arrange
        var element = Parse($"\"{text}\"");

        // Act
        var isRead = JsonElementHelper.TryGetText(element, out var result);

        // Assert
        isRead.ShouldBeFalse();
        result.ShouldBeNull();
    }

    // A byte that no UTF-8 text has, a character without its last byte, and a surrogate itself.
    [Theory]
    [InlineData(new byte[] { 0xFF })]
    [InlineData(new byte[] { 0xE2, 0x82 })]
    [InlineData(new byte[] { 0xED, 0xA0, 0x80 })]
    public void TryGetText_InvalidUtf8_ReturnsFalse(byte[] text)
    {
        // Arrange
        byte[] json = [0x22, .. text, 0x22];
        var element = JsonDocument.Parse(json).RootElement;

        // Act
        var isRead = JsonElementHelper.TryGetText(element, out var result);

        // Assert
        isRead.ShouldBeFalse();
        result.ShouldBeNull();
    }

    [Theory]
    [InlineData("1")]
    [InlineData("null")]
    [InlineData("""["a"]""")]
    public void TryGetText_ElementThatIsNoText_ReturnsFalse(string json)
    {
        // Arrange
        var element = Parse(json);

        // Act
        var isRead = JsonElementHelper.TryGetText(element, out var result);

        // Assert
        isRead.ShouldBeFalse();
        result.ShouldBeNull();
    }

    #endregion

    #region helper methods

    private static JsonElement Parse(string json)
    {
        return JsonDocument.Parse(json).RootElement;
    }

    private static JsonProperty ParseMember(string name)
    {
        return Parse($"{{\"{name}\":1}}")
            .EnumerateObject()
            .Single();
    }

    #endregion
}
