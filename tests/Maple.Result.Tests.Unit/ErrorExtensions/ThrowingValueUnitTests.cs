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
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text.Json;

namespace Maple.Results.Tests.Unit.ErrorExtensions;

/// <summary>
///     A value is stored as it is given, and read only when the error is written or the value is asked for. A collection that throws while it
///     is enumerated, or a value whose <see cref="object.ToString" /> throws, does not make reading, writing or printing the error throw.
/// </summary>
public sealed class ThrowingValueUnitTests
{
    #region consts

    private const string ChangedCollection = "a collection that is changed while it is enumerated";
    private const string DefaultImmutableArray = "a default ImmutableArray";
    private const string Dictionary = "a dictionary that throws";
    private const string ListWithSequence = "a list that holds a sequence that throws";
    private const string Members = "a sequence of members that throws";
    private const string Sequence = "a sequence that throws";

    private static readonly ErrorUri TypeUri = ErrorUri.Tag("tag:example.com,2024:Test");

    #endregion

    /// <summary>
    ///     The names of the collections that throw while they are enumerated (see <see cref="Create" />).
    /// </summary>
    public static TheoryData<string> ThrowingCollections
        => new()
        {
            ChangedCollection,
            DefaultImmutableArray,
            Dictionary,
            ListWithSequence,
            Members,
            Sequence
        };

    #region Write and GetValue

    [Theory]
    [MemberData(nameof(ThrowingCollections))]
    public void MetadataWriteAndGetValue_ThrowingCollection_LeaveItOut(string kind)
    {
        // Arrange
        var sut = Metadata.Empty.With("a", Create(kind)).With("ok", true);

        // Act
        var text = sut.Write();
        var value = sut.GetValue();

        // Assert
        text.ShouldBe("""{"ok":true}""");
        value.Keys.ShouldBe(["ok"]);
    }

    [Theory]
    [MemberData(nameof(ThrowingCollections))]
    public void MetadataWriteAndGetValue_RegistryAndThrowingCollection_LeaveItOut(string kind)
    {
        // Arrange
        var registry = new MetadataTypeRegistry();
        var sut = Metadata.Empty.With("a", Create(kind)).With("ok", true);

        // Act
        var text = sut.Write(registry);
        var value = sut.GetValue(registry);

        // Assert
        text.ShouldBe("""{"ok":true}""");
        value.Keys.ShouldBe(["ok"]);
    }

    [Theory]
    [MemberData(nameof(ThrowingCollections))]
    public void InternalMetadataWrite_ThrowingCollection_LeavesItOut(string kind)
    {
        // Arrange
        var sut = InternalMetadata.Empty.With("a", Create(kind)).With("ok", true);

        // Act
        var text = sut.Write();

        // Assert
        text.ShouldBe("""{"ok":true}""");
    }

    // Only the enumeration is protected: an element of a disposed document is a mistake of the calling code, which is not hidden (#416).
    [Fact]
    public void MetadataWrite_ListWithElementOfDisposedDocument_ThrowsObjectDisposedException()
    {
        // Arrange
        var document = JsonDocument.Parse("\"a\"");
        var sut = Metadata.Empty.With("a", new object[] { document.RootElement });
        document.Dispose();

        // Act
        var exception = Record.Exception(() => sut.Write());

        // Assert
        exception.ShouldBeOfType<ObjectDisposedException>();
    }

    // A value that is not converted is written as its text.
    [Fact]
    public void ErrorDetailsWrite_ThrowingSequenceAsTemplateParameter_WritesItsText()
    {
        // Arrange
        var sut = CreateErrorDetails(new ThrowingSequence());

        // Act
        var text = sut.Write();

        // Assert
        text.ShouldBe("""[{"detail":"D","detailTemplated":{"params":{"a":"the sequence","ok":1},"templateId":"t"}}]""");
    }

    [Fact]
    public void ErrorDetailsWrite_TemplateParameterWhoseToStringThrows_WritesNull()
    {
        // Arrange
        var sut = CreateErrorDetails(new ThrowingText());

        // Act
        var text = sut.Write();

        // Assert
        text.ShouldBe("""[{"detail":"D","detailTemplated":{"params":{"a":null,"ok":1},"templateId":"t"}}]""");
    }

