// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Tests.Unit.TestingInfrastructure.Helpers;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Maple.Results.Tests.Unit.ErrorExtensions;

/// <summary>
///     A text that is valid JSON syntax but not valid Unicode (a lone surrogate or invalid UTF-8) cannot be read as a .NET text. Nothing
///     that reads, writes, compares or prints an error throws for it.
/// </summary>
public sealed class UnreadableJsonTextUnitTests
{
    #region consts

    private static readonly ErrorUri TypeUri = ErrorUri.Tag("tag:example.com,2024:Test");

    // The bytes of a JSON text with the byte 0xFF, which no UTF-8 text has.
    private static readonly byte[] InvalidUtf8 = [0x22, 0xFF, 0x22];

    #endregion

    /// <summary>
    ///     The objects with members that cannot be read, each next to one that can.
    /// </summary>
    public static TheoryData<string> ElementsWithUnreadableMembers
        => new()
        {
            """{"a":"\ud800","b":"\udc00","ok":1}""",
            """{"\ud800":1,"\udc00":2,"ok":1}""",
            """{"a":["\ud800"],"ok":1}""",
            """{"a":{"\ud800":1},"ok":1}"""
        };

    /// <summary>
    ///     The texts of a metadata item that cannot be read.
    /// </summary>
    public static TheoryData<string> UnreadableMetadataTexts
        => new()
        {
            // a lone high surrogate, a lone low one, and a pair in the wrong order
            """{"a":"\ud800"}""",
            """{"a":"\udc00"}""",
            """{"a":"\udc00\ud800"}""",

            // nested
            """{"a":["\ud800"]}""",
            """{"a":{"b":"\ud800"}}""",

            // in a name, alone and next to the names of the format
            """{"\ud800":1}""",
            """{"a":{"\ud800":1}}""",
            """{"a":{"$type":"System.Int32","\ud800\ud800":"1"}}""",
            """{"a":{"$members":{"\ud800":1}}}""",

            // in a value with its type
            """{"a":{"$type":"\ud800","$text":"1"}}""",
            """{"a":{"$type":"System.Int32","$text":"\ud800"}}""",

            // the surrogate itself instead of its escape
            "{\"a\":\"\ud800\"}"
        };

    #region TryRead

    [Theory]
    [InlineData("""[{"detail":"\ud800"}]""")]
    [InlineData("""[{"detail":"\udc00"}]""")]
    [InlineData("""[{"detail":"D"},{"detail":"\ud800"}]""")]
    [InlineData("""[{"detail":"D","x":"\ud800"}]""")]
    [InlineData("""[{"detail":"D","\ud800":1}]""")]
    public void ErrorDetailsTryRead_UnreadableText_ReturnsFalse(string text)
    {
        // Act
        var isRead = ErrorDetails.TryRead(text, out var item);

        // Assert
        isRead.ShouldBeFalse();
        item.ShouldBeNull();
    }

    // The surrogate itself instead of its escape; an attribute cannot hold it.
    [Fact]
    public void ErrorDetailsTryRead_InvalidUtf16_ReturnsFalse()
    {
        // Act
        var isRead = ErrorDetails.TryRead("[{\"detail\":\"\ud800\"}]", out var item);

        // Assert
        isRead.ShouldBeFalse();
        item.ShouldBeNull();
    }

    [Theory]
    [MemberData(nameof(UnreadableMetadataTexts))]
    public void MetadataTryRead_UnreadableText_ReturnsFalse(string text)
    {
        // Act
        var isRead = Metadata.TryRead(text, out var item);

        // Assert
        isRead.ShouldBeFalse();
        item.ShouldBeNull();
    }

    [Theory]
    [MemberData(nameof(UnreadableMetadataTexts))]
    public void InternalMetadataTryRead_UnreadableText_ReturnsFalse(string text)
    {
        // Act
        var isRead = InternalMetadata.TryRead(text, out var item);

        // Assert
        isRead.ShouldBeFalse();
        item.ShouldBeNull();
    }

    [Fact]
    public void MetadataTryRead_SurrogatePair_ReadsTheCharacter()
    {
        // Act
        var isRead = Metadata.TryRead("""{"a":"\ud83d\ude00"}""", out var item);

        // Assert
        isRead.ShouldBeTrue();
        item.ShouldNotBeNull();
        item.Values["a"].ShouldBe("😀");
    }

    #endregion

    #region TryReadValue

