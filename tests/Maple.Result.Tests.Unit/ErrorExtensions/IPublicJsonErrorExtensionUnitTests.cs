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
    #region GetMembers

    [Fact]
    public void GetMembers_Item_ReturnsOneMemberWithItsJson()
    {
        // Arrange
        IPublicErrorExtension sut = new QuotaDetails(100, 0);

        // Act
        var result = sut.GetMembers();

        // Assert
        result.Count.ShouldBe(1);
        var element = result["quota"].ShouldBeOfType<JsonElement>();
        element.GetRawText().ShouldBe("""{"Limit":100,"Remaining":0}""");
    }

    [Fact]
    public void GetMembers_ResultCastToDictionary_CannotBeChanged()
    {
        // Arrange
        IPublicErrorExtension sut = new QuotaDetails(100, 0);
        var members = (IDictionary<string, object?>)sut.GetMembers();

        // Act
        var exception = Record.Exception(() => members.Add("other", 1));

        // Assert
        exception.ShouldBeOfType<NotSupportedException>();
    }

    #endregion

    #region TryReadMembers

    [Fact]
    public void TryReadMembers_MembersOfTheItem_ReturnsEqualItem()
    {
        // Arrange
        var written = new QuotaDetails(100, 0);
        var members = ((IPublicErrorExtension)written).GetMembers();

        // Act
        var result = TryReadMembers<QuotaDetails>(members, out var item);

        // Assert
        result.ShouldBeTrue();
        item.ShouldBe(written);
    }

    [Fact]
    public void TryReadMembers_NoMemberOfTheItem_ReturnsFalse()
    {
        // Arrange
        var members = new Dictionary<string, object?> { ["traceId"] = "abc" };

        // Act
        var result = TryReadMembers<QuotaDetails>(members, out var item);

        // Assert
        result.ShouldBeFalse();
        item.ShouldBeNull();
    }

    [Theory]
    [InlineData("[1,2]")]
    [InlineData("\"text\"")]
    [InlineData("null")]
    [InlineData("{\"Limit\":\"many\"}")]
    public void TryReadMembers_MemberOfAnotherShape_ReturnsFalse(string json)
    {
        // Arrange
        using var document = JsonDocument.Parse(json);
        var members = new Dictionary<string, object?> { ["quota"] = document.RootElement };

        // Act
        var exception = Record.Exception(() => TryReadMembers<QuotaDetails>(members, out _));
        var result = TryReadMembers<QuotaDetails>(members, out var item);

        // Assert
        exception.ShouldBeNull();
        result.ShouldBeFalse();
        item.ShouldBeNull();
    }

    [Fact]
    public void TryReadMembers_MemberThatIsNotJson_ReturnsFalse()
    {
        // Arrange
        var members = new Dictionary<string, object?> { ["quota"] = 100 };

        // Act
        var result = TryReadMembers<QuotaDetails>(members, out var item);

        // Assert
        result.ShouldBeFalse();
        item.ShouldBeNull();
    }

    #endregion

    #region helper methods

    private static bool TryReadMembers<T>(IReadOnlyDictionary<string, object?> members, out T? item)
        where T : class, IErrorExtension<T>
    {
        return T.TryReadMembers(members, out item);
    }

    #endregion
}