    #endregion

    #region TryGetMetadata

    [Theory]
    [MemberData(nameof(ThrowingCollections))]
    public void TryGetMetadata_ThrowingCollectionAsAnotherType_ReturnsFalse(string kind)
    {
        // Arrange
        var sut = Error.Unavailable(TypeUri, "T").WithMetadata("a", Create(kind));

        // Act
        var isRead = sut.TryGetMetadata<int>("a", out var value);

        // Assert
        isRead.ShouldBeFalse();
        value.ShouldBe(0);
    }

    [Theory]
    [MemberData(nameof(ThrowingCollections))]
    public void TryGetInternalMetadata_ThrowingCollectionAsAnotherType_ReturnsFalse(string kind)
    {
        // Arrange
        var sut = Error.Unavailable(TypeUri, "T").WithInternalMetadata("a", Create(kind));

        // Act
        var isRead = sut.TryGetInternalMetadata<int>("a", out var value);

        // Assert
        isRead.ShouldBeFalse();
        value.ShouldBe(0);
    }

    #endregion

    #region TryReadValue

    [Theory]
    [MemberData(nameof(ThrowingCollections))]
    public void ErrorDetailsTryReadValue_ThrowingCollection_ReturnsFalse(string kind)
    {
        // Arrange
        var value = Create(kind);

        // Act
        var isRead = ErrorDetails.TryReadValue(value, out var item);

        // Assert
        isRead.ShouldBeFalse();
        item.ShouldBeNull();
    }

    [Theory]
    [MemberData(nameof(ThrowingCollections))]
    public void MetadataTryReadValue_ThrowingCollectionAmongOthers_LeavesItOut(string kind)
    {
        // Arrange
        var members = new Dictionary<string, object?> { ["a"] = Create(kind), ["ok"] = true };

        // Act
        var isRead = Metadata.TryReadValue(members, out var item);

        // Assert
        isRead.ShouldBeTrue();
        item.ShouldNotBeNull();
        item.Values.Keys.ShouldBe(["ok"]);
    }

    [Fact]
    public void MetadataTryReadValue_ThrowingMembers_ReturnsFalse()
    {
        // Arrange
        var members = new ThrowingReadOnlyDictionary();

        // Act
        var isRead = Metadata.TryReadValue(members, out var item);

        // Assert
        isRead.ShouldBeFalse();
        item.ShouldBeNull();
    }

    #endregion

    #region raw members of an error

    [Theory]
    [MemberData(nameof(ThrowingCollections))]
    public void GetMetadata_ThrowingRawMember_ReadsTheOthers(string kind)
    {
        // Arrange
        var sut = CreateErrorWithRawMember("a", Create(kind));

        // Act
        var metadata = sut.GetMetadata();

        // Assert
        metadata.Keys.ShouldBe(["ok"]);
    }

    [Theory]
    [MemberData(nameof(ThrowingCollections))]
    public void GetErrorDetails_ThrowingRawMember_ReturnsNone(string kind)
    {
        // Arrange
        var sut = CreateErrorWithRawMember("errors", Create(kind));

        // Act
        var errorDetails = sut.GetErrorDetails();

        // Assert
        errorDetails.ShouldBeEmpty();
    }

    [Theory]
    [MemberData(nameof(ThrowingCollections))]
    public void WithMetadata_ThrowingRawMember_AddsTheValue(string kind)
    {
        // Arrange
        var error = CreateErrorWithRawMember("a", Create(kind));

        // Act
        var sut = error.WithMetadata("b", 1);

        // Assert
        sut.TryGetMetadata<int>("b", out var value).ShouldBeTrue();
        value.ShouldBe(1);
    }

    #endregion

    #region Equals and ToString

    [Theory]
    [MemberData(nameof(ThrowingCollections))]
    public void Equals_ThrowingCollectionAndUnresolvedEntry_ComparesTheWrittenValues(string kind)
    {
        // Arrange
        var typeName = ErrorExtensionCollection.GetTypeName<Metadata>();
        var sut = Error.Unavailable(TypeUri, "T").WithMetadata("a", Create(kind)).WithMetadata("ok", true);
        var unresolved = Error.Unavailable(TypeUri, "T")
            .ToBuilder()
            .SetUnresolved(typeName, """{"ok":true}""")
            .Build();

        // Act
        var areEqual = sut.Equals(unresolved);

        // Assert
        areEqual.ShouldBeTrue();
    }