    [Theory]
    [InlineData("""[{"detail":"\ud800"}]""")]
    [InlineData("""[{"detail":"D"},{"detail":"\ud800"}]""")]
    [InlineData("""[{"\ud800":1}]""")]
    [InlineData("\"\\ud800\"")]
    public void ErrorDetailsTryReadValue_UnreadableElement_ReturnsFalse(string json)
    {
        // Arrange
        var element = Parse(json);

        // Act
        var isRead = ErrorDetails.TryReadValue(element, out var item);

        // Assert
        isRead.ShouldBeFalse();
        item.ShouldBeNull();
    }

    [Theory]
    [InlineData("""{"a":"\ud800"}""")]
    [InlineData("""{"\ud800":1}""")]
    [InlineData("\"\\ud800\"")]
    public void MetadataTryReadValue_OnlyUnreadableMembers_ReturnsFalse(string json)
    {
        // Arrange
        var element = Parse(json);

        // Act
        var isRead = Metadata.TryReadValue(element, out var item);

        // Assert
        isRead.ShouldBeFalse();
        item.ShouldBeNull();
    }

    [Theory]
    [InlineData("""{"a":"\ud800","ok":1}""")]
    [InlineData("""{"a":["\ud800"],"ok":1}""")]
    [InlineData("""{"a":{"\ud800":1},"ok":1}""")]
    [InlineData("""{"\ud800":1,"ok":1}""")]
    public void MetadataTryReadValue_UnreadableMemberAmongOthers_LeavesItOut(string json)
    {
        // Arrange
        var element = Parse(json);

        // Act
        var isRead = Metadata.TryReadValue(element, out var item);

        // Assert
        isRead.ShouldBeTrue();
        item.ShouldNotBeNull();
        item.Write().ShouldBe("""{"ok":{"$type":"System.Int64","$text":"1"}}""");
    }

    // The raw text of an object or a list has the comments that its document skipped, which are no texts of it.
    [Theory]
    [InlineData("""{"a":{"b":1 /* C:\users */}}""")]
    [InlineData("""{"a":{"b":1 /* \ud800 */}}""")]
    [InlineData("""{"a":[1 /* \ */]}""")]
    public void MetadataTryReadValue_BackslashInSkippedComment_ReadsTheMember(string json)
    {
        // Arrange
        var options = new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip };
        var element = JsonDocument.Parse(json, options).RootElement;

        // Act
        var isRead = Metadata.TryReadValue(element, out var item);

