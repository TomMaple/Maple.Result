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
using System.Collections.Generic;

namespace Maple.Results.Tests.Unit.ErrorExtensions;

public sealed class IPublicErrorExtensionUnitTests
{
    #region MemberName

    [Fact]
    public void MemberName_ItemOfATypeThatIsNotKnown_ReturnsTheNameThatTheTypeDeclares()
    {
        // Arrange
        IPublicErrorExtension sut = new RetryHint(120);

        // Act
        var result = sut.MemberName;

        // Assert
        result.ShouldBe("retryAfterSeconds");
        result.ShouldBe(RetryHint.MemberName);
    }

    #endregion

    #region GetValue

    [Fact]
    public void GetValue_ItemOfATypeThatIsNotKnown_ReturnsItsValue()
    {
        // Arrange
        IPublicErrorExtension sut = new RetryHint(120);

        // Act
        var result = sut.GetValue();

        // Assert
        result.ShouldBe(120);
    }

    #endregion

    #region TryReadRawMembers

    [Fact]
    public void TryReadRawMembers_MemberWithTheNameOfTheItem_ReadsTheItemFromItsValue()
    {
        // Arrange
        var members = new Dictionary<string, object?> { ["traceId"] = "abc", ["retryAfterSeconds"] = 120 };

        // Act
        var result = TryReadRawMembers<RetryHint>(members, out var item);

        // Assert
        result.ShouldBeTrue();
        item.ShouldBe(new RetryHint(120));
    }

    [Fact]
    public void TryReadRawMembers_NoMemberWithTheNameOfTheItem_ReturnsFalse()
    {
        // Arrange
        var members = new Dictionary<string, object?> { ["traceId"] = "abc" };

        // Act
        var result = TryReadRawMembers<RetryHint>(members, out var item);

        // Assert
        result.ShouldBeFalse();
        item.ShouldBeNull();
    }

    [Fact]
    public void TryReadRawMembers_ValueThatTheItemCannotRead_ReturnsFalse()
    {
        // Arrange
        var members = new Dictionary<string, object?> { ["retryAfterSeconds"] = "soon" };

        // Act
        var result = TryReadRawMembers<RetryHint>(members, out var item);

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

    #endregion
}