    [Theory]
    [MemberData(nameof(ThrowingCollections))]
    public void ToString_ThrowingCollectionInMetadata_PrintsTheOthers(string kind)
    {
        // Arrange
        var sut = Error.Unavailable(TypeUri, "T").WithMetadata("a", Create(kind)).WithMetadata("ok", true);

        // Act
        var text = sut.ToString();

        // Assert
        text.ShouldContain("""Maple.Results.Metadata = {"ok":true}""");
    }

    [Fact]
    public void ToString_RawMemberWhoseToStringThrows_PrintsNoText()
    {
        // Arrange
        var sut = Error.Unavailable(TypeUri, "T")
            .ToBuilder()
            .SetRawMember("a", new ThrowingText())
            .Build();

        // Act
        var text = sut.ToString();

        // Assert
        text.ShouldEndWith("RawMembers = { a =  } }");
    }

    [Fact]
    public void ToString_TemplatedMessageParameterWhoseToStringThrows_PrintsNoText()
    {
        // Arrange
        var sut = new TemplatedMessage("t", ("a", new ThrowingText()));

        // Act
        var text = sut.ToString();

        // Assert
        text.ShouldContain("{ a =  }");
    }

    #endregion

    #region helper methods

    private static object Create(string kind)
    {
        return kind switch
        {
            ChangedCollection => ReadChangedCollection(),
            DefaultImmutableArray => default(ImmutableArray<int>),
            Dictionary => new ThrowingDictionary(),
            ListWithSequence => new object[] { 1, new ThrowingSequence() },
            Members => ReadMembers(),
            Sequence => new ThrowingSequence(),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "There is no such collection.")
        };
    }

    private static ErrorDetails CreateErrorDetails(object parameter)
    {
        var template = new TemplatedMessage("t", ("a", parameter), ("ok", 1));
        var errorDetail = new ErrorDetail(null, "D", template);

        return ErrorDetails.Empty.With(errorDetail);
    }

    private static Error CreateErrorWithRawMember(string name, object value)
    {
        return Error.Unavailable(TypeUri, "T")
            .ToBuilder()
            .SetRawMember(name, value)
            .SetRawMember("ok", true)
            .Build();
    }

    private static IEnumerable<int> ReadChangedCollection()
    {
        var numbers = new List<int> { 1, 2 };

        foreach (var number in numbers)
        {
            yield return number;

            numbers.Add(number);
        }
    }

    private static IEnumerable<KeyValuePair<string, object?>> ReadMembers()
    {
        yield return new KeyValuePair<string, object?>("b", 1);

        throw new InvalidOperationException("The members cannot be read.");
    }

    #endregion

    #region nested types

    private sealed class ThrowingDictionary : Hashtable
    {
        public override IDictionaryEnumerator GetEnumerator()
        {
            throw new InvalidOperationException("The dictionary cannot be read.");
        }
    }

    private sealed class ThrowingReadOnlyDictionary : IReadOnlyDictionary<string, object?>
    {
        public int Count
            => 1;

        public IEnumerable<string> Keys
            => ["a"];

        public IEnumerable<object?> Values
            => [1];

        public object? this[string key]
            => 1;

        public bool ContainsKey(string key)
        {
            return true;
        }

        public IEnumerator<KeyValuePair<string, object?>> GetEnumerator()
        {
            throw new InvalidOperationException("The dictionary cannot be read.");
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public bool TryGetValue(string key, out object? value)
        {
            value = 1;
            return true;
        }
    }

    private sealed class ThrowingSequence : IEnumerable<int>
    {
        public IEnumerator<int> GetEnumerator()
        {
            yield return 1;

            throw new InvalidOperationException("The sequence cannot be read.");
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public override string ToString()
        {
            return "the sequence";
        }
    }

    private sealed class ThrowingText
    {
        public override string ToString()
        {
            throw new InvalidOperationException("The value has no text.");
        }
    }

    #endregion
}