        // Assert
        isRead.ShouldBeTrue();
        item.ShouldNotBeNull();
        item.Values.Keys.ShouldBe(["a"]);
    }

    [Fact]
    public void MetadataTryReadValue_InvalidUtf8_ReturnsFalse()
    {
        // Arrange
        var members = new Dictionary<string, object?> { ["a"] = ParseInvalidUtf8() };

        // Act
        var isRead = Metadata.TryReadValue(members, out var item);

        // Assert
        isRead.ShouldBeFalse();
        item.ShouldBeNull();
    }

    #endregion

    #region raw members of an error

    [Fact]
    public void GetErrorDetails_UnreadableRawMember_ReturnsNone()
    {
        // Arrange
        var element = Parse("""[{"detail":"\ud800"}]""");
        var sut = CreateErrorWithRawMember("errors", element);

        // Act
        var errorDetails = sut.GetErrorDetails();

        // Assert
        errorDetails.ShouldBeEmpty();
        sut.Has<ErrorDetails>().ShouldBeFalse();
        sut.TryGet<ErrorDetails>(out _).ShouldBeFalse();
    }

    [Fact]
    public void WithErrorDetail_UnreadableRawMember_AddsTheErrorDetail()
    {
        // Arrange
        var element = Parse("""[{"detail":"\ud800"}]""");
        var error = CreateErrorWithRawMember("errors", element);

        // Act
        var sut = error.WithErrorDetail(null, "D");

        // Assert
        sut.GetErrorDetails().ShouldHaveSingleItem().Detail.ShouldBe("D");
    }

    [Fact]
    public void TryGetMetadata_UnreadableRawMember_ReadsTheOthers()
    {
        // Arrange
        var element = Parse("\"\\ud800\"");
        var sut = CreateErrorWithRawMember("a", element)
            .ToBuilder()
            .SetRawMember("ok", 1)
            .Build();

        // Act
        var isUnreadableRead = sut.TryGetMetadata<string>("a", out _);
        var isOtherRead = sut.TryGetMetadata<int>("ok", out var other);

        // Assert
        isUnreadableRead.ShouldBeFalse();
        isOtherRead.ShouldBeTrue();
        other.ShouldBe(1);
        sut.GetMetadata().Keys.ShouldBe(["ok"]);
    }

    [Fact]
    public void WithMetadata_UnreadableRawMember_AddsTheValue()
    {
        // Arrange
        var element = Parse("\"\\ud800\"");
        var error = CreateErrorWithRawMember("a", element);

        // Act
        var sut = error.WithMetadata("b", 1);

        // Assert
        sut.TryGetMetadata<int>("b", out var value).ShouldBeTrue();
        value.ShouldBe(1);
    }

    [Fact]
    public void WithoutMetadata_UnreadableRawMember_DoesNotThrow()
    {
        // Arrange
        var element = Parse("\"\\ud800\"");
        var error = CreateErrorWithRawMember("a", element);

        // Act
        var exception = Record.Exception(() => error.WithoutMetadata("b"));

        // Assert
        exception.ShouldBeNull();
    }

    #endregion

    #region unresolved entries of an error

    [Fact]
    public void GetErrorDetails_UnreadableUnresolvedEntry_ReturnsNoneAndKeepsTheEntry()
    {
        // Arrange
        const string Text = """[{"detail":"\ud800"}]""";
        var typeName = ErrorExtensionCollection.GetTypeName<ErrorDetails>();
        var sut = Error.Unavailable(TypeUri, "T")
            .ToBuilder()
            .SetUnresolved(typeName, Text)
            .Build();

        // Act
        var errorDetails = sut.GetErrorDetails();

        // Assert
        errorDetails.ShouldBeEmpty();
        sut.Extensions.Entries.ShouldHaveSingleItem().Value.ShouldBe(Text);
    }

    [Fact]
    public void TryGetInternalMetadata_UnreadableUnresolvedEntry_ReturnsFalse()
    {
        // Arrange
        var typeName = ErrorExtensionCollection.GetTypeName<InternalMetadata>();
        var sut = Error.Unavailable(TypeUri, "T")
            .ToBuilder()
            .SetUnresolved(typeName, """{"a":"\ud800"}""")
            .Build();

        // Act
        var isRead = sut.TryGetInternalMetadata<string>("a", out _);

        // Assert
        isRead.ShouldBeFalse();
    }

    #endregion

    #region Write and GetValue

    [Theory]
    [InlineData("\"\\ud800\"")]
    [InlineData("""["\ud800"]""")]
    [InlineData("""{"\ud800":1}""")]
    public void MetadataWrite_UnreadableElement_LeavesItOut(string json)
    {
        // Arrange
        var element = Parse(json);
        var sut = Metadata.Empty.With("a", element).With("ok", true);

        // Act
        var text = sut.Write();
        var value = sut.GetValue();

        // Assert
        text.ShouldBe("""{"ok":true}""");
        value.Keys.ShouldBe(["ok"]);
    }

    [Fact]
    public void InternalMetadataWrite_UnreadableElement_LeavesItOut()
    {
        // Arrange
        var element = Parse("\"\\ud800\"");
        var sut = InternalMetadata.Empty.With("a", element).With("ok", true);

        // Act
        var text = sut.Write();

        // Assert
        text.ShouldBe("""{"ok":true}""");
    }

    [Fact]
    public void MetadataWrite_InvalidUtf8_LeavesItOut()
    {
        // Arrange
        var element = ParseInvalidUtf8();
        var sut = Metadata.Empty.With("a", element);

        // Act
        var text = sut.Write();

        // Assert
        text.ShouldBe("{}");
    }

    [Fact]
    public void MetadataWrite_ListWithUnreadableElement_LeavesItOut()
    {
        // Arrange
        var element = Parse("\"\\ud800\"");
        var sut = Metadata.Empty.With("a", new object[] { element });

        // Act
        var text = sut.Write();

        // Assert
        text.ShouldBe("{}");
    }

    [Fact]
    public void MetadataGetValue_RegisteredTypeWithUnreadableJson_LeavesItOut()
    {
        // Arrange
        var jsonTypeInfo = (JsonTypeInfo<Unreadable>)JsonSerializerOptions.Default.GetTypeInfo(typeof(Unreadable));
        var registry = new MetadataTypeRegistry().Register(jsonTypeInfo);
        var sut = Metadata.Empty.With("a", new Unreadable()).With("ok", true);

        // Act
        var value = sut.GetValue(registry);

        // Assert
        value.Keys.ShouldBe(["ok"]);
    }

    // An element of a disposed document is a mistake of the calling code, not a damaged text, so it is not hidden.
    [Fact]
    public void MetadataWrite_ElementOfDisposedDocument_ThrowsObjectDisposedException()
    {
        // Arrange
        var document = JsonDocument.Parse("\"a\"");
        var sut = Metadata.Empty.With("a", document.RootElement);
        document.Dispose();

        // Act
        var exception = Record.Exception(() => sut.Write());

        // Assert
        exception.ShouldBeOfType<ObjectDisposedException>();
    }

    [Theory]
    [InlineData("\"\\ud800\"", """[{"detail":"D","detailTemplated":{"params":{"a":"\"\\ud800\""},"templateId":"t"}}]""")]
    [InlineData("""{"b":"\ud800"}""", """[{"detail":"D","detailTemplated":{"params":{"a":"{\"b\":\"\\ud800\"}"},"templateId":"t"}}]""")]
    public void ErrorDetailsWrite_UnreadableTemplateParameter_WritesItsJson(string json, string expected)
    {
        // Arrange
        var element = Parse(json);
        var errorDetail = CreateErrorDetail(element);
        var sut = ErrorDetails.Empty.With(errorDetail);

        // Act
        var text = sut.Write();

        // Assert
        text.ShouldBe(expected);
    }

    #endregion

    #region Equals, GetHashCode and ToString

    [Fact]
    public void Equals_UnreadableTemplateParameter_ComparesTheJson()
    {
        // Arrange
        var element = Parse("\"\\ud800\"");
        var sameElement = Parse("\"\\ud800\"");
        var otherElement = Parse("\"\\ud801\"");
        var sut = CreateErrorWithTemplateParameter(element);
        var same = CreateErrorWithTemplateParameter(sameElement);
        var other = CreateErrorWithTemplateParameter(otherElement);

        // Act & Assert
        sut.Equals(same).ShouldBeTrue();
        sut.GetHashCode().ShouldBe(same.GetHashCode());
        sut.Equals(other).ShouldBeFalse();
    }

    [Fact]
    public void ToString_UnreadableRawMember_PrintsItsJson()
    {
        // Arrange
        var element = Parse("\"\\ud800\"");
        var sut = CreateErrorWithRawMember("a", element);

        // Act
        var text = sut.ToString();

        // Assert
        text.ShouldEndWith("""RawMembers = { a = "\ud800" } }""");
    }

    [Fact]
    public void ToString_InvalidUtf8RawMember_PrintsAReplacementCharacter()
    {
        // Arrange
        var element = ParseInvalidUtf8();
        var sut = CreateErrorWithRawMember("a", element);

        // Act
        var text = sut.ToString();

        // Assert
        text.ShouldEndWith("RawMembers = { a = \"\uFFFD\" } }");
    }

    [Theory]
    [InlineData("\"text\"", "text")]
    [InlineData("""{"b": 1}""", """{"b": 1}""")]
    [InlineData("null", "")]
    public void ToString_ReadableRawMember_PrintsItAsBefore(string json, string expected)
    {
        // Arrange
        var element = Parse(json);
        var sut = CreateErrorWithRawMember("a", element);

        // Act
        var text = sut.ToString();

        // Assert
        text.ShouldEndWith($"RawMembers = {{ a = {expected} }} }}");
    }

    [Fact]
    public void ToString_UnreadableMetadata_DoesNotThrow()
    {
        // Arrange
        var element = Parse("\"\\ud800\"");
        var sut = Error.Unavailable(TypeUri, "T")
            .WithMetadata("a", element);

        // Act
        var exception = Record.Exception(() => sut.ToString());

        // Assert
        exception.ShouldBeNull();
    }

    [Fact]
    public void ToString_TemplatedMessageWithUnreadableParameter_PrintsItsJson()
    {
        // Arrange
        var element = Parse("\"\\ud800\"");
        var sut = new TemplatedMessage("t", ("a", element));

        // Act
        var text = sut.ToString();

        // Assert
        text.ShouldContain("""{ a = "\ud800" }""");
    }

    #endregion

    #region exceptions thrown inside

    // An exception that is thrown and caught for each damaged text makes a hostile object slow to read (#428).

    [Theory]
    [MemberData(nameof(ElementsWithUnreadableMembers))]
    public void MetadataTryReadValue_UnreadableMembers_ThrowsNoExceptionInternally(string json)
    {
        // Arrange
        var element = Parse(json);

        // Act
        var thrown = FirstChanceExceptionHelper.CountThrown(() => Metadata.TryReadValue(element, out _));

        // Assert
        thrown.ShouldBe(0);
    }

    [Fact]
    public void MetadataTryReadValue_InvalidUtf8NameAndValue_ThrowsNoExceptionInternally()
    {
        // Arrange
        byte[] json = [.. "{"u8, .. InvalidUtf8, .. ":1,\"a\":"u8, .. InvalidUtf8, .. "}"u8];
        var element = JsonDocument.Parse(json).RootElement;

        // Act
        var thrown = FirstChanceExceptionHelper.CountThrown(() => Metadata.TryReadValue(element, out _));

        // Assert
        thrown.ShouldBe(0);
    }

    [Fact]
    public void ErrorDetailsTryReadValue_UnreadableElement_ThrowsNoExceptionInternally()
    {
        // Arrange
        var element = Parse("""[{"detail":"\ud800"},{"\ud800":1}]""");

        // Act
        var thrown = FirstChanceExceptionHelper.CountThrown(() => ErrorDetails.TryReadValue(element, out _));

        // Assert
        thrown.ShouldBe(0);
    }

    [Fact]
    public void HasAndTryGet_UnreadableRawMember_ThrowNoExceptionInternally()
    {
        // Arrange
        var element = Parse("\"\\ud800\"");
        var sut = CreateErrorWithRawMember("a", element);

        // Act
        var thrown = FirstChanceExceptionHelper.CountThrown(() =>
        {
            sut.Has<Metadata>();
            sut.TryGet<Metadata>(out _);
        });

        // Assert
        thrown.ShouldBe(0);
    }

    [Fact]
    public void MetadataWriteAndGetValue_UnreadableElement_ThrowNoExceptionInternally()
    {
        // Arrange
        var element = Parse("\"\\ud800\"");
        var sut = Metadata.Empty.With("a", element);

        // Act
        var thrown = FirstChanceExceptionHelper.CountThrown(() =>
        {
            sut.Write();
            sut.GetValue();
        });

        // Assert
        thrown.ShouldBe(0);
    }

    [Fact]
    public void ErrorDetailsWrite_UnreadableTemplateParameter_ThrowsNoExceptionInternally()
    {
        // Arrange
        var element = Parse("\"\\ud800\"");
        var errorDetail = CreateErrorDetail(element);
        var sut = ErrorDetails.Empty.With(errorDetail);

        // Act
        var thrown = FirstChanceExceptionHelper.CountThrown(() => sut.Write());

        // Assert
        thrown.ShouldBe(0);
    }

    [Fact]
    public void ToString_UnreadableRawMembers_ThrowsNoExceptionInternally()
    {
        // Arrange
        var element = Parse("\"\\ud800\"");
        var invalidUtf8 = ParseInvalidUtf8();
        var sut = CreateErrorWithRawMember("a", element)
            .ToBuilder()
            .SetRawMember("b", invalidUtf8)
            .Build();

        // Act
        var thrown = FirstChanceExceptionHelper.CountThrown(() => _ = sut.ToString());

        // Assert
        thrown.ShouldBe(0);
    }

    #endregion

    #region helper methods

    private static ErrorDetail CreateErrorDetail(JsonElement parameter)
    {
        var template = new TemplatedMessage("t", ("a", parameter));
        return new ErrorDetail(null, "D", template);
    }

    private static Error CreateErrorWithRawMember(string name, JsonElement value)
    {
        return Error.Unavailable(TypeUri, "T")
            .ToBuilder()
            .SetRawMember(name, value)
            .Build();
    }

    private static Error CreateErrorWithTemplateParameter(JsonElement parameter)
    {
        var errorDetail = CreateErrorDetail(parameter);
        return Error.Unavailable(TypeUri, "T").WithErrorDetail(errorDetail);
    }

    private static JsonElement Parse(string json)
    {
        return JsonDocument.Parse(json).RootElement;
    }

    private static JsonElement ParseInvalidUtf8()
    {
        return JsonDocument.Parse(InvalidUtf8).RootElement;
    }

    #endregion

    #region nested types

    [JsonConverter(typeof(UnreadableJsonConverter))]
    private sealed record Unreadable;

    // Writes a text that is valid JSON syntax but not valid Unicode, as only a converter with raw JSON can.
    private sealed class UnreadableJsonConverter : JsonConverter<Unreadable>
    {
        public override Unreadable Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            throw new NotSupportedException();
        }

        public override void Write(Utf8JsonWriter writer, Unreadable value, JsonSerializerOptions options)
        {
            writer.WriteRawValue("\"\\ud800\"");
        }
    }

    #endregion
}
