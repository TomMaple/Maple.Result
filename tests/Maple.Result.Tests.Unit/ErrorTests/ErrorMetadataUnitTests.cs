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
using Sut = Maple.Results.Error;

namespace Maple.Results.Tests.Unit.ErrorTests;

public class ErrorMetadataUnitTests
{
    #region Metadata

    [Fact]
    public void Metadata_FactoryMethod_IsEmpty()
    {
        // Act
        var sut = CreateError();

        // Assert
        sut.GetMetadata().ShouldNotBeNull();
        sut.GetMetadata().ShouldBeEmpty();
    }

    [Fact]
    public void Metadata_SequenceSourceChangedLater_IsNotAffected()
    {
        // Arrange
        var source = new Dictionary<string, object?> { ["limit"] = 100 };

        // Act
        var sut = CreateError().WithMetadata(source);
        source["limit"] = 200;
        source["added"] = true;

        // Assert
        sut.GetMetadata().Count.ShouldBe(1);
        sut.GetMetadata()["limit"].ShouldBe(100);
    }

    // Lookups ignore the case, as keys that differ only in case are one entry (ErrorMetadataKeyCaseUnitTests, #349).
    [Fact]
    public void Metadata_KeyInDifferentCase_IsFound()
    {
        // Arrange
        var sut = CreateError().WithMetadata("limit", 100);

        // Act
        var result = sut.GetMetadata().ContainsKey("Limit");

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void Metadata_ToBuilderWithoutMetadataChange_SharesReadOnlyDictionary()
    {
        // Arrange
        var original = CreateError().WithMetadata("limit", 100);

        // Act
        var copy = original.ToBuilder().WithTitle("Changed title").Build();

        // Assert
        copy.GetMetadata().ShouldBeSameAs(original.GetMetadata());
        copy.GetMetadata()["limit"].ShouldBe(100);
    }

    [Fact]
    public void Metadata_CastToMutableDictionary_CannotBeModified()
    {
        // Arrange
        var sut = CreateError().WithMetadata("limit", 100);

        // Act & Assert
        sut.GetMetadata().ShouldNotBeAssignableTo<Dictionary<string, object?>>();
        var dictionary = sut.GetMetadata().ShouldBeAssignableTo<IDictionary<string, object?>>();
        dictionary.ShouldNotBeNull();
        dictionary.IsReadOnly.ShouldBeTrue();
        Should.Throw<NotSupportedException>(() => dictionary["limit"] = 200);
        sut.GetMetadata()["limit"].ShouldBe(100);
    }

    // An extension item is written by the converter packages (Maple.Result.Serialization.SystemTextJson and NewtonsoftJson). A serializer
    // without them sees an item only through its interface (no values) or its properties (the values as they are stored).
    [Fact]
    public void Metadata_SerializedWithMicrosoftSerializerWithoutAConverter_WritesNoValues()
    {
        // Arrange
        var sut = CreateError().WithMetadata("zeta", 1).WithMetadata("alpha", 2);

        // Act
        var result = SerializationHelper.SerializeWithMicrosoft(sut);

        // Assert
        result.ShouldEndWith("\"Extensions\":[{}]}");
    }

    [Fact]
    public void Metadata_SerializedWithNewtonsoftSerializerWithoutAConverter_WritesTheValuesProperty()
    {
        // Arrange
        var sut = CreateError().WithMetadata("zeta", 1).WithMetadata("alpha", 2);

        // Act
        var result = SerializationHelper.SerializeWithNewtonsoft(sut);

        // Assert
        result.ShouldEndWith("\"Extensions\":[{\"Values\":{\"zeta\":1,\"alpha\":2}}]}");
    }

    #endregion

    #region WithMetadata

    [Fact]
    public void WithMetadata_NewKey_ReturnsCopyWithEntryAndLeavesOriginalUntouched()
    {
        // Arrange
        var original = CreateError();

        // Act
        var sut = original.WithMetadata("limit", 100);

        // Assert
        sut.ShouldNotBeSameAs(original);
        sut.GetMetadata().Count.ShouldBe(1);
        sut.GetMetadata()["limit"].ShouldBe(100);
        original.GetMetadata().ShouldBeEmpty();
    }

    [Fact]
    public void WithMetadata_ExistingKey_ReplacesValue()
    {
        // Arrange
        var original = CreateError().WithMetadata("limit", 100);

        // Act
        var sut = original.WithMetadata("limit", 200);

        // Assert
        sut.GetMetadata().Count.ShouldBe(1);
        sut.GetMetadata()["limit"].ShouldBe(200);
        original.GetMetadata()["limit"].ShouldBe(100);
    }

    [Fact]
    public void WithMetadata_NullValue_AddsEntryWithNullValue()
    {
        // Act
        var sut = CreateError().WithMetadata("traceId", null);

        // Assert
        sut.GetMetadata().Count.ShouldBe(1);
        sut.GetMetadata().ShouldContainKey("traceId");
        sut.GetMetadata()["traceId"].ShouldBeNull();
    }

    [Fact]
    public void WithMetadata_Sequence_AddsAndReplacesEntriesAndKeepsOthers()
    {
        // Arrange
        var original = CreateError().WithMetadata("limit", 100).WithMetadata("remaining", 5);

        // Act
        var sut = original.WithMetadata(new Dictionary<string, object?> { ["remaining"] = 0, ["resetAt"] = "tomorrow" });

        // Assert
        sut.GetMetadata().Count.ShouldBe(3);
        sut.GetMetadata()["limit"].ShouldBe(100);
        sut.GetMetadata()["remaining"].ShouldBe(0);
        sut.GetMetadata()["resetAt"].ShouldBe("tomorrow");
        original.GetMetadata().Count.ShouldBe(2);
        original.GetMetadata()["remaining"].ShouldBe(5);
    }

    [Fact]
    public void WithMetadata_Tuples_ReturnsCopyWithEntriesAndLeavesOriginalUntouched()
    {
        // Arrange
        var original = CreateError().WithMetadata("limit", 100);

        // Act
        var sut = original.WithMetadata(("limit", 200), ("remaining", 0));

        // Assert
        sut.GetMetadata().Count.ShouldBe(2);
        sut.GetMetadata()["limit"].ShouldBe(200);
        sut.GetMetadata()["remaining"].ShouldBe(0);
        original.GetMetadata().Count.ShouldBe(1);
        original.GetMetadata()["limit"].ShouldBe(100);
    }

    [Fact]
    public void WithMetadata_NullArgument_BindsToSequenceOverloadAndThrowsArgumentNullException()
    {
        // Arrange
        var sut = CreateError();

        // Act & Assert
        Should.Throw<ArgumentNullException>(() => sut.WithMetadata(null!));
    }

    [Fact]
    public void WithMetadata_SequenceWithNullValue_AddsEntryWithNullValue()
    {
        // Act
        var sut = CreateError().WithMetadata([new KeyValuePair<string, object?>("limit", null)]);

        // Assert
        sut.GetMetadata().ShouldContainKey("limit");
        sut.GetMetadata()["limit"].ShouldBeNull();
    }

    // No key is rejected: adding a value never throws while a failure is handled, and a package that writes a response leaves out a member
    // that the response cannot have (#393).
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void WithMetadata_EmptyOrWhitespaceKey_AddsEntry(string key)
    {
        // Act
        var sut = CreateError().WithMetadata(key, 1);

        // Assert
        sut.GetMetadata().ShouldHaveSingleItem().ShouldBe(new KeyValuePair<string, object?>(key, 1));
    }

    [Fact]
    public void WithMetadata_NullKey_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = CreateError();

        // Act & Assert
        Should.Throw<ArgumentNullException>(() => sut.WithMetadata(null!, 1));
    }

