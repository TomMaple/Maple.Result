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
using System.Text.Json;
using Sut = Maple.Results.Metadata;

namespace Maple.Results.Tests.Unit.ErrorExtensions.Items;

public class MetadataUnitTests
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
        sut.Values["Limit"].ShouldBe((MetadataValue)100);
    }

    [Fact]
    public void Values_CastToMutableDictionary_CannotBeChanged()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100);

        // Act
        var exception = Record.Exception(() => ((IDictionary<string, MetadataValue>)sut.Values).Add("unit", "reports"));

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
        result.Values["unit"].ShouldBe((MetadataValue)"reports");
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
        result.Values.ShouldHaveSingleItem().ShouldBe(new KeyValuePair<string, MetadataValue>("LIMIT", 200));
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
        sut.Values[key].ShouldBe((MetadataValue)1);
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

    #region Write

    [Fact]
    public void Write_Values_WritesAJsonObjectInTheOrderOfTheKeys()
    {
        // Arrange
        var sut = Sut.Empty.With("unit", "reports").With("limit", 100).With("flags", MetadataValue.List(true, MetadataValue.Null));

        // Act
        var result = sut.Write();

        // Assert
        result.ShouldBe("""{"flags":[true,null],"limit":100,"unit":"reports"}""");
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
    public void TryRead_WrittenText_ReadsTheSameValues()
    {
        // Arrange
        var written = Sut.Empty.With("limit", 100).With("when", new DateOnly(2026, 12, 18)).With("nested", MetadataValue.Object(("a", 1.5m)));

        // Act
        var result = Sut.TryRead(written.Write(), out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Values.Count.ShouldBe(3);
        sut.Values["limit"].TryGet<int>(out var limit).ShouldBeTrue();
        limit.ShouldBe(100);
        sut.Values["WHEN"].TryGet<DateOnly>(out var when).ShouldBeTrue();
        when.ShouldBe(new DateOnly(2026, 12, 18));
        sut.Write().ShouldBe(written.Write());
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
        sut!.Values.ShouldHaveSingleItem().ShouldBe(new KeyValuePair<string, MetadataValue>("LIMIT", 2));
    }

    #endregion

    #region GetMembers

    [Fact]
    public void GetMembers_Values_ReturnsThemAsPlainValues()
    {
        // Arrange
        var sut = Sut.Empty.With("limit", 100).With("unit", "reports").With("tags", MetadataValue.List("a", "b"));

        // Act
        var result = sut.GetMembers();

        // Assert
        result.Count.ShouldBe(3);
        result["limit"].ShouldBe(100L);
        result["UNIT"].ShouldBe("reports");
        result["tags"].ShouldBeAssignableTo<IReadOnlyList<object?>>()!.ShouldBe(["a", "b"]);
    }

    [Fact]
    public void GetMembers_Always_IsWrittenByAnyResponseWriter()
    {
        // Act
        IErrorExtension sut = Sut.Empty;

        // Assert
        sut.ShouldBeAssignableTo<IPublicErrorExtension>();
    }

    #endregion

    #region TryReadMembers

    [Fact]
    public void TryReadMembers_PlainValuesAndJsonElements_ReadsThem()
    {
        // Arrange
        using var document = JsonDocument.Parse("""{"n":[1,2]}""");
        var members = new Dictionary<string, object?> { ["limit"] = 100L, ["unit"] = "reports", ["json"] = document.RootElement, ["none"] = null };

        // Act
        var result = Sut.TryReadMembers(members, out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Values.Count.ShouldBe(4);
        sut.Values["limit"].ShouldBe((MetadataValue)100);
        sut.Values["json"].ShouldBe(MetadataValue.Object(("n", MetadataValue.List(1, 2))));
        sut.Values["none"].ShouldBe(MetadataValue.Null);
    }

    [Fact]
    public void TryReadMembers_MemberOfATypeThatAValueCannotHold_LeavesItOut()
    {
        // Arrange
        var members = new Dictionary<string, object?> { ["limit"] = 100, ["version"] = new Version(1, 0) };

        // Act
        var result = Sut.TryReadMembers(members, out var sut);

        // Assert
        result.ShouldBeTrue();
        sut!.Values.ShouldHaveSingleItem().Key.ShouldBe("limit");
    }

    [Fact]
    public void TryReadMembers_NoMemberThatAValueCanHold_ReturnsFalse()
    {
        // Arrange
        var members = new Dictionary<string, object?> { ["version"] = new Version(1, 0) };

        // Act
        var result = Sut.TryReadMembers(members, out var sut);

        // Assert
        result.ShouldBeFalse();
        sut.ShouldBeNull();
    }

    [Fact]
    public void TryReadMembers_Null_ThrowsArgumentNullException()
    {
        // Act
        var exception = Record.Exception(() => Sut.TryReadMembers(null!, out _));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("members");
    }

    #endregion
}
