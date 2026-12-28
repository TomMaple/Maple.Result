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
using System.Linq;
using System.Text.Json;
using Sut = Maple.Results.Error;

namespace Maple.Results.Tests.Unit.ErrorTests;

/// <summary>
///     Removing or replacing an item or a metadata value that is read from the raw members of an error (issue #421).
/// </summary>
public sealed class ErrorRawMembersUnitTests
{
    #region With

    [Fact]
    public void With_PublicItemInTheRawMembers_ReplacesTheMemberWithItsName()
    {
        // Arrange
        var sut = CreateSut(("RetryAfterSeconds", 120), ("orderId", 7));

        // Act
        var result = sut.With(new RetryHint(240));

        // Assert
        result.Extensions.ShouldBe([new RetryHint(240)]);
        result.Extensions.RawMembers.Keys.ShouldBe(["orderId"]);
        sut.Extensions.RawMembers.Count.ShouldBe(2);
    }

    [Fact]
    public void With_ItemThatIsNotPublic_KeepsTheRawMembers()
    {
        // Arrange
        var sut = CreateSut(("orderId", 7));

        // Act
        var result = sut.With(new LegacyMarker(100, 0));

        // Assert
        result.Extensions.RawMembers.Keys.ShouldBe(["orderId"]);
    }

    [Fact]
    public void With_MetadataItem_KeepsTheRawMembers()
    {
        // Arrange
        var sut = CreateSut(("errors", CreateErrorsMember()));
        CreateSut()
            .WithMetadata("limit", 100)
            .TryGet<Metadata>(out var metadata);

        // Act
        var result = sut.With(metadata!);

        // Assert
        result.GetMetadata().Keys.ShouldBe(["limit"]);
        result.Has<ErrorDetails>().ShouldBeTrue();
    }

    #endregion

    #region WithErrorDetail

    [Fact]
    public void WithErrorDetail_ErrorDetailsInTheRawMembers_AddsToThemAndRemovesTheirMember()
    {
        // Arrange
        var sut = CreateSut(("errors", CreateErrorsMember()), ("orderId", 7));

        // Act
        var result = sut.WithErrorDetail("#/name", "The name is empty.");

        // Assert
        result.GetErrorDetails().Select(x => x.PropertyPointer).ShouldBe(["#/email", "#/name"]);
        result.Extensions.RawMembers.Keys.ShouldBe(["orderId"]);
    }

    #endregion

    #region WithInternalMetadata

    [Fact]
    public void WithInternalMetadata_KeyOfARawMember_KeepsTheMember()
    {
        // Arrange
        var sut = CreateSut(("orderId", 7));

        // Act
        var result = sut.WithInternalMetadata("orderId", 8);

        // Assert
        result.Extensions.RawMembers["orderId"].ShouldBe(7);
    }

    #endregion

    #region WithMetadata

    [Theory]
    [InlineData("orderId")]
    [InlineData("ORDERID")]
    public void WithMetadata_KeyOfARawMember_ReplacesTheMember(string key)
    {
        // Arrange
        var sut = CreateSut(("orderId", 7), ("customerId", 9));

        // Act
        var result = sut.WithMetadata(key, "***");

        // Assert
        result.GetMetadata()["orderId"].ShouldBe("***");
        result.GetMetadata().Count.ShouldBe(2);
        result.Extensions.RawMembers.Keys.ShouldBe(["customerId"]);
        sut.Extensions.RawMembers["orderId"].ShouldBe(7);
    }

    [Fact]
    public void WithMetadata_SeveralKeysOfRawMembers_ReplacesTheMembers()
    {
        // Arrange
        var sut = CreateSut(("orderId", 7), ("customerId", 9), ("traceId", "abc"));

        // Act
        var result = sut.WithMetadata(("orderId", "***"), ("customerId", "***"));

        // Assert
        result.GetMetadata().Count.ShouldBe(3);
        result.Extensions.RawMembers.Keys.ShouldBe(["traceId"]);
    }