    [Theory]
    [InlineData("type")]
    [InlineData("title")]
    [InlineData("status")]
    [InlineData("detail")]
    [InlineData("instance")]
    [InlineData("errors")]
    [InlineData("detailTemplated")]
    [InlineData("Title")]
    [InlineData("STATUS")]
    [InlineData("DetailTemplated")]
    public void WithMetadata_NameOfAStandardMember_AddsEntry(string key)
    {
        // Act
        var sut = CreateError().WithMetadata(key, 1);

        // Assert
        sut.GetMetadata().ShouldHaveSingleItem().ShouldBe(new KeyValuePair<string, object?>(key, 1));
    }

    [Theory]
    [InlineData("metadata")]
    [InlineData("traceId")]
    [InlineData("id")]
    [InlineData("retry-after")]
    [InlineData("titles")]
    public void WithMetadata_NotReservedKey_AddsEntry(string key)
    {
        // Act
        var sut = CreateError().WithMetadata(key, 1);

        // Assert
        sut.GetMetadata()[key].ShouldBe(1);
    }

    [Fact]
    public void WithMetadata_SequenceWithNameOfAStandardMember_AddsEntries()
    {
        // Act
        var sut = CreateError()
            .WithMetadata([new KeyValuePair<string, object?>("limit", 1), new KeyValuePair<string, object?>("Type", 2)]);

        // Assert
        sut.GetMetadata().Count.ShouldBe(2);
        sut.GetMetadata()["Type"].ShouldBe(2);
    }

