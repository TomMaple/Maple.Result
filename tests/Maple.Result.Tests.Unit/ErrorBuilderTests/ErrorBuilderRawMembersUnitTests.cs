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
using System.Text.Json;

namespace Maple.Results.Tests.Unit.ErrorBuilderTests;

/// <summary>
///     Removing or replacing an item or a metadata value that is read from the raw members of the error to build (issue #421).
/// </summary>
public sealed class ErrorBuilderRawMembersUnitTests
{
    #region AddErrorDetail

    [Fact]
    public void AddErrorDetail_RawMemberSetAfterAnErrorDetail_RemovesTheMember()
    {
        // Arrange
        var sut = CreateSut()
            .AddErrorDetail("#/name", "The name is empty.")
            .SetRawMember("errors", CreateErrorsMember());

        // Act
        sut.AddErrorDetail("#/age", "The age is negative.");

        // Assert
        var error = sut.Build();
        error.GetErrorDetails().Count.ShouldBe(2);
        error.Extensions.RawMembers.ShouldBeEmpty();
    }

    #endregion

    #region Remove

    [Fact]
    public void Remove_PublicItemInTheRawMembers_RemovesTheMemberWithItsName()
    {
        // Arrange
        var sut = CreateSut(("retryAfterSeconds", 120), ("orderId", 7));

        // Act
        sut.Remove<RetryHint>();

        // Assert
        var error = sut.Build();
        error.Has<RetryHint>().ShouldBeFalse();
        error.Extensions.RawMembers.Keys.ShouldBe(["orderId"]);
    }

    [Fact]
    public void Remove_ErrorDetailsInTheRawMembers_RemovesTheirMember()
    {
        // Arrange
        var sut = CreateSut(("errors", CreateErrorsMember()), ("orderId", 7));

        // Act
        sut.Remove<ErrorDetails>();

        // Assert
        var error = sut.Build();
        error.Has<ErrorDetails>().ShouldBeFalse();
        error.Extensions.RawMembers.Keys.ShouldBe(["orderId"]);
    }

    [Fact]
    public void Remove_RawMembersOfAnErrorAlreadyBuilt_DoesNotChangeThatError()
    {
        // Arrange
        var sut = CreateSut(("retryAfterSeconds", 120));
        var built = sut.Build();

        // Act
        sut.Remove<RetryHint>();

        // Assert
        sut.Build().Extensions.ShouldBeSameAs(ErrorExtensionCollection.Empty);
        built.Has<RetryHint>().ShouldBeTrue();
    }

    [Fact]
    public void Remove_NoRawMemberOfTheItem_DoesNotCopyTheCollection()
    {
        // Arrange
        var sut = CreateSut(("orderId", 7));
        var built = sut.Build();

        // Act
        sut.Remove<RetryHint>();

        // Assert
        sut.Build().Extensions.ShouldBeSameAs(built.Extensions);
    }

    #endregion

    #region Set

    [Fact]
    public void Set_PublicItemInTheRawMembers_ReplacesTheMemberWithItsName()
    {
        // Arrange
        var sut = CreateSut(("retryAfterSeconds", 120), ("orderId", 7));

        // Act
        sut.Set(new RetryHint(240));

        // Assert
        var error = sut.Build();
        error.Extensions.ShouldBe([new RetryHint(240)]);
        error.Extensions.RawMembers.Keys.ShouldBe(["orderId"]);
    }

    #endregion

    #region TryAdd

    [Fact]
    public void TryAdd_PublicItemInTheRawMembers_KeepsItAndReturnsFalse()
    {
        // Arrange
        var sut = CreateSut(("retryAfterSeconds", 120));

        // Act
        var result = sut.TryAdd(new RetryHint(240));

        // Assert
        result.ShouldBeFalse();
        sut.Build().ShouldBe(CreateSut(("retryAfterSeconds", 120)).Build());
    }

    [Fact]
    public void TryAdd_RawMemberThatTheItemCannotRead_ReplacesTheMember()
    {
        // Arrange
        var sut = CreateSut(("retryAfterSeconds", "soon"));

        // Act
        var result = sut.TryAdd(new RetryHint(240));

        // Assert
        result.ShouldBeTrue();
        var error = sut.Build();
        error.Extensions.ShouldBe([new RetryHint(240)]);
        error.Extensions.RawMembers.ShouldBeEmpty();
    }