    [Fact]
    public void WithMetadata_SequenceWithTheKeyOfARawMember_ReplacesTheMember()
    {
        // Arrange
        var sut = CreateSut(("orderId", 7), ("traceId", "abc"));
        var metadata = new Dictionary<string, object?> { ["orderId"] = "***" };

        // Act
        var result = sut.WithMetadata(metadata);

        // Assert
        result.Extensions.RawMembers.Keys.ShouldBe(["traceId"]);
    }

    [Fact]
    public void WithMetadata_KeyOfARawMember_LeavesTheOldValueOutOfTheText()
    {
        // Arrange
        var sut = CreateSut(("orderId", "ORD-1234"));

        // Act
        var result = sut.WithMetadata("orderId", "***");

        // Assert
        result.ToString().ShouldNotContain("ORD-1234");
    }

    #endregion

    #region Without

    [Fact]
    public void Without_PublicItemInTheRawMembers_RemovesTheMemberWithItsName()
    {
        // Arrange
        var sut = CreateSut(("retryAfterSeconds", 120), ("orderId", 7));

        // Act
        var result = sut.Without<RetryHint>();

        // Assert
        result.Has<RetryHint>().ShouldBeFalse();
        result.Extensions.RawMembers.Keys.ShouldBe(["orderId"]);
        sut.Has<RetryHint>().ShouldBeTrue();
    }

    [Fact]
    public void Without_RawMemberInADifferentCase_RemovesTheMember()
    {
        // Arrange
        var sut = CreateSut(("RetryAfterSeconds", 120));

        // Act
        var result = sut.Without<RetryHint>();

        // Assert
        result.ShouldBe(CreateSut());
    }

    [Fact]
    public void Without_RawMemberThatTheItemCannotRead_RemovesTheMember()
    {
        // Arrange
        var sut = CreateSut(("retryAfterSeconds", "soon"));

        // Act
        var result = sut.Without<RetryHint>();

        // Assert
        result.Extensions.RawMembers.ShouldBeEmpty();
    }

    [Fact]
    public void Without_ItemAndRawMember_RemovesBoth()
    {
        // Arrange
        var sut = CreateSut()
            .With(new RetryHint(240))
            .ToBuilder()
            .SetRawMember("retryAfterSeconds", 120)
            .Build();

        // Act
        var result = sut.Without<RetryHint>();

        // Assert
        result.ShouldBe(CreateSut());
    }

    [Fact]
    public void Without_RawMemberCopiedToAMetadataItem_KeepsTheMetadataValue()
    {
        // Arrange
        var sut = CreateSut(("retryAfterSeconds", 120))
            .WithMetadata("limit", 100);

        // Act
        var result = sut.Without<RetryHint>();

        // Assert
        result.Has<RetryHint>().ShouldBeFalse();
        result.Extensions.RawMembers.ShouldBeEmpty();
        result.GetMetadata().Keys.ShouldBe(["retryAfterSeconds", "limit"], ignoreOrder: true);
    }

    [Fact]
    public void Without_ItemThatIsNotPublic_KeepsTheRawMembers()
    {
        // Arrange
        var sut = CreateSut(("orderId", 7))
            .With(new LegacyMarker(100, 0));

        // Act
        var result = sut.Without<LegacyMarker>();

        // Assert
        result.ShouldBe(CreateSut(("orderId", 7)));
    }

    #endregion

    #region WithoutErrorDetails

    [Fact]
    public void WithoutErrorDetails_ErrorDetailsInTheRawMembers_RemovesOnlyTheirMember()
    {
        // Arrange
        var sut = CreateSut(("errors", CreateErrorsMember()), ("orderId", 7));

        // Act
        var result = sut.WithoutErrorDetails();

        // Assert
        result.Has<ErrorDetails>().ShouldBeFalse();
        result.Extensions.RawMembers.Keys.ShouldBe(["orderId"]);
        sut.Has<ErrorDetails>().ShouldBeTrue();
    }

    #endregion

    #region WithoutInternalMetadata

