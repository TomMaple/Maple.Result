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

public class IJsonErrorExtensionUnitTests
{
    #region TryRead

    [Fact]
    public void TryRead_WrittenValue_ReturnsEqualItem()
    {
        // Arrange
        IErrorExtension written = new AuditNote("Checked by the night job.");
        var value = written.Write();

        // Act
        var result = TryRead<AuditNote>(value, out var item);

        // Assert
        result.ShouldBeTrue();
        item.ShouldBe(written);
    }

    [Theory]
    [InlineData("Checked by the night job.")]
    [InlineData("""{"Text":"Checked by the night job."}""")]
    public void TryRead_ItemWithItsOwnMethod_UsesTheMethodOfTheItem(string value)
    {
        // Arrange
        var expected = new PlainTextNote("Checked by the night job.");

        // Act
        var result = TryRead<PlainTextNote>(value, out var item);

        // Assert
        result.ShouldBeTrue();
        item.ShouldBe(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t\r\n")]
    [InlineData("null")]
    [InlineData("{\"Text\":")]
    [InlineData("[1,2]")]
    [InlineData("{\"Text\":12}")]
    [InlineData("not JSON")]
    public void TryRead_ValueThatIsNotTheItem_ReturnsFalse(string? value)
    {
        // Act
        var exception = Record.Exception(() => TryRead<AuditNote>(value, out _));
        var result = TryRead<AuditNote>(value, out var item);

        // Assert
        exception.ShouldBeNull();
        result.ShouldBeFalse();
        item.ShouldBeNull();
    }

    #endregion

    #region Write

    [Fact]
    public void Write_Item_ReturnsItsJson()
    {
        // Arrange
        IErrorExtension sut = new AuditNote("Checked by the night job.");

        // Act
        var result = sut.Write();

        // Assert
        result.ShouldBe("""{"Text":"Checked by the night job."}""");
    }

    [Fact]
    public void Write_ItemWithItsOwnTryRead_ReturnsItsJson()
    {
        // Arrange
        IErrorExtension sut = new PlainTextNote("Checked by the night job.");

        // Act
        var result = sut.Write();

        // Assert
        result.ShouldBe("""{"Text":"Checked by the night job."}""");
    }

    [Fact]
    public void Write_ItemThatIsNotPublic_IsNotAPublicItem()
    {
        // Arrange
        IErrorExtension sut = new AuditNote("Checked by the night job.");

        // Act & Assert
        (sut is IPublicErrorExtension).ShouldBeFalse();
    }

    #endregion

    #region helper methods

    private static bool TryRead<T>(string? value, out T? item)
        where T : class, IErrorExtension<T>
    {
        return T.TryRead(value, out item);
    }

    #endregion
}
