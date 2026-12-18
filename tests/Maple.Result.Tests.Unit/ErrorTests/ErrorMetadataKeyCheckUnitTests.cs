// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

#if PENDING_393 // The tests of the members that the ErrorDetails and Metadata items bring back (#393).
using Maple.Results.Tests.Unit.TestingInfrastructure.Helpers;
using Sut = Maple.Results.Error;

namespace Maple.Results.Tests.Unit.ErrorTests;

// A reader of problem details gets keys from another service, which may be invalid by design: it checks them with the rules of WithMetadata,
// without catching an exception (#355).
public class ErrorMetadataKeyCheckUnitTests
{
    public static TheoryData<string?> Keys => new()
    {
        null!,
        "",
        " ",
        "\t",
        " type",
        "type ",
        "\tlimit",
        " limit ",
        "type",
        "title",
        "status",
        "detail",
        "instance",
        "errors",
        "detailTemplated",
        "Title",
        "TYPE",
        "detailtemplated",
        "traceId",
        "titles",
        "typ",
        "detailTemplatedX",
        "retry after",
        "x"
    };

    #region IsValidMetadataKey

    [Theory]
    [InlineData("traceId")]
    [InlineData("limit")]
    [InlineData("titles")]                  // only starts like a reserved name
    [InlineData("typ")]
    [InlineData("detailTemplatedX")]
    [InlineData("retry after")]             // white space inside a key is allowed
    [InlineData("x")]                       // the naming recommendations of RFC 9457 are not enforced
    [InlineData("RetryAfter")]
    public void IsValidMetadataKey_AcceptedKey_ReturnsTrue(string key)
    {
        // Act
        var result = Sut.IsValidMetadataKey(key);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void IsValidMetadataKey_Null_ReturnsFalse()
    {
        // Act
        var result = Sut.IsValidMetadataKey(null);

        // Assert
        result.ShouldBeFalse();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void IsValidMetadataKey_EmptyOrWhitespaceOnlyKey_ReturnsFalse(string key)
    {
        // Act
        var result = Sut.IsValidMetadataKey(key);

        // Assert
        result.ShouldBeFalse();
    }

    [Theory]
    [InlineData(" type")]
    [InlineData("type ")]
    [InlineData("\tlimit")]
    [InlineData(" limit ")]
    public void IsValidMetadataKey_PaddedKey_ReturnsFalse(string key)
    {
        // Act
        var result = Sut.IsValidMetadataKey(key);

        // Assert
        result.ShouldBeFalse();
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
    [InlineData("TYPE")]
    [InlineData("detailtemplated")]
    public void IsValidMetadataKey_ReservedKeyInAnyCase_ReturnsFalse(string key)
    {
        // Act
        var result = Sut.IsValidMetadataKey(key);

        // Assert
        result.ShouldBeFalse();
    }

    [Theory]
    [MemberData(nameof(Keys))]
    public void IsValidMetadataKey_AnyKey_AgreesWithWithMetadata(string? key)
    {
        // Arrange
        var error = CreateError();
        var exception = Record.Exception(() => error.WithMetadata(key!, 1));

        // Act
        var result = Sut.IsValidMetadataKey(key);

        // Assert
        result.ShouldBe(exception is null);
    }

    [Theory]
    [MemberData(nameof(Keys))]
    public void IsValidMetadataKey_AnyKey_AgreesWithErrorBuilderWithMetadata(string? key)
    {
        // Arrange
        var builder = CreateError().ToBuilder();
        var exception = Record.Exception(() => builder.WithMetadata(key!, 1));

        // Act
        var result = Sut.IsValidMetadataKey(key);

        // Assert
        result.ShouldBe(exception is null);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" type")]
    [InlineData("Title")]
    public void IsValidMetadataKey_RejectedKey_ThrowsNoExceptionInternally(string? key)
    {
        // Act
        var thrown = FirstChanceExceptionHelper.CountThrown(() => _ = Sut.IsValidMetadataKey(key));

        // Assert
        thrown.ShouldBe(0);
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
}
#endif
