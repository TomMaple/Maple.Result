// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Tests.Unit.TestingInfrastructure.TestData;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.Json;
using Sut = Maple.Results.Metadata;

namespace Maple.Results.Tests.Unit.ErrorExtensions.Items;

public sealed class MetadataUnitTests
{
    #region Empty

    [Fact]
    public void Empty_Always_HasNoValues()
    {
        // Act
        var sut = Sut.Empty;

        // Assert
        sut.Values.ShouldBeEmpty();
        sut.Write().ShouldBe("{}");
    }

    #endregion

    #region Values

    [Fact]
    public void Values_KeyInAnotherCase_IsFound()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100);

        // Act & Assert
        sut.Values.ContainsKey("LIMIT").ShouldBeTrue();
        sut.Values["Limit"].ShouldBe(100);
    }

    [Fact]
    public void Values_CastToMutableDictionary_CannotBeChanged()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100);

        // Act
        var exception = Record.Exception(() => ((IDictionary<string, object?>)sut.Values).Add("unit", "reports"));

        // Assert
        exception.ShouldBeOfType<NotSupportedException>();
    }

    #endregion

    #region With

    [Fact]
    public void With_NewKey_ReturnsACopyWithTheValueAndLeavesTheItemUntouched()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100);

        // Act
        var result = sut.With("unit", "reports");

        // Assert
        result.ShouldNotBeSameAs(sut);
        result.Values.Count.ShouldBe(2);
        result.Values["unit"].ShouldBe("reports");
        sut.Values.Count.ShouldBe(1);
        Sut.Empty.Values.ShouldBeEmpty();
    }

    [Fact]
    public void With_KeyThatDiffersOnlyInCase_ReplacesTheValueAndTheSpelling()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100);

        // Act
        var result = sut.With("LIMIT", 200);

        // Assert
        result.Values.ShouldHaveSingleItem().ShouldBe(new KeyValuePair<string, object?>("LIMIT", 200));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" padded ")]
    [InlineData("type")]
    [InlineData("status")]
    [InlineData("errors")]
    public void With_KeyThatAResponseCannotHave_KeepsTheValue(string key)
    {
        // Act
        var sut = Sut.Empty.With(key, 1);

        // Assert
        sut.Values[key].ShouldBe(1);
    }

    [Fact]
    public void With_ValueOfAnyType_KeepsTheInstance()
    {
        // Arrange
        var value = new Version(1, 2);

        // Act
        var sut = Sut.Empty.With("version", value);

        // Assert
        sut.Values["version"].ShouldBeSameAs(value);
    }

    [Fact]
    public void With_NullValue_KeepsTheKey()
    {
        // Act
        var sut = Sut.Empty.With("traceId", null);

        // Assert
        sut.Values.ShouldHaveSingleItem().ShouldBe(new KeyValuePair<string, object?>("traceId", null));
    }

    [Fact]
    public void With_NullKey_ThrowsArgumentNullException()
    {
        // Act
        var exception = Record.Exception(() => Sut.Empty.With(null!, 1));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("key");
    }

    #endregion

    #region Without

    [Fact]
    public void Without_KeyInAnotherCase_ReturnsACopyWithoutTheValue()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100).With("unit", "reports");

        // Act
        var result = sut.Without("LIMIT");

        // Assert
        result.Values.ShouldHaveSingleItem().Key.ShouldBe("unit");
        sut.Values.Count.ShouldBe(2);
    }

    [Fact]
    public void Without_AbsentKey_ReturnsTheSameItem()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100);

        // Act
        var result = sut.Without("unit");

        // Assert
        result.ShouldBeSameAs(sut);
    }

    [Fact]
    public void Without_NullKey_ThrowsArgumentNullException()
    {
        // Act
        var exception = Record.Exception(() => Sut.Empty.Without(null!));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("key");
    }

    #endregion

    #region Equals

    [Fact]
    public void Equals_SameValuesAddedInAnotherOrder_ReturnsTrue()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100).With("unit", "reports");
        var other = Sut.Empty.With("unit", "reports").With("limit", 100);

        // Act & Assert
        sut.Equals(other).ShouldBeTrue();
        sut.Equals((object)other).ShouldBeTrue();
        sut.GetHashCode().ShouldBe(other.GetHashCode());
    }

    [Fact]
    public void Equals_SameItem_ReturnsTrue()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100);

        // Act & Assert
        sut.Equals(sut).ShouldBeTrue();
    }

    [Fact]
    public void Equals_EqualValuesOfATypeThatIsNotBuiltIn_ReturnsTrue()
    {
        // Arrange
        var sut = Sut.Empty.With("version", new Version(1, 2));
        var other = Sut.Empty.With("version", new Version(1, 2));

        // Act & Assert
        sut.Equals(other).ShouldBeTrue();
        sut.GetHashCode().ShouldBe(other.GetHashCode());
    }

    [Fact]
    public void Equals_AnotherValueOfATypeThatIsNotBuiltIn_ReturnsFalse()
    {
        // Arrange
        var sut = Sut.Empty.With("version", new Version(1, 2));
        var other = Sut.Empty.With("version", new Version(1, 3));

        // Act & Assert
        sut.Equals(other).ShouldBeFalse();
    }

    [Fact]
    public void Equals_SameNumberOfAnotherType_ReturnsFalse()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100);
        var other = Sut.Empty.With("limit", 100L);

        // Act & Assert
        sut.Equals(other).ShouldBeFalse();
    }

    [Fact]
    public void Equals_ListsWithEqualElementsInTheSameOrder_ReturnsTrue()
    {
        // Arrange
        var sut = Sut.Empty.With("ids", new[] { 1, 2 });
        var other = Sut.Empty.With("ids", new List<int> { 1, 2 });

        // Act & Assert
        sut.Equals(other).ShouldBeTrue();
        sut.GetHashCode().ShouldBe(other.GetHashCode());
    }

    [Fact]
    public void Equals_ListsWithTheElementsInAnotherOrder_ReturnsFalse()
    {
        // Arrange
        var sut = Sut.Empty.With("ids", new[] { 1, 2 });
        var other = Sut.Empty.With("ids", new[] { 2, 1 });

        // Act & Assert
        sut.Equals(other).ShouldBeFalse();
    }

    [Fact]
    public void Equals_DictionariesWithKeysOfDifferentTypes_ReturnsFalse()
    {
        // Arrange
        var sut = Sut.Empty.With("limits", new Dictionary<int, int> { [1] = 1 });
        var other = Sut.Empty.With("limits", ImmutableDictionary<string, int>.Empty.Add("1", 1));

        // Act & Assert
        sut.Equals(other).ShouldBeFalse();
        other.Equals(sut).ShouldBeFalse();
    }

    [Fact]
    public void Equals_DictionaryThatIgnoresCaseWithAnotherSpellingOfAKey_ReturnsFalse()
    {
        // Arrange
        var sut = Sut.Empty.With("limits", new Dictionary<string, int> { ["A"] = 1 });
        var other = Sut.Empty.With("limits", new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { ["a"] = 1 });

        // Act & Assert
        sut.Equals(other).ShouldBeFalse();
        other.Equals(sut).ShouldBeFalse();
    }

    [Fact]
    public void Equals_DefaultImmutableArrays_ReturnsTrue()
    {
        // Arrange
        var sut = Sut.Empty.With("ids", default(ImmutableArray<int>));
        var other = Sut.Empty.With("ids", default(ImmutableArray<int>));

        // Act & Assert
        sut.Equals(other).ShouldBeTrue();
        sut.GetHashCode().ShouldBe(other.GetHashCode());
    }

    [Fact]
    public void Equals_ErrorsWithADefaultImmutableArrayAndAList_ReturnsFalse()
    {
        // Arrange
        var error = Error.Failure(ErrorUri.None, "T").WithMetadata("ids", default(ImmutableArray<int>));
        var other = Error.Failure(ErrorUri.None, "T").WithMetadata("ids", new[] { 1 });

        // Act & Assert
        error.Equals(other).ShouldBeFalse();
        other.Equals(error).ShouldBeFalse();
    }

    [Fact]
    public void Equals_KeyThatDiffersOnlyInCase_ReturnsFalse()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100);
        var other = Sut.Empty.With("LIMIT", 100);

        // Act & Assert
        sut.Equals(other).ShouldBeFalse();
    }

    [Fact]
    public void Equals_AnotherKey_ReturnsFalse()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100);
        var other = Sut.Empty.With("unit", 100);

        // Act & Assert
        sut.Equals(other).ShouldBeFalse();
    }

    [Fact]
    public void Equals_AnotherNumberOfValues_ReturnsFalse()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100);
        var other = sut.With("unit", "reports");

        // Act & Assert
        sut.Equals(other).ShouldBeFalse();
    }

    [Fact]
    public void Equals_NullValueAndAnotherValue_ReturnsFalse()
    {
        // Arrange
        var sut = Sut.Empty.With("traceId", null);
        var other = Sut.Empty.With("traceId", "abc");

        // Act & Assert
        sut.Equals(other).ShouldBeFalse();
        other.Equals(sut).ShouldBeFalse();
    }

    [Fact]
    public void Equals_NullOrAnotherType_ReturnsFalse()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100);

        // Act & Assert
        sut.Equals(null).ShouldBeFalse();
        sut.Equals((object?)null).ShouldBeFalse();
        sut.Equals("limit").ShouldBeFalse();
    }

    #endregion

    #region Write

    [Fact]
    public void Write_Values_WritesAJsonObjectInTheOrderOfTheKeys()
    {
        // Arrange
        var sut = Sut.Empty.With("unit", "reports").With("limit", 100).With("flags", new object?[] { true, null });

        // Act
        var result = sut.Write();

        // Assert
        result.ShouldBe("""{"flags":[true,null],"limit":{"$type":"System.Int32","$text":"100"},"unit":"reports"}""");
    }

    [Theory]
    [MemberData(nameof(MetadataValueTestData.WrittenValues), MemberType = typeof(MetadataValueTestData))]
    public void Write_ValueOfABuiltInType_WritesItWithItsType(object? value, string expectedJson)
    {
        // Arrange
        var sut = Sut.Empty.With("value", value);

        // Act
        var result = sut.Write();

        // Assert
        result.ShouldBe("{\"value\":" + expectedJson + "}");
    }

    [Theory]
    [InlineData(60)]
    [InlineData(0)]
    [InlineData(-300)]
    [InlineData(330)]
    [InlineData(-210)]
    [InlineData(840)]
    [InlineData(-720)]
    public void Write_DateTimeOffsetWithAnOffset_IsReadBackWithItsOffset(int offsetMinutes)
    {
        // Arrange
        var offset = TimeSpan.FromMinutes(offsetMinutes);
        var moment = new DateTimeOffset(2026, 12, 18, 9, 30, 15, 250, offset);
        var sut = Sut.Empty.With("moment", moment);

        // Act
        var result = Sut.TryRead(sut.Write(), out var read);

        // Assert
        result.ShouldBeTrue();
        var readMoment = read!.Values["moment"].ShouldBeOfType<DateTimeOffset>();
        readMoment.ShouldBe(moment);
        readMoment.Offset.ShouldBe(offset);
    }

    [Theory]
    [InlineData("$type")]
    [InlineData("$members")]
    public void Write_DictionaryWithAKeyOfTheFormat_WritesItSoThatItIsReadBackAsADictionary(string key)
    {
        // Arrange
        var dictionary = new Dictionary<string, object?> { [key] = "System.Int32", ["$text"] = "1" };
        var sut = Sut.Empty.With("value", dictionary);

        // Act
        var written = sut.Write();
        var result = Sut.TryRead(written, out var read);

        // Assert
        written.ShouldStartWith("""{"value":{"$members":{""");
        result.ShouldBeTrue();
        var value = read!.Values["value"].ShouldBeAssignableTo<IReadOnlyDictionary<string, object?>>()!;
        value.Count.ShouldBe(2);
        value[key].ShouldBe("System.Int32");
        value["$text"].ShouldBe("1");
    }

    [Fact]
    public void Write_DictionaryWithTheKeysOfATypedValue_WritesItInAWrapper()
    {
        // Arrange
        var dictionary = new Dictionary<string, object?> { ["$type"] = "System.Int32", ["$text"] = "1" };
        var sut = Sut.Empty.With("value", dictionary);

        // Act
        var result = sut.Write();

        // Assert
        result.ShouldBe("""{"value":{"$members":{"$text":"1","$type":"System.Int32"}}}""");
    }

    [Fact]
    public void Write_JsonElement_WritesItsJsonWithoutTypes()
    {
        // Arrange
        using var document = JsonDocument.Parse("""{"n":[1,2.5],"$type":"x"}""");
        var sut = Sut.Empty.With("json", document.RootElement);

        // Act
        var written = sut.Write();
        var result = Sut.TryRead(written, out var read);

        // Assert
        written.ShouldBe("""{"json":{"$members":{"$type":"x","n":[1,2.5]}}}""");
        result.ShouldBeTrue();
        var json = read!.Values["json"].ShouldBeAssignableTo<IReadOnlyDictionary<string, object?>>()!;
        json["n"].ShouldBeAssignableTo<IReadOnlyList<object?>>()!.ShouldBe([1L, 2.5m]);
    }

    [Fact]
    public void Write_DictionariesWithAKeyOfTheFormatNestedAsDeepAsAnItemWrites_IsReadBack()
    {
        // Arrange
        object? nested = "leaf";

        for (var depth = 0; depth < 64; depth++)
            nested = new Dictionary<string, object?> { ["$type"] = nested };

        var sut = Sut.Empty.With("deep", nested);

        // Act
        var result = Sut.TryRead(sut.Write(), out var read);

        // Assert
        result.ShouldBeTrue();
        read!.Equals(sut).ShouldBeTrue();
    }

    [Fact]
    public void Write_ListsAndDictionariesOfBuiltInValues_WritesThem()
    {
        // Arrange
        var counts = new Dictionary<string, int> { ["b"] = 2, ["a"] = 1 };
        var sut = Sut.Empty.With("ids", new[] { 1, 2 }).With("names", new List<string> { "a" }).With("counts", counts);

        // Act
        var result = sut.Write();

        // Assert
        var one = MetadataValueTestData.Typed("System.Int32", "1");
        var two = MetadataValueTestData.Typed("System.Int32", "2");
        result.ShouldBe($$"""{"counts":{"a":{{one}},"b":{{two}}},"ids":[{{one}},{{two}}],"names":["a"]}""");
    }

    [Fact]
    public void Write_ValueOfATypeThatIsNotBuiltIn_LeavesItOut()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100).With("version", new Version(1, 2));

        // Act
        var result = sut.Write();

        // Assert
        result.ShouldBe("""{"limit":{"$type":"System.Int32","$text":"100"}}""");
    }

    [Fact]
    public void Write_ListWithAValueOfATypeThatIsNotBuiltIn_LeavesTheListOut()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100).With("versions", new object?[] { 1, new Version(1, 2) });

        // Act
        var result = sut.Write();

        // Assert
        result.ShouldBe("""{"limit":{"$type":"System.Int32","$text":"100"}}""");
    }

    [Fact]
    public void Write_DictionaryWithAKeyThatIsNotAText_LeavesTheDictionaryOut()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100).With("names", new Dictionary<int, string> { [1] = "a" });

        // Act
        var result = sut.Write();

        // Assert
        result.ShouldBe("""{"limit":{"$type":"System.Int32","$text":"100"}}""");
    }

    [Fact]
    public void Write_ListThatHoldsItself_LeavesTheListOut()
    {
        // Arrange
        var list = new List<object?>();
        list.Add(list);
        var sut = Sut.Empty.With("limit", 100).With("cycle", list);

        // Act
        var result = sut.Write();

        // Assert
        result.ShouldBe("""{"limit":{"$type":"System.Int32","$text":"100"}}""");
    }

    [Fact]
    public void Write_ListNestedAsDeepAsAnItemWrites_IsReadBack()
    {
        // Arrange
        object? nested = "leaf";

        for (var depth = 0; depth < 64; depth++)
            nested = new[] { nested };

        var sut = Sut.Empty.With("deep", nested);

        // Act
        var result = Sut.TryRead(sut.Write(), out var read);

        // Assert
        result.ShouldBeTrue();
        read!.Values.ShouldHaveSingleItem().Key.ShouldBe("deep");
    }

    [Fact]
    public void Write_ListNestedDeeperThanAnItemWrites_LeavesItOut()
    {
        // Arrange
        object? nested = "leaf";

        for (var depth = 0; depth < 65; depth++)
            nested = new[] { nested };

        var sut = Sut.Empty.With("deep", nested);

        // Act
        var result = sut.Write();

        // Assert
        result.ShouldBe("{}");
    }

    [Fact]
    public void Write_SameValuesAddedInAnotherOrder_WritesTheSameText()
    {
        // Arrange
        var first = Sut.Empty.With("limit", 100).With("unit", "reports");
        var second = Sut.Empty.With("unit", "reports").With("limit", 100);

        // Act & Assert
        second.Write().ShouldBe(first.Write());
    }

    #endregion

    #region TryRead

    [Fact]
    public void TryRead_WrittenText_ReadsTheValuesWithTheirTypes()
    {
        // Arrange
        var nested = new Dictionary<string, decimal> { ["a"] = 1.5m };
        var written = Sut.Empty.With("limit", 100).With("when", new DateOnly(2026, 12, 18)).With("nested", nested).With("none", null);

        // Act
        var result = Sut.TryRead(written.Write(), out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Values.Count.ShouldBe(4);
        sut.Values["limit"].ShouldBeOfType<int>().ShouldBe(100);
        sut.Values["WHEN"].ShouldBe(new DateOnly(2026, 12, 18));
        sut.Values["nested"].ShouldBeAssignableTo<IReadOnlyDictionary<string, object?>>()!["a"].ShouldBeOfType<decimal>().ShouldBe(1.5m);
        sut.Values["none"].ShouldBeNull();
        sut.Write().ShouldBe(written.Write());
        sut.Equals(written).ShouldBeTrue();
    }

    [Theory]
    [MemberData(nameof(MetadataValueTestData.WrittenValues), MemberType = typeof(MetadataValueTestData))]
    public void TryRead_WrittenValueOfABuiltInType_ReadsTheSameValueOfTheSameType(object? value, string json)
    {
        // Arrange
        var text = "{\"value\":" + json + "}";

        // Act
        var result = Sut.TryRead(text, out var sut);

        // Assert
        result.ShouldBeTrue();
        var read = sut!.Values["value"];
        read.ShouldBe(value);
        read?.GetType().ShouldBe(value?.GetType());
    }

    [Fact]
    public void TryRead_DateTimeOffsetWrittenWithZ_ReadsItAsUtc()
    {
        // Arrange
        var text = "{\"moment\":" + MetadataValueTestData.Typed("System.DateTimeOffset", "2026-12-18T09:30:15Z") + "}";

        // Act
        var result = Sut.TryRead(text, out var sut);

        // Assert
        result.ShouldBeTrue();
        var moment = sut!.Values["moment"].ShouldBeOfType<DateTimeOffset>();
        moment.ShouldBe(new DateTimeOffset(2026, 12, 18, 9, 30, 15, TimeSpan.Zero));
        moment.Offset.ShouldBe(TimeSpan.Zero);
    }

    [Fact]
    public void TryRead_ListOfWrittenValues_ReadsAReadOnlyListOfTheSameValues()
    {
        // Arrange
        var written = Sut.Empty.With("ids", new object?[] { 1, 2L, "three", null });

        // Act
        var result = Sut.TryRead(written.Write(), out var sut);

        // Assert
        result.ShouldBeTrue();
        var ids = sut!.Values["ids"].ShouldBeAssignableTo<IReadOnlyList<object?>>()!;
        ids.ShouldBe([1, 2L, "three", null]);
        ids[0].ShouldBeOfType<int>();
        ids[1].ShouldBeOfType<long>();
        Record.Exception(() => ((IList<object?>)ids).Add(4)).ShouldBeOfType<NotSupportedException>();
    }

    // A text that other code wrote as plain JSON is read too: a number without a type is the narrowest type that holds it.
    [Fact]
    public void TryRead_PlainJson_ReadsPlainValues()
    {
        // Act
        var result = Sut.TryRead("""{"limit":100,"big":18446744073709551615,"price":1.50,"list":[1,"a"],"nested":{"on":true,"off":false}}""", out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Values["limit"].ShouldBe(100L);
        sut.Values["big"].ShouldBe(ulong.MaxValue);
        sut.Values["price"].ShouldBe(1.50m);
        sut.Values["list"].ShouldBeAssignableTo<IReadOnlyList<object?>>()!.ShouldBe([1L, "a"]);
        var nested = sut.Values["nested"].ShouldBeAssignableTo<IReadOnlyDictionary<string, object?>>()!;
        nested["on"].ShouldBe(true);
        nested["off"].ShouldBe(false);
    }

    [Fact]
    public void TryRead_TypeNameThatIsNotBuiltIn_KeepsTheTypeNameAndTheText()
    {
        // Act
        var result = Sut.TryRead("""{"plan":{"$type":"Acme.Plan","$text":"basic"}}""", out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Values["plan"].ShouldBe(new UnresolvedMetadataValue("Acme.Plan", "basic"));
    }

    [Theory]
    [InlineData("System.Int32", "many")]
    [InlineData("System.Byte", "300")]
    [InlineData("System.Double", "many")]
    [InlineData("System.Single", "")]
    [InlineData("System.Char", "ab")]
    [InlineData("System.Guid", "1")]
    [InlineData("System.DateOnly", "18.12.2026")]
    public void TryRead_TextThatTheTypeCannotRead_KeepsTheTypeNameAndTheText(string typeName, string text)
    {
        // Arrange
        var json = "{\"value\":" + MetadataValueTestData.Typed(typeName, text) + "}";

        // Act
        var result = Sut.TryRead(json, out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Values["value"].ShouldBe(new UnresolvedMetadataValue(typeName, text));
    }

    [Theory]
    [InlineData("""{"$type":"System.Int32"}""", 1)]
    [InlineData("""{"$text":"1","other":"System.Int32"}""", 2)]
    [InlineData("""{"$type":"System.Int32","$text":"1","more":true}""", 3)]
    [InlineData("""{"$type":1,"$text":"1"}""", 2)]
    [InlineData("""{"$type":"System.Int32","$text":1}""", 2)]
    [InlineData("""{"$members":1}""", 1)]
    [InlineData("""{"$members":{},"more":true}""", 2)]
    public void TryRead_ObjectThatOnlyLooksLikeAValueOfTheFormat_ReadsADictionary(string json, int expectedCount)
    {
        // Arrange
        var text = "{\"value\":" + json + "}";

        // Act
        var result = Sut.TryRead(text, out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Values["value"].ShouldBeAssignableTo<IReadOnlyDictionary<string, object?>>()!.Count.ShouldBe(expectedCount);
    }

    [Fact]
    public void TryRead_ObjectNestedDeeperThanAnItemWrites_ReturnsFalse()
    {
        // Arrange
        var value = "{\"deep\":" + string.Concat(Enumerable.Repeat("{\"a\":", 65)) + "1" + new string('}', 65) + "}";

        // Act
        var result = Sut.TryRead(value, out var sut);

        // Assert
        result.ShouldBeFalse();
        sut.ShouldBeNull();
    }

    [Fact]
    public void TryRead_ValueNestedDeeperThanAnItemWrites_ReturnsFalse()
    {
        // Arrange
        var value = "{\"deep\":" + new string('[', 65) + new string(']', 65) + "}";

        // Act
        var result = Sut.TryRead(value, out var sut);

        // Assert
        result.ShouldBeFalse();
        sut.ShouldBeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t\r\n")]
    [InlineData("{")]
    [InlineData("[1]")]
    [InlineData("\"text\"")]
    public void TryRead_TextThatIsNotAJsonObject_ReturnsFalse(string? value)
    {
        // Act
        var result = Sut.TryRead(value, out var sut);

        // Assert
        result.ShouldBeFalse();
        sut.ShouldBeNull();
    }

    [Fact]
    public void TryRead_KeysThatDifferOnlyInCase_KeepsTheLast()
    {
        // Act
        var result = Sut.TryRead("""{"limit":1,"LIMIT":2}""", out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Values.ShouldHaveSingleItem().ShouldBe(new KeyValuePair<string, object?>("LIMIT", 2L));
    }

    #endregion

    #region MemberName

    [Fact]
    public void MemberName_Always_IsMetadata()
    {
        // Arrange
        IErrorExtension sut = Sut.Empty;

        // Act
        var result = sut.ShouldBeAssignableTo<IPublicErrorExtension>()!.MemberName;

        // Assert
        result.ShouldBe("metadata");
        Sut.MemberName.ShouldBe("metadata");
    }

    #endregion

    #region GetValue

    [Fact]
    public void GetValue_Values_ReturnsThemAsPlainValues()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100).With("unit", "reports").With("tags", new[] { "a", "b" }).With("when", new DateOnly(2026, 12, 18));

        // Act
        var result = sut.GetValue();

        // Assert
        result.Count.ShouldBe(4);
        result["limit"].ShouldBe(100L);
        result["UNIT"].ShouldBe("reports");
        result["tags"].ShouldBeAssignableTo<IReadOnlyList<object?>>()!.ShouldBe(["a", "b"]);
        result["when"].ShouldBe("2026-12-18");
    }

    [Fact]
    public void GetValue_NumberThatADecimalWouldRound_ReturnsItAsADouble()
    {
        // Arrange
        var sut = Sut.Empty.With("tiny", 1E-30);

        // Act
        var result = sut.GetValue();

        // Assert
        result["tiny"].ShouldBe(1E-30);
    }

    [Fact]
    public void GetValue_ValueOfATypeThatIsNotBuiltIn_LeavesItOut()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100).With("version", new Version(1, 2));

        // Act
        var result = sut.GetValue();

        // Assert
        result.ShouldHaveSingleItem().Key.ShouldBe("limit");
    }

    [Fact]
    public void GetValue_NoValues_ReturnsAnEmptyDictionary()
    {
        // Act
        var result = Sut.Empty.GetValue();

        // Assert
        result.ShouldBeEmpty();
    }

    // A library that does not know the type of the item gets the same dictionary, which cannot be changed.
    [Fact]
    public void GetValue_ItemOfATypeThatIsNotKnown_ReturnsAReadOnlyDictionary()
    {
        // Arrange
        IPublicErrorExtension sut = Sut.Empty.With("limit", 100);

        // Act
        var result = sut.GetValue();

        // Assert
        result.ShouldBeAssignableTo<IReadOnlyDictionary<string, object?>>()!["limit"].ShouldBe(100L);
        result.ShouldBeAssignableTo<IDictionary<string, object?>>()!.IsReadOnly.ShouldBeTrue();
    }

    #endregion

    #region TryReadValue

    [Fact]
    public void TryReadValue_DictionaryOfPlainValuesAndJsonElements_ReadsThem()
    {
        // Arrange
        using var document = JsonDocument.Parse("""{"n":[1,2]}""");
        var value = new Dictionary<string, object?> { ["limit"] = 100L, ["unit"] = "reports", ["json"] = document.RootElement, ["none"] = null };

        // Act
        var result = Sut.TryReadValue(value, out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Values.Count.ShouldBe(4);
        sut.Values["limit"].ShouldBe(100L);
        sut.Values["unit"].ShouldBe("reports");
        var json = sut.Values["json"].ShouldBeAssignableTo<IReadOnlyDictionary<string, object?>>()!;
        json["n"].ShouldBeAssignableTo<IReadOnlyList<object?>>()!.ShouldBe([1L, 2L]);
        sut.Values["none"].ShouldBeNull();
    }

    [Fact]
    public void TryReadValue_JsonObject_ReadsItsMembers()
    {
        // Arrange
        using var document = JsonDocument.Parse("""{"limit":100,"unit":"reports","tags":["a"]}""");

        // Act
        var result = Sut.TryReadValue(document.RootElement, out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Values.Count.ShouldBe(3);
        sut.Values["limit"].ShouldBe(100L);
        sut.Values["unit"].ShouldBe("reports");
        sut.Values["tags"].ShouldBeAssignableTo<IReadOnlyList<object?>>()!.ShouldBe(["a"]);
    }

    [Fact]
    public void TryReadValue_OwnValue_ReadsThePlainValues()
    {
        // Arrange
        var written = Sut.Empty.With("limit", 100).With("when", new DateOnly(2026, 12, 18));

        // Act
        var result = Sut.TryReadValue(written.GetValue(), out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Values["limit"].ShouldBe(100L);
        sut.Values["when"].ShouldBe("2026-12-18");
    }

    [Fact]
    public void TryReadValue_MemberOfATypeThatIsNotBuiltIn_LeavesItOut()
    {
        // Arrange
        var value = new Dictionary<string, object?> { ["limit"] = 100, ["version"] = new Version(1, 0) };

        // Act
        var result = Sut.TryReadValue(value, out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Values.ShouldHaveSingleItem().Key.ShouldBe("limit");
    }

    [Fact]
    public void TryReadValue_NoMemberOfABuiltInType_ReturnsFalse()
    {
        // Arrange
        var value = new Dictionary<string, object?> { ["version"] = new Version(1, 0) };

        // Act
        var result = Sut.TryReadValue(value, out var sut);

        // Assert
        result.ShouldBeFalse();
        sut.ShouldBeNull();
    }

    [Theory]
    [InlineData("[1,2]")]
    [InlineData("\"text\"")]
    [InlineData("5")]
    [InlineData("null")]
    [InlineData("{}")]
    public void TryReadValue_JsonThatIsNoObjectWithMembers_ReturnsFalse(string json)
    {
        // Arrange
        using var document = JsonDocument.Parse(json);

        // Act
        var result = Sut.TryReadValue(document.RootElement, out var sut);

        // Assert
        result.ShouldBeFalse();
        sut.ShouldBeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("text")]
    [InlineData(5)]
    public void TryReadValue_ValueThatIsNoDictionary_ReturnsFalse(object? value)
    {
        // Act
        var result = Sut.TryReadValue(value, out var sut);

        // Assert
        result.ShouldBeFalse();
        sut.ShouldBeNull();
    }

    #endregion

    #region reading the raw members of a response

    // The metadata of an error that was read from a response is every member that the response had beyond the standard ones: the package
    // that wrote it put each value at the top level, so no member has the name of the item.
    [Fact]
    public void TryGet_RawMembersOfAResponse_ReadsEveryMemberAsMetadata()
    {
        // Arrange
        var error = ErrorBuilder
            .Validation(ErrorUri.Tag("tag:test.com,2024:Test"), "Test title")
            .SetRawMember("limit", 100L)
            .SetRawMember("metadata", "a member of that name")
            .Build();

        // Act
        var result = error.TryGet<Sut>(out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Values.Count.ShouldBe(2);
        sut.Values["limit"].ShouldBe(100L);
        sut.Values["metadata"].ShouldBe("a member of that name");
    }

    [Fact]
    public void TryGet_NoRawMembers_ReturnsFalse()
    {
        // Arrange
        var error = Error.Validation(ErrorUri.Tag("tag:test.com,2024:Test"), "Test title");

        // Act
        var result = error.TryGet<Sut>(out var sut);

        // Assert
        result.ShouldBeFalse();
        sut.ShouldBeNull();
    }

    #endregion
}
