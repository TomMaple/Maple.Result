// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Tests.Unit.TestingInfrastructure.Fakes;

namespace Maple.Results.Tests.Unit.ErrorExtensions;

public sealed class ErrorExtensionEntryUnitTests
{
    #region IsUnresolved

    [Fact]
    public void IsUnresolved_EntryOfAnItem_ReturnsFalse()
    {
        // Arrange
        var sut = CreateEntry(builder => builder.Set(new LegacyMarker(100, 0)));

        // Act & Assert
        sut.IsUnresolved.ShouldBeFalse();
    }

    [Fact]
    public void IsUnresolved_UnresolvedEntry_ReturnsTrue()
    {
        // Arrange
        var sut = CreateEntry(builder => builder.SetUnresolved("OtherApp.Unknown", "some text"));

        // Act & Assert
        sut.IsUnresolved.ShouldBeTrue();
    }

    #endregion

    #region Item

    [Fact]
    public void Item_EntryOfAnItem_ReturnsTheItem()
    {
        // Arrange
        var marker = new LegacyMarker(100, 0);
        var sut = CreateEntry(builder => builder.Set(marker));

        // Act & Assert
        sut.Item.ShouldBeSameAs(marker);
    }

    [Fact]
    public void Item_UnresolvedEntry_ReturnsNull()
    {
        // Arrange
        var sut = CreateEntry(builder => builder.SetUnresolved("OtherApp.Unknown", "some text"));

        // Act & Assert
        sut.Item.ShouldBeNull();
    }

    #endregion

    #region TypeName

    [Fact]
    public void TypeName_EntryOfAnItem_ReturnsTheNameOfItsType()
    {
        // Arrange
        var sut = CreateEntry(builder => builder.Set(new LegacyMarker(100, 0)));

        // Act & Assert
        sut.TypeName.ShouldBe(ErrorExtensionCollection.GetTypeName<LegacyMarker>());
    }

    [Fact]
    public void TypeName_UnresolvedEntry_ReturnsTheNameThatWasRead()
    {
        // Arrange
        var sut = CreateEntry(builder => builder.SetUnresolved("OtherApp.Unknown", "some text"));

        // Act & Assert
        sut.TypeName.ShouldBe("OtherApp.Unknown");
    }

    #endregion

    #region Value

    [Fact]
    public void Value_EntryOfAnItem_ReturnsItsWrittenValue()
    {
        // Arrange
        var sut = CreateEntry(builder => builder.Set(new LegacyMarker(100, 0)));

        // Act & Assert
        sut.Value.ShouldBe("100;0");
    }

    [Fact]
    public void Value_EntryOfAnItemReadSeveralTimes_WritesTheItemOnce()
    {
        // Arrange
        var marker = new CountingMarker("some text");
        var sut = CreateEntry(builder => builder.Set(marker));

        // Act
        _ = sut.Value;
        var result = sut.Value;

        // Assert
        result.ShouldBe("some text");
        marker.WriteCount.ShouldBe(1);
    }

    [Fact]
    public void Value_EntryOfAnItemThatWritesNull_ReturnsNull()
    {
        // Arrange
        var sut = CreateEntry(builder => builder.Set(new GenericMarker<string?>(null)));

        // Act
        _ = sut.Value;
        var result = sut.Value;

        // Assert
        result.ShouldBeNull();
    }

    [Fact]
    public void Value_EntryOfAnItemThatWasAdded_IsNotWrittenUntilItIsRead()
    {
        // Arrange
        var marker = new CountingMarker("some text");

        // Act
        CreateEntry(builder => builder.Set(marker));

        // Assert
        marker.WriteCount.ShouldBe(0);
    }

    [Theory]
    [InlineData("some text")]
    [InlineData("")]
    [InlineData(null)]
    public void Value_UnresolvedEntry_ReturnsTheTextThatWasRead(string? value)
    {
        // Arrange
        var sut = CreateEntry(builder => builder.SetUnresolved("OtherApp.Unknown", value));

        // Act & Assert
        sut.Value.ShouldBe(value);
    }

    #endregion

    #region helper methods

    private static ErrorExtensionEntry CreateEntry(System.Func<ErrorBuilder, ErrorBuilder> add)
    {
        var builder = ErrorBuilder.Validation(ErrorUri.None, "Test title");

        return add(builder)
            .Build()
            .Extensions
            .Entries
            .ShouldHaveSingleItem();
    }

    #endregion
}