    [Fact]
    public void WithoutInternalMetadata_RawMembers_KeepsThem()
    {
        // Arrange
        var sut = CreateSut(("orderId", 7))
            .WithInternalMetadata("orderId", 8);

        // Act
        var result = sut.WithoutInternalMetadata();

        // Assert
        result.ShouldBe(CreateSut(("orderId", 7)));
    }

    [Fact]
    public void WithoutInternalMetadata_LastKeyAndRawMembers_KeepsThem()
    {
        // Arrange
        var sut = CreateSut(("orderId", 7))
            .WithInternalMetadata("orderId", 8);

        // Act
        var result = sut.WithoutInternalMetadata("orderId");

        // Assert
        result.ShouldBe(CreateSut(("orderId", 7)));
    }

    #endregion

    #region WithoutMetadata()

    [Fact]
    public void WithoutMetadata_RawMembers_RemovesAllOfThem()
    {
        // Arrange
        var sut = CreateSut(("orderId", 7), ("customerId", 9));

        // Act
        var result = sut.WithoutMetadata();

        // Assert
        result.GetMetadata().ShouldBeEmpty();
        result.ShouldBe(CreateSut());
        sut.GetMetadata().Count.ShouldBe(2);
    }

    [Fact]
    public void WithoutMetadata_MetadataAddedToRawMembers_RemovesBoth()
    {
        // Arrange
        var sut = CreateSut(("orderId", 7))
            .WithMetadata("limit", 100);

        // Act
        var result = sut.WithoutMetadata();

        // Assert
        result.ShouldBe(CreateSut());
    }

    #endregion

    #region WithoutMetadata(string)

    [Theory]
    [InlineData("orderId")]
    [InlineData("ORDERID")]
    public void WithoutMetadata_KeyOfARawMember_RemovesOnlyThatMember(string key)
    {
        // Arrange
        var sut = CreateSut(("orderId", 7), ("customerId", 9));

        // Act
        var result = sut.WithoutMetadata(key);

        // Assert
        result.GetMetadata().Keys.ShouldBe(["customerId"]);
        result.ShouldBe(CreateSut(("customerId", 9)));
        sut.GetMetadata().Count.ShouldBe(2);
    }

    [Fact]
    public void WithoutMetadata_KeyOfEveryRawMember_LeavesNoMetadata()
    {
        // Arrange
        var sut = CreateSut(("orderId", 7), ("customerId", 9));

        // Act
        var result = sut.WithoutMetadata("orderId")
            .WithoutMetadata("customerId");

        // Assert
        result.GetMetadata().ShouldBeEmpty();
        result.ShouldBe(CreateSut());
    }

    [Fact]
    public void WithoutMetadata_KeyOfARawMemberAfterAValueWasAdded_RemovesItFromBoth()
    {
        // Arrange
        var sut = CreateSut(("orderId", 7), ("customerId", 9))
            .WithMetadata("limit", 100);

        // Act
        var result = sut.WithoutMetadata("orderId");

        // Assert
        result.GetMetadata().Keys.ShouldBe(["customerId", "limit"], ignoreOrder: true);
        result.Extensions.RawMembers.Keys.ShouldBe(["customerId"]);
    }

    [Fact]
    public void WithoutMetadata_KeyThatIsNotStored_ReturnsAnEqualError()
    {
        // Arrange
        var sut = CreateSut(("orderId", 7));

        // Act
        var result = sut.WithoutMetadata("missing");

        // Assert
        result.ShouldBe(sut);
    }

    #endregion

    #region helper methods

    private static JsonElement CreateErrorsMember()
    {
        return JsonElement.Parse("""[{"detail":"The email is not valid.","pointer":"#/email"}]""");
    }

    private static Sut CreateSut(params ReadOnlySpan<(string Name, object? Value)> rawMembers)
    {
        var builder = ErrorBuilder.Validation(ErrorUri.None, "Test title");
        foreach (var (name, value) in rawMembers)
            builder.SetRawMember(name, value);

        return builder.Build();
    }

    #endregion
}