    [Fact]
    public void TryAdd_ItemThatIsNotPublic_AddsItAndKeepsTheRawMembers()
    {
        // Arrange
        var sut = CreateSut(("orderId", 7));

        // Act
        var result = sut.TryAdd(new LegacyMarker(100, 0));

        // Assert
        result.ShouldBeTrue();
        sut.Build().Extensions.RawMembers.Keys.ShouldBe(["orderId"]);
    }

    [Fact]
    public void TryAdd_MetadataItemWithRawMembers_KeepsTheirMetadataAndReturnsFalse()
    {
        // Arrange
        var sut = CreateSut(("orderId", 7));
        CreateSut()
            .WithMetadata("limit", 100)
            .Build()
            .TryGet<Metadata>(out var metadata);

        // Act
        var result = sut.TryAdd(metadata!);

        // Assert
        result.ShouldBeFalse();
        sut.Build().GetMetadata().Keys.ShouldBe(["orderId"]);
    }

    [Fact]
    public void TryAdd_ItemOfTheTypeExists_KeepsTheRawMember()
    {
        // Arrange
        var sut = CreateSut()
            .Set(new RetryHint(240))
            .SetRawMember("retryAfterSeconds", 120);

        // Act
        var result = sut.TryAdd(new RetryHint(360));

        // Assert
        result.ShouldBeFalse();
        sut.Build().Extensions.RawMembers.Keys.ShouldBe(["retryAfterSeconds"]);
    }

    #endregion

    #region WithoutMetadata()

    [Fact]
    public void WithoutMetadata_RawMembers_RemovesAllOfThem()
    {
        // Arrange
        var sut = CreateSut(("orderId", 7), ("customerId", 9));

        // Act
        sut.WithoutMetadata();

        // Assert
        sut.Build().Extensions.ShouldBeSameAs(ErrorExtensionCollection.Empty);
    }

    [Fact]
    public void WithoutMetadata_RawMembersAndAnotherItem_KeepsTheItem()
    {
        // Arrange
        var note = new AuditNote("Kept.");
        var sut = CreateSut(("orderId", 7))
            .Set(note);

        // Act
        sut.WithoutMetadata();

        // Assert
        var error = sut.Build();
        error.Extensions.ShouldBe([note]);
        error.Extensions.RawMembers.ShouldBeEmpty();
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
        sut.WithoutMetadata(key);

        // Assert
        sut.Build().ShouldBe(CreateSut(("customerId", 9)).Build());
    }

    [Fact]
    public void WithoutMetadata_KeyOfEveryRawMember_LeavesNoMetadata()
    {
        // Arrange
        var sut = CreateSut(("orderId", 7), ("customerId", 9));

        // Act
        sut.WithoutMetadata("orderId")
            .WithoutMetadata("customerId");

        // Assert
        sut.Build().Extensions.ShouldBeSameAs(ErrorExtensionCollection.Empty);
    }

    [Fact]
    public void WithoutMetadata_LastKeyWithRawMembersAddedLater_KeepsThemAndLeavesNoMetadata()
    {
        // Arrange
        var sut = CreateSut()
            .WithMetadata("limit", 100)
            .SetRawMember("errors", CreateErrorsMember());

        // Act
        sut.WithoutMetadata("limit");

        // Assert
        var error = sut.Build();
        error.GetMetadata().ShouldBeEmpty();
        error.Has<ErrorDetails>().ShouldBeTrue();
    }

    #endregion

    #region helper methods

    private static JsonElement CreateErrorsMember()
    {
        return JsonElement.Parse("""[{"detail":"The email is not valid.","pointer":"#/email"}]""");
    }

    private static ErrorBuilder CreateSut(params ReadOnlySpan<(string Name, object? Value)> rawMembers)
    {
        var builder = ErrorBuilder.Validation(ErrorUri.None, "Test title");
        foreach (var (name, value) in rawMembers)
            builder.SetRawMember(name, value);

        return builder;
    }

    #endregion
}
