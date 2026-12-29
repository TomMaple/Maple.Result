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
using Sut = Maple.Results.Error;

namespace Maple.Results.Tests.Unit.ErrorTests;

public sealed class ErrorExtensionsUnitTests
{
    #region Extensions

    [Fact]
    public void Extensions_ErrorOfAFactoryMethod_ReturnsTheEmptyCollection()
    {
        // Act
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Assert
        sut.Extensions.ShouldBeSameAs(ErrorExtensionCollection.Empty);
    }

    #endregion

    #region Has

    [Fact]
    public void Has_ItemOfTheType_ReturnsTrue()
    {
        // Arrange
        var sut = CreateSut().With(new LegacyMarker(100, 0));

        // Act & Assert
        sut.Has<LegacyMarker>().ShouldBeTrue();
    }

    [Fact]
    public void Has_NoItemOfTheType_ReturnsFalse()
    {
        // Arrange
        var sut = CreateSut().With(new AuditNote("Note."));

        // Act & Assert
        sut.Has<LegacyMarker>().ShouldBeFalse();
    }

    #endregion

    #region TryGet

    [Fact]
    public void TryGet_ItemOfTheType_ReturnsTheSameInstance()
    {
        // Arrange
        var marker = new LegacyMarker(100, 0);
        var sut = CreateSut().With(marker);

        // Act
        var result = sut.TryGet<LegacyMarker>(out var item);

        // Assert
        result.ShouldBeTrue();
        item.ShouldBeSameAs(marker);
    }

    [Fact]
    public void TryGet_NoItemOfTheType_ReturnsFalse()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var result = sut.TryGet<LegacyMarker>(out var item);

        // Assert
        result.ShouldBeFalse();
        item.ShouldBeNull();
    }

    [Fact]
    public void TryGet_UnresolvedEntryOfTheType_ReturnsTheTypedItem()
    {
        // Arrange
        var sut = CreateSut()
            .ToBuilder()
            .SetUnresolved(ErrorExtensionCollection.GetTypeName<AuditNote>(), """{"Text":"Note."}""")
            .Build();

        // Act
        var result = sut.TryGet<AuditNote>(out var item);

        // Assert
        result.ShouldBeTrue();
        item.ShouldBe(new AuditNote("Note."));
    }

    #endregion

    #region With

    [Fact]
    public void With_NullItem_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var exception = Record.Exception(() => sut.With<LegacyMarker>(null!));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>()
            .ParamName.ShouldBe("item");
    }

    [Fact]
    public void With_NewType_ReturnsACopyWithTheItem()
    {
        // Arrange
        var sut = CreateSut();
        var marker = new LegacyMarker(100, 0);

        // Act
        var result = sut.With(marker);

        // Assert
        result.ShouldNotBeSameAs(sut);
        result.Extensions.ShouldBe([marker]);
        sut.Extensions.ShouldBeEmpty();
    }

    [Fact]
    public void With_ExistingType_ReplacesTheItem()
    {
        // Arrange
        var replacement = new LegacyMarker(100, 1);
        var sut = CreateSut().With(new LegacyMarker(100, 0));

        // Act
        var result = sut.With(replacement);

        // Assert
        result.Extensions.ShouldBe([replacement]);
        sut.Extensions.ShouldBe([new LegacyMarker(100, 0)]);
    }

    [Fact]
    public void With_Item_KeepsTheOtherMembers()
    {
        // Arrange
        var sut = Sut.NotFound(ErrorUri.None, "Test title", "Test detail", ErrorUri.Relative("/orders/1"));

        // Act
        var result = sut.With(new LegacyMarker(100, 0));

        // Assert
        result.Category.ShouldBe(ErrorCategory.NotFound);
        result.Title.ShouldBe("Test title");
        result.Detail.ShouldBe("Test detail");
        result.InstanceUri.ShouldBe(ErrorUri.Relative("/orders/1"));
    }

    [Fact]
    public void With_ItemsThatWriteTheSameMember_DoesNotThrow()
    {
        // Arrange
        var sut = CreateSut().With(new QuotaDetails(100, 0));

        // Act
        var exception = Record.Exception(() => sut.With(new QuotaSummary("Nothing left.")));

        // Assert
        exception.ShouldBeNull();
    }

    #endregion

    #region Without

    [Fact]
    public void Without_ItemOfTheType_ReturnsACopyWithoutIt()
    {
        // Arrange
        var note = new AuditNote("Kept.");
        var sut = CreateSut()
            .With(new LegacyMarker(100, 0))
            .With(note);

        // Act
        var result = sut.Without<LegacyMarker>();

        // Assert
        result.Extensions.ShouldBe([note]);
        sut.Has<LegacyMarker>().ShouldBeTrue();
    }

    [Fact]
    public void Without_NoItemOfTheType_ReturnsAnEqualError()
    {
        // Arrange
        var sut = CreateSut().With(new AuditNote("Kept."));

        // Act
        var result = sut.Without<LegacyMarker>();

        // Assert
        result.ShouldBe(sut);
    }

    #endregion

    #region helper methods

    private static Sut CreateSut()
    {
        return Sut.Validation(ErrorUri.None, "Test title");
    }

    #endregion
}
