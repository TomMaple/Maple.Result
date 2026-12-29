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

namespace Maple.Results.Tests.Unit.ErrorExtensions.Items;

/// <summary>
///     Tests of <see cref="MetadataExtensions" />: adding a default for one metadata value (issue #423). The other members are tested with
///     the <see cref="Error" /> and the <see cref="ErrorBuilder" />.
/// </summary>
public sealed class MetadataExtensionsUnitTests
{
    #region TryAddMetadata

    [Fact]
    public void TryAddMetadata_NoMetadata_AddsTheValueAndReturnsTrue()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var result = sut.TryAddMetadata("limit", 100);

        // Assert
        result.ShouldBeTrue();
        sut.Build().ShouldBe(CreateSut().WithMetadata("limit", 100).Build());
    }

    [Fact]
    public void TryAddMetadata_OtherKeyInTheItem_AddsTheValueAndKeepsTheOther()
    {
        // Arrange
        var sut = CreateSut()
            .WithMetadata("orderId", 7);

        // Act
        var result = sut.TryAddMetadata("limit", 100);

        // Assert
        result.ShouldBeTrue();
        sut.Build().ShouldBe(CreateSut().WithMetadata(("orderId", 7), ("limit", 100)).Build());
    }

    [Fact]
    public void TryAddMetadata_OtherKeyInTheRawMembers_AddsTheValueAndKeepsTheOther()
    {
        // Arrange
        var sut = CreateSut()
            .SetRawMember("orderId", 7);

        // Act
        var result = sut.TryAddMetadata("limit", 100);

        // Assert
        result.ShouldBeTrue();
        var error = sut.Build();
        error.GetMetadata().Keys.ShouldBe(["orderId", "limit"], ignoreOrder: true);
        error.GetMetadata()["limit"].ShouldBe(100);
        error.Extensions.RawMembers.Keys.ShouldBe(["orderId"]);
    }

    [Theory]
    [InlineData("limit")]
    [InlineData("LIMIT")]
    public void TryAddMetadata_KeyInTheItem_ChangesNothingAndReturnsFalse(string key)
    {
        // Arrange
        var sut = CreateSut()
            .WithMetadata("limit", 50);

        // Act
        var result = sut.TryAddMetadata(key, 100);

        // Assert
        result.ShouldBeFalse();
        var metadata = sut.Build().GetMetadata();
        metadata.Keys.ShouldBe(["limit"]);
        metadata["limit"].ShouldBe(50);
    }

    [Theory]
    [InlineData("limit")]
    [InlineData("LIMIT")]
    public void TryAddMetadata_KeyInTheRawMembers_ChangesNothingAndReturnsFalse(string key)
    {
        // Arrange
        var sut = CreateSut()
            .SetRawMember("limit", 50);

        // Act
        var result = sut.TryAddMetadata(key, 100);

        // Assert
        result.ShouldBeFalse();
        var error = sut.Build();
        error.Extensions.Entries.ShouldBeEmpty();
        error.Extensions.RawMembers.Keys.ShouldBe(["limit"]);
        error.Extensions.RawMembers["limit"].ShouldBe(50);
    }

    [Fact]
    public void TryAddMetadata_NullValueInTheItem_KeepsItAndReturnsFalse()
    {
        // Arrange
        var sut = CreateSut()
            .WithMetadata("limit", null);

        // Act
        var result = sut.TryAddMetadata("limit", 100);

        // Assert
        result.ShouldBeFalse();
        sut.Build().GetMetadata()["limit"].ShouldBeNull();
    }

    [Fact]
    public void TryAddMetadata_NullValueInTheRawMembers_KeepsItAndReturnsFalse()
    {
        // Arrange
        var sut = CreateSut()
            .SetRawMember("limit", null);

        // Act
        var result = sut.TryAddMetadata("limit", 100);

        // Assert
        result.ShouldBeFalse();
        sut.Build().GetMetadata()["limit"].ShouldBeNull();
    }

    [Fact]
    public void TryAddMetadata_RawMemberThatTheItemDoesNotHave_ReplacesTheMember()
    {
        // Arrange
        var sut = CreateSut()
            .WithMetadata("orderId", 7)
            .SetRawMember("limit", 50);

        // Act
        var result = sut.TryAddMetadata("limit", 100);

        // Assert
        result.ShouldBeTrue();
        var error = sut.Build();
        error.GetMetadata()["limit"].ShouldBe(100);
        error.Extensions.RawMembers.ShouldBeEmpty();
    }

    [Fact]
    public void TryAddMetadata_KeyOfTheInternalMetadata_AddsTheValue()
    {
        // Arrange
        var sut = CreateSut()
            .WithInternalMetadata("limit", 50);

        // Act
        var result = sut.TryAddMetadata("limit", 100);

        // Assert
        result.ShouldBeTrue();
        var error = sut.Build();
        error.GetMetadata()["limit"].ShouldBe(100);
        error.GetInternalMetadata()["limit"].ShouldBe(50);
    }

    [Fact]
    public void TryAddMetadata_NullValue_AddsIt()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var result = sut.TryAddMetadata("limit", null);

        // Assert
        result.ShouldBeTrue();
        sut.Build().GetMetadata().ShouldContainKeyAndValue("limit", null);
    }

    [Fact]
    public void TryAddMetadata_AfterBuild_KeepsTheBuiltError()
    {
        // Arrange
        var sut = CreateSut()
            .WithMetadata("orderId", 7);

        var built = sut.Build();

        // Act
        sut.TryAddMetadata("limit", 100);

        // Assert
        built.GetMetadata().Keys.ShouldBe(["orderId"]);
    }

    [Fact]
    public void TryAddMetadata_NullKey_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var exception = Record.Exception(() => sut.TryAddMetadata(null!, 100));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>()
            .ParamName.ShouldBe("key");
    }

    [Fact]
    public void TryAddMetadata_NullBuilder_ThrowsArgumentNullException()
    {
        // Arrange
        ErrorBuilder sut = null!;

        // Act
        var exception = Record.Exception(() => sut.TryAddMetadata("limit", 100));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>()
            .ParamName.ShouldBe("builder");
    }

    #endregion

    #region helper methods

    private static ErrorBuilder CreateSut()
    {
        return ErrorBuilder.Failure(ErrorUri.None, "Cannot generate the report.");
    }

    #endregion
}
