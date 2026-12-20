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
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Maple.Results.Tests.Unit.ErrorExtensions;

public class IPublicJsonErrorExtensionUnitTests
{
    #region MemberName

    [Fact]
    public void MemberName_Item_ReturnsTheNameThatTheTypeDeclares()
    {
        // Arrange
        IPublicErrorExtension sut = new QuotaDetails(100, 0);

        // Act
        var result = sut.MemberName;

        // Assert
        result.ShouldBe("quota");
    }

    #endregion

    #region GetValue

    [Fact]
    public void GetValue_Item_ReturnsItsJson()
    {
        // Arrange
        IPublicErrorExtension sut = new QuotaDetails(100, 0);

        // Act
        var result = sut.GetValue();

        // Assert
        var element = result.ShouldBeOfType<JsonElement>();
        element.GetRawText().ShouldBe("""{"Limit":100,"Remaining":0}""");
    }

    #endregion

    #region TryReadValue

    [Fact]
    public void TryReadValue_ValueOfTheItem_ReturnsEqualItem()
    {
        // Arrange
        var written = new QuotaDetails(100, 0);
        var value = ((IPublicErrorExtension)written).GetValue();

        // Act
        var result = TryReadValue<QuotaDetails>(value, out var item);

        // Assert
        result.ShouldBeTrue();
        item.ShouldBe(written);
    }

    [Theory]
    [InlineData("[1,2]")]
    [InlineData("\"text\"")]
    [InlineData("null")]
    [InlineData("{\"Limit\":\"many\"}")]
    public void TryReadValue_JsonOfAnotherShape_ReturnsFalse(string json)
    {
        // Arrange
        using var document = JsonDocument.Parse(json);
        var value = document.RootElement;

        // Act
        var exception = Record.Exception(() => TryReadValue<QuotaDetails>(value, out _));
        var result = TryReadValue<QuotaDetails>(value, out var item);

        // Assert
        exception.ShouldBeNull();
        result.ShouldBeFalse();
        item.ShouldBeNull();
    }

    [Theory]
    [InlineData(100)]
    [InlineData("text")]
    [InlineData(null)]
    public void TryReadValue_ValueThatIsNotJson_ReturnsFalse(object? value)
    {
        // Act
        var result = TryReadValue<QuotaDetails>(value, out var item);

        // Assert
        result.ShouldBeFalse();
        item.ShouldBeNull();
    }

    #endregion

    #region TryReadRawMembers

    [Fact]
    public void TryReadRawMembers_MemberWithTheNameOfTheItem_ReturnsEqualItem()
    {
        // Arrange
        var written = new QuotaDetails(100, 0);
        var members = new Dictionary<string, object?> { ["quota"] = ((IPublicErrorExtension)written).GetValue() };

        // Act
        var result = TryReadRawMembers<QuotaDetails>(members, out var item);

        // Assert
        result.ShouldBeTrue();
        item.ShouldBe(written);
    }

    [Fact]
    public void TryReadRawMembers_NoMemberOfTheItem_ReturnsFalse()
    {
        // Arrange
        var members = new Dictionary<string, object?> { ["traceId"] = "abc" };

        // Act
        var result = TryReadRawMembers<QuotaDetails>(members, out var item);

        // Assert
        result.ShouldBeFalse();
        item.ShouldBeNull();
    }

    #endregion

    #region helper methods

    private static bool TryReadRawMembers<T>(IReadOnlyDictionary<string, object?> members, out T? item)
        where T : class, IErrorExtension<T>
    {
        return T.TryReadRawMembers(members, out item);
    }

    private static bool TryReadValue<T>(object? value, out T? item)
        where T : class, IPublicErrorExtension<T>
    {
        return T.TryReadValue(value, out item);
    }

    #endregion
}