    [Fact]
    public void WithMetadata_NullSequence_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = CreateError();

        // Act & Assert
        Should.Throw<ArgumentNullException>(() => sut.WithMetadata((IEnumerable<KeyValuePair<string, object?>>)null!));
    }

    [Fact]
    public void WithMetadata_SequenceWithWhitespaceKey_AddsEntry()
    {
        // Act
        var sut = CreateError().WithMetadata([new KeyValuePair<string, object?>(" ", 1)]);

        // Assert
        sut.GetMetadata().ShouldHaveSingleItem().Key.ShouldBe(" ");
    }

    #endregion

    #region WithoutMetadata

    [Fact]
    public void WithoutMetadata_ExistingKey_ReturnsCopyWithoutEntryAndLeavesOriginalUntouched()
    {
        // Arrange
        var original = CreateError().WithMetadata("limit", 100).WithMetadata("remaining", 0);

        // Act
        var sut = original.WithoutMetadata("limit");

        // Assert
        sut.GetMetadata().Count.ShouldBe(1);
        sut.GetMetadata().ContainsKey("limit").ShouldBeFalse();
        original.GetMetadata().Count.ShouldBe(2);
    }

    [Fact]
    public void WithoutMetadata_AbsentKey_ReturnsEqualCopy()
    {
        // Arrange
        var original = CreateError().WithMetadata("limit", 100);

        // Act
        var sut = original.WithoutMetadata("missing");

        // Assert
        sut.ShouldBe(original);
        sut.GetMetadata().Count.ShouldBe(1);
    }

    [Fact]
    public void WithoutMetadata_NullKey_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = CreateError();

        // Act
        var exception = Record.Exception(() => sut.WithoutMetadata(null!));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>();
        var argumentNullException = exception as ArgumentNullException;
        argumentNullException.ShouldNotBeNull();
        argumentNullException.ParamName.ShouldBe("key");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" limit ")]
    [InlineData("type")]
    public void WithoutMetadata_KeyThatIsNotStored_ReturnsEqualCopy(string key)
    {
        // Arrange
        var original = CreateError().WithMetadata("limit", 100);

        // Act
        var sut = original.WithoutMetadata(key);

        // Assert
        sut.ShouldBe(original);
        sut.GetMetadata().Count.ShouldBe(1);
    }

    [Fact]
    public void WithoutMetadata_NoKey_ReturnsCopyWithoutEntriesAndLeavesOriginalUntouched()
    {
        // Arrange
        var original = CreateError().WithMetadata("limit", 100).WithMetadata("remaining", 0);

        // Act
        var sut = original.WithoutMetadata();

        // Assert
        sut.GetMetadata().ShouldBeEmpty();
        sut.Title.ShouldBe(original.Title);
        original.GetMetadata().Count.ShouldBe(2);
    }

    [Fact]
    public void WithoutMetadata_NoKeyAndNoEntries_ReturnsEqualCopy()
    {
        // Arrange
        var original = CreateError();

        // Act
        var sut = original.WithoutMetadata();

        // Assert
        sut.ShouldBe(original);
        sut.GetMetadata().ShouldBeEmpty();
    }

    #endregion

    #region TryGetMetadata

    [Fact]
    public void TryGetMetadata_ValueOfRequestedType_ReturnsValue()
    {
        // Arrange
        var sut = CreateError().WithMetadata("limit", 100);

        // Act
        var found = sut.TryGetMetadata<int>("limit", out var value);

        // Assert
        found.ShouldBeTrue();
        value.ShouldBe(100);
    }

    [Fact]
    public void TryGetMetadata_NullableTarget_ReturnsValue()
    {
        // Arrange
        var sut = CreateError().WithMetadata("limit", 100);

        // Act
        var found = sut.TryGetMetadata<int?>("limit", out var value);

        // Assert
        found.ShouldBeTrue();
        value.ShouldBe(100);
    }

    [Fact]
    public void TryGetMetadata_BaseTypeOrInterfaceOfTheValue_ReturnsTheValue()
    {
        // Arrange
        var sut = CreateError().WithMetadata("policy", "monthly");

        // Act
        var objectFound = sut.TryGetMetadata<object>("policy", out var asObject);
        var interfaceFound = sut.TryGetMetadata<IComparable>("policy", out var asComparable);

        // Assert
        objectFound.ShouldBeTrue();
        asObject.ShouldBe("monthly");
        interfaceFound.ShouldBeTrue();
        asComparable.ShouldBe("monthly");
    }

    [Fact]
    public void TryGetMetadata_ValueOfATypeThatIsNotBuiltIn_ReturnsTheSameInstance()
    {
        // Arrange
        var version = new Version(1, 2);
        var sut = CreateError().WithMetadata("version", version);

        // Act
        var found = sut.TryGetMetadata<Version>("version", out var value);

        // Assert
        found.ShouldBeTrue();
        value.ShouldBeSameAs(version);
        sut.GetMetadata()["version"].ShouldBeSameAs(version);
    }

    [Fact]
    public void TryGetMetadata_ValueOfATypeThatIsNotBuiltInReadAsAnotherType_ReturnsFalse()
    {
        // Arrange
        var sut = CreateError().WithMetadata("version", new Version(1, 2));

        // Act
        var found = sut.TryGetMetadata<string>("version", out var value);

        // Assert
        found.ShouldBeFalse();
        value.ShouldBeNull();
    }

    [Fact]
    public void TryGetMetadata_EnumValue_ReturnsItAsTheEnumOnly()
    {
        // Arrange
        var sut = CreateError().WithMetadata("level", TestLevel.High);

        // Act
        var enumFound = sut.TryGetMetadata<TestLevel>("level", out var level);
        var numberFound = sut.TryGetMetadata<int>("level", out _);

        // Assert
        enumFound.ShouldBeTrue();
        level.ShouldBe(TestLevel.High);
        numberFound.ShouldBeFalse();
    }

    [Fact]
    public void TryGetMetadata_TextReadAsAGuidOrADate_ReturnsValue()
    {
        // Arrange
        var sut = CreateError().WithMetadata("id", "6f9619ff-8b86-d011-b42d-00c04fc964ff").WithMetadata("when", "2026-12-18");

        // Act
        var guidFound = sut.TryGetMetadata<Guid>("id", out var id);
        var dateFound = sut.TryGetMetadata<DateOnly>("when", out var when);

        // Assert
        guidFound.ShouldBeTrue();
        id.ShouldBe(Guid.Parse("6f9619ff-8b86-d011-b42d-00c04fc964ff"));
        dateFound.ShouldBeTrue();
        when.ShouldBe(new DateOnly(2026, 12, 18));
    }

    [Fact]
    public void TryGetMetadata_DateReadAsText_ReturnsItsText()
    {
        // Arrange
        var sut = CreateError().WithMetadata("when", new DateOnly(2026, 12, 18));

        // Act
        var found = sut.TryGetMetadata<string>("when", out var value);

        // Assert
        found.ShouldBeTrue();
        value.ShouldBe("2026-12-18");
    }

    [Fact]
    public void TryGetMetadata_ArrayOfNumbersReadAsAList_ReturnsPlainValues()
    {
        // Arrange
        var sut = CreateError().WithMetadata("ids", new[] { 1, 2 });

        // Act
        var found = sut.TryGetMetadata<IReadOnlyList<object?>>("ids", out var value);

        // Assert
        found.ShouldBeTrue();
        value.ShouldBe([1L, 2L]);
    }

    [Fact]
    public void TryGetMetadata_ListOfObjectsReadAsAList_ReturnsTheSameInstance()
    {
        // Arrange
        var list = new List<object?> { 1, "a" };
        var sut = CreateError().WithMetadata("values", list);

        // Act
        var found = sut.TryGetMetadata<IReadOnlyList<object?>>("values", out var value);

        // Assert
        found.ShouldBeTrue();
        value.ShouldBeSameAs(list);
    }

    [Fact]
    public void TryGetMetadata_DictionaryOfNumbersReadAsADictionary_ReturnsPlainValues()
    {
        // Arrange
        var sut = CreateError().WithMetadata("counts", new Dictionary<string, int> { ["a"] = 1 });

        // Act
        var found = sut.TryGetMetadata<IReadOnlyDictionary<string, object?>>("counts", out var value);

        // Assert
        found.ShouldBeTrue();
        value.ShouldHaveSingleItem().ShouldBe(new KeyValuePair<string, object?>("a", 1L));
    }

    [Fact]
    public void TryGetMetadata_NumberReadAsAList_ReturnsFalse()
    {
        // Arrange
        var sut = CreateError().WithMetadata("limit", 100);

        // Act
        var listFound = sut.TryGetMetadata<IReadOnlyList<object?>>("limit", out var list);
        var dictionaryFound = sut.TryGetMetadata<IReadOnlyDictionary<string, object?>>("limit", out var dictionary);

        // Assert
        listFound.ShouldBeFalse();
        list.ShouldBeNull();
        dictionaryFound.ShouldBeFalse();
        dictionary.ShouldBeNull();
    }

    // A number is read as any numeric type that holds it, as it is the same number after the error was written and read (#393).
    [Fact]
    public void TryGetMetadata_IntegerReadAsLong_ReturnsValue()
    {
        // Arrange
        var sut = CreateError().WithMetadata("limit", 100);

        // Act
        var found = sut.TryGetMetadata<long>("limit", out var value);

        // Assert
        found.ShouldBeTrue();
        value.ShouldBe(100L);
    }

    [Fact]
    public void TryGetMetadata_LongReadAsInteger_ReturnsValue()
    {
        // Arrange
        var sut = CreateError().WithMetadata("limit", 100L);

        // Act
        var found = sut.TryGetMetadata<int>("limit", out var value);

        // Assert
        found.ShouldBeTrue();
        value.ShouldBe(100);
    }

    [Fact]
    public void TryGetMetadata_LongOutOfTheRangeOfInteger_ReturnsFalse()
    {
        // Arrange
        var sut = CreateError().WithMetadata("limit", long.MaxValue);

        // Act
        var found = sut.TryGetMetadata<int>("limit", out var value);

        // Assert
        found.ShouldBeFalse();
        value.ShouldBe(0);
    }

    [Fact]
    public void TryGetMetadata_StringReadAsInteger_ReturnsFalse()
    {
        // Arrange
        var sut = CreateError().WithMetadata("limit", "100");

        // Act
        var found = sut.TryGetMetadata<int>("limit", out var value);

        // Assert
        found.ShouldBeFalse();
        value.ShouldBe(0);
    }

    // A number or a text is not read as an enum: an enum is read only when the value is one.
    [Fact]
    public void TryGetMetadata_NumberOfAnEnumReadAsInteger_ReturnsValue()
    {
        // Arrange
        var sut = CreateError().WithMetadata("level", (int)TestLevel.High);

        // Act
        var found = sut.TryGetMetadata<int>("level", out var value);

        // Assert
        found.ShouldBeTrue();
        ((TestLevel)value).ShouldBe(TestLevel.High);
    }

    [Fact]
    public void TryGetMetadata_IntegerReadAsEnum_ReturnsFalse()
    {
        // Arrange
        var sut = CreateError().WithMetadata("level", 2);

        // Act
        var found = sut.TryGetMetadata<TestLevel>("level", out _);

        // Assert
        found.ShouldBeFalse();
    }

    [Fact]
    public void TryGetMetadata_NameReadAsEnum_ReturnsFalse()
    {
        // Arrange
        var sut = CreateError().WithMetadata("level", nameof(TestLevel.High));

        // Act
        var found = sut.TryGetMetadata<TestLevel>("level", out var value);

        // Assert
        found.ShouldBeFalse();
        value.ShouldBe(default);
    }

    [Fact]
    public void TryGetMetadata_NullValue_ReturnsFalse()
    {
        // Arrange
        var sut = CreateError().WithMetadata("traceId", null);

        // Act
        var stringFound = sut.TryGetMetadata<string?>("traceId", out var asString);
        var objectFound = sut.TryGetMetadata<object>("traceId", out var asObject);
        var nullableFound = sut.TryGetMetadata<int?>("traceId", out var asNullable);

        // Assert
        stringFound.ShouldBeFalse();
        asString.ShouldBeNull();
        objectFound.ShouldBeFalse();
        asObject.ShouldBeNull();
        nullableFound.ShouldBeFalse();
        asNullable.ShouldBeNull();
    }

    [Fact]
    public void TryGetMetadata_MissingKey_ReturnsFalse()
    {
        // Arrange
        var sut = CreateError();

        // Act
        var found = sut.TryGetMetadata<int>("limit", out var value);

        // Assert
        found.ShouldBeFalse();
        value.ShouldBe(0);
    }

    [Fact]
    public void TryGetMetadata_NullKey_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = CreateError().WithMetadata("limit", 100);

        // Act
        var exception = Record.Exception(() => sut.TryGetMetadata<int>(null!, out _));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>();
        var argumentNullException = exception as ArgumentNullException;
        argumentNullException.ShouldNotBeNull();
        argumentNullException.ParamName.ShouldBe("key");
    }

    [Fact]
    public void TryGetMetadata_ListReadAsInteger_ReturnsFalse()
    {
        // Arrange
        var sut = CreateError().WithMetadata("limit", new[] { 100 });

        // Act
        var found = sut.TryGetMetadata<int>("limit", out _);

        // Assert
        found.ShouldBeFalse();
    }

    #endregion

    #region helper methods

    private static Sut CreateError()
    {
        return Sut.LimitExceeded(
            ErrorUri.Tag("tag:test.com,2024:test"),
            "Test title",
            "Test detail");
    }

    #endregion

    #region padded keys

    // See issue #203: a key is not trimmed. Since #393 a padded key is stored as it is, and the package that writes a response leaves it out.

    [Theory]
    [InlineData(" type")]
    [InlineData("type ")]
    [InlineData("\tlimit")]
    [InlineData(" limit ")]
    public void WithMetadata_PaddedKey_AddsEntryWithTheKeyAsItIs(string key)
    {
        // Act
        var sut = CreateError().WithMetadata(key, 1);

        // Assert
        sut.GetMetadata().ShouldHaveSingleItem().Key.ShouldBe(key);
        sut.GetMetadata().ContainsKey(key.Trim()).ShouldBeFalse();
    }

    [Fact]
    public void WithMetadata_SequenceWithPaddedKey_AddsEntries()
    {
        // Act
        var sut = CreateError()
            .WithMetadata([new KeyValuePair<string, object?>("limit", 1), new KeyValuePair<string, object?>("type ", 1)]);

        // Assert
        sut.GetMetadata().Keys.ShouldBe(["limit", "type "]);
    }

    [Fact]
    public void WithMetadata_TuplesWithPaddedKey_AddsEntries()
    {
        // Act
        var sut = CreateError().WithMetadata(("limit", 1), (" type", 1));

        // Assert
        sut.GetMetadata().Keys.ShouldBe(["limit", " type"]);
    }

    [Fact]
    public void WithMetadata_KeyWithWhiteSpaceInside_AddsEntry()
    {
        // Act
        var sut = CreateError().WithMetadata("retry after", 30);

        // Assert
        sut.GetMetadata()["retry after"].ShouldBe(30);
    }

    #endregion

    #region nested types

    private enum TestLevel
    {
        Low = 1,
        High = 2
    }

    #endregion
}
