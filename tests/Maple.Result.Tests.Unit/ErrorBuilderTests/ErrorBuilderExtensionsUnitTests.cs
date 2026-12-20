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
using System.Linq;
using Sut = Maple.Results.ErrorBuilder;

namespace Maple.Results.Tests.Unit.ErrorBuilderTests;

public class ErrorBuilderExtensionsUnitTests
{
    #region consts

    private static readonly string MarkerTypeName = ErrorExtensionCollection.GetTypeName<LegacyMarker>();

    #endregion

    #region Build

    [Fact]
    public void Build_NoExtensions_ReturnsTheEmptyCollection()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var result = sut.Build();

        // Assert
        result.Extensions.ShouldBeSameAs(ErrorExtensionCollection.Empty);
    }

    [Fact]
    public void Build_AllExtensionsRemoved_ReturnsTheEmptyCollection()
    {
        // Arrange
        var sut = CreateSut()
            .Set(new LegacyMarker(100, 0))
            .Remove<LegacyMarker>();

        // Act
        var result = sut.Build();

        // Assert
        result.Extensions.ShouldBeSameAs(ErrorExtensionCollection.Empty);
    }

    [Fact]
    public void Build_BuilderChangedAfterwards_DoesNotChangeTheBuiltError()
    {
        // Arrange
        var sut = CreateSut()
            .Set(new LegacyMarker(100, 0));

        var built = sut.Build();

        // Act
        sut.Set(new AuditNote("Added later."))
            .Remove<LegacyMarker>()
            .SetRawMember("traceId", "abc");

        // Assert
        built.Extensions.Entries.Count.ShouldBe(1);
        built.Has<LegacyMarker>().ShouldBeTrue();
        built.Extensions.RawMembers.ShouldBeEmpty();
    }

    [Fact]
    public void Build_NoChangeSinceTheErrorWasRead_SharesItsCollection()
    {
        // Arrange
        var error = CreateSut()
            .Set(new LegacyMarker(100, 0))
            .Build();

        var sut = error.ToBuilder()
            .WithTitle("Another title");

        // Act
        var result = sut.Build();

        // Assert
        result.Extensions.ShouldBeSameAs(error.Extensions);
    }

    #endregion

    #region Remove

    [Fact]
    public void Remove_ItemOfTheType_RemovesItAndKeepsTheOthers()
    {
        // Arrange
        var sut = CreateSut()
            .Set(new LegacyMarker(100, 0))
            .Set(new AuditNote("Kept."));

        // Act
        var result = sut.Remove<LegacyMarker>();

        // Assert
        result.ShouldBeSameAs(sut);
        var error = sut.Build();
        error.Has<LegacyMarker>().ShouldBeFalse();
        error.Has<AuditNote>().ShouldBeTrue();
    }

    [Fact]
    public void Remove_UnresolvedEntryOfTheType_RemovesIt()
    {
        // Arrange
        var sut = CreateSut()
            .SetUnresolved(MarkerTypeName, "100;0");

        // Act
        sut.Remove<LegacyMarker>();

        // Assert
        sut.Build().Extensions.Entries.ShouldBeEmpty();
    }

    [Fact]
    public void Remove_NoItemOfTheType_ChangesNothing()
    {
        // Arrange
        var sut = CreateSut()
            .Set(new AuditNote("Kept."));

        // Act
        var exception = Record.Exception(() => sut.Remove<LegacyMarker>());

        // Assert
        exception.ShouldBeNull();
        sut.Build().Extensions.Entries.Count.ShouldBe(1);
    }

    #endregion

    #region Set

    [Fact]
    public void Set_NullItem_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var exception = Record.Exception(() => sut.Set<LegacyMarker>(null!));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>()
            .ParamName.ShouldBe("item");
    }

    [Fact]
    public void Set_NewType_AddsTheItem()
    {
        // Arrange
        var sut = CreateSut();
        var item = new LegacyMarker(100, 0);

        // Act
        var result = sut.Set(item);

        // Assert
        result.ShouldBeSameAs(sut);
        sut.Build().Extensions.ShouldBe([item]);
    }

    [Fact]
    public void Set_ItemsOfSeveralTypes_KeepsTheOrderOfAddition()
    {
        // Arrange
        var sut = CreateSut();
        var marker = new LegacyMarker(100, 0);
        var note = new AuditNote("Second.");
        var quota = new QuotaDetails(100, 0);

        // Act
        sut.Set(marker)
            .Set(note)
            .Set(quota);

        // Assert
        sut.Build().Extensions.ShouldBe([marker, note, quota]);
    }

    [Fact]
    public void Set_ExistingType_ReplacesTheItemAndMovesItToTheEnd()
    {
        // Arrange
        var note = new AuditNote("Kept.");
        var replacement = new LegacyMarker(100, 1);
        var sut = CreateSut()
            .Set(new LegacyMarker(100, 0))
            .Set(note);

        // Act
        sut.Set(replacement);

        // Assert
        sut.Build().Extensions.ShouldBe([note, replacement]);
    }

    [Fact]
    public void Set_UnresolvedEntryOfTheType_ReplacesIt()
    {
        // Arrange
        var item = new LegacyMarker(100, 1);
        var sut = CreateSut()
            .SetUnresolved(MarkerTypeName, "100;0");

        // Act
        sut.Set(item);

        // Assert
        var entry = sut.Build().Extensions.Entries.ShouldHaveSingleItem();
        entry.Item.ShouldBeSameAs(item);
    }

    [Fact]
    public void Set_TwoConstructedTypesOfAGenericItem_KeepsBoth()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        sut.Set(new GenericMarker<int>(1))
            .Set(new GenericMarker<string>("one"));

        // Assert
        sut.Build().Extensions.Entries.Count.ShouldBe(2);
    }

    [Fact]
    public void Set_ItemsThatWriteTheSameMember_DoesNotThrow()
    {
        // Arrange
        var sut = CreateSut()
            .Set(new QuotaDetails(100, 0));

        // Act
        var exception = Record.Exception(() => sut.Set(new QuotaSummary("Nothing left.")));

        // Assert
        exception.ShouldBeNull();
        sut.Build().Extensions.Entries.Count.ShouldBe(2);
    }

    [Fact]
    public void Set_ItemThatWritesAMemberNamedLikeAStandardMember_DoesNotThrow()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var exception = Record.Exception(() => sut.Set(new TitleOverride("Another title")));

        // Assert
        exception.ShouldBeNull();
        sut.Build().Has<TitleOverride>().ShouldBeTrue();
    }

    #endregion

    #region SetRawMember

    [Fact]
    public void SetRawMember_NullName_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var exception = Record.Exception(() => sut.SetRawMember(null!, 1));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>()
            .ParamName.ShouldBe("name");
    }

    [Fact]
    public void SetRawMember_NewName_AddsTheMember()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var result = sut.SetRawMember("traceId", "abc");

        // Assert
        result.ShouldBeSameAs(sut);
        sut.Build().Extensions.RawMembers["traceId"].ShouldBe("abc");
    }

    [Fact]
    public void SetRawMember_NullValue_KeepsTheMember()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        sut.SetRawMember("traceId", null);

        // Assert
        var rawMembers = sut.Build().Extensions.RawMembers;
        rawMembers.ContainsKey("traceId").ShouldBeTrue();
        rawMembers["traceId"].ShouldBeNull();
    }

    [Fact]
    public void SetRawMember_NameThatDiffersOnlyInCase_ReplacesTheMemberWithTheLastSpelling()
    {
        // Arrange
        var sut = CreateSut()
            .SetRawMember("traceId", "abc");

        // Act
        sut.SetRawMember("TraceId", "def");

        // Assert
        var member = sut.Build().Extensions.RawMembers.ShouldHaveSingleItem();
        member.Key.ShouldBe("TraceId");
        member.Value.ShouldBe("def");
    }

    [Fact]
    public void SetRawMember_NameOfAStandardMember_DoesNotThrow()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var exception = Record.Exception(() => sut.SetRawMember("title", "Another title"));

        // Assert
        exception.ShouldBeNull();
    }

    #endregion

    #region SetUnresolved

    [Fact]
    public void SetUnresolved_NullTypeName_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var exception = Record.Exception(() => sut.SetUnresolved(null!, "100;0"));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>()
            .ParamName.ShouldBe("typeName");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void SetUnresolved_BlankTypeName_ThrowsArgumentException(string typeName)
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var exception = Record.Exception(() => sut.SetUnresolved(typeName, "100;0"));

        // Assert
        exception.ShouldBeOfType<ArgumentException>()
            .ParamName.ShouldBe("typeName");
    }

    [Fact]
    public void SetUnresolved_NewTypeName_AddsAnUnresolvedEntry()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var result = sut.SetUnresolved("OtherApp.Unknown", "some text");

        // Assert
        result.ShouldBeSameAs(sut);
        var entry = sut.Build().Extensions.Entries.ShouldHaveSingleItem();
        entry.TypeName.ShouldBe("OtherApp.Unknown");
        entry.Value.ShouldBe("some text");
        entry.IsUnresolved.ShouldBeTrue();
    }

    [Fact]
    public void SetUnresolved_NullValue_KeepsTheEntry()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        sut.SetUnresolved("OtherApp.Unknown", null);

        // Assert
        var entry = sut.Build().Extensions.Entries.ShouldHaveSingleItem();
        entry.Value.ShouldBeNull();
    }

    [Fact]
    public void SetUnresolved_TypeNameOfAnItem_ReplacesTheItem()
    {
        // Arrange
        var sut = CreateSut()
            .Set(new LegacyMarker(100, 0));

        // Act
        sut.SetUnresolved(MarkerTypeName, "100;1");

        // Assert
        var entry = sut.Build().Extensions.Entries.ShouldHaveSingleItem();
        entry.IsUnresolved.ShouldBeTrue();
        entry.Value.ShouldBe("100;1");
    }

    [Fact]
    public void SetUnresolved_TypeNameInAnotherCase_IsAnotherEntry()
    {
        // Arrange
        var sut = CreateSut()
            .SetUnresolved("OtherApp.Unknown", "first");

        // Act
        sut.SetUnresolved("otherapp.unknown", "second");

        // Assert
        sut.Build().Extensions.Entries.Count.ShouldBe(2);
    }

    #endregion

    #region TryAdd

    [Fact]
    public void TryAdd_NullItem_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var exception = Record.Exception(() => sut.TryAdd<LegacyMarker>(null!));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>()
            .ParamName.ShouldBe("item");
    }

    [Fact]
    public void TryAdd_NewType_AddsTheItemAndReturnsTrue()
    {
        // Arrange
        var sut = CreateSut();
        var item = new LegacyMarker(100, 0);

        // Act
        var result = sut.TryAdd(item);

        // Assert
        result.ShouldBeTrue();
        sut.Build().Extensions.ShouldBe([item]);
    }

    [Fact]
    public void TryAdd_ExistingType_KeepsTheFirstItemAndReturnsFalse()
    {
        // Arrange
        var first = new LegacyMarker(100, 0);
        var sut = CreateSut()
            .Set(first);

        // Act
        var result = sut.TryAdd(new LegacyMarker(100, 1));

        // Assert
        result.ShouldBeFalse();
        sut.Build().Extensions.ShouldBe([first]);
    }

    [Fact]
    public void TryAdd_UnresolvedEntryOfTheType_KeepsItAndReturnsFalse()
    {
        // Arrange
        var sut = CreateSut()
            .SetUnresolved(MarkerTypeName, "100;0");

        // Act
        var result = sut.TryAdd(new LegacyMarker(100, 1));

        // Assert
        result.ShouldBeFalse();
        var entry = sut.Build().Extensions.Entries.ShouldHaveSingleItem();
        entry.IsUnresolved.ShouldBeTrue();
    }

    #endregion

    #region Update

    [Fact]
    public void Update_NullFunction_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var exception = Record.Exception(() => sut.Update<LegacyMarker>(null!));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>()
            .ParamName.ShouldBe("update");
    }

    [Fact]
    public void Update_NoItemOfTheType_PassesNullAndAddsTheResult()
    {
        // Arrange
        var sut = CreateSut();
        LegacyMarker? passed = new(0, 0);

        // Act
        var result = sut.Update<LegacyMarker>(current =>
        {
            passed = current;
            return new LegacyMarker(100, 0);
        });

        // Assert
        result.ShouldBeSameAs(sut);
        passed.ShouldBeNull();
        sut.Build().Extensions.ShouldBe([new LegacyMarker(100, 0)]);
    }

    [Fact]
    public void Update_ItemOfTheType_PassesItAndReplacesItInPlace()
    {
        // Arrange
        var marker = new LegacyMarker(100, 5);
        var note = new AuditNote("After the marker.");
        var sut = CreateSut()
            .Set(marker)
            .Set(note);

        LegacyMarker? passed = null;

        // Act
        sut.Update<LegacyMarker>(current =>
        {
            passed = current;
            return current! with { Remaining = current.Remaining - 1 };
        });

        // Assert
        passed.ShouldBeSameAs(marker);
        sut.Build().Extensions.ShouldBe([new LegacyMarker(100, 4), note]);
    }

    [Fact]
    public void Update_UnresolvedEntryOfTheType_PassesTheTypedItem()
    {
        // Arrange
        var sut = CreateSut()
            .SetUnresolved(MarkerTypeName, "100;5");

        // Act
        sut.Update<LegacyMarker>(current => current! with { Remaining = 4 });

        // Assert
        sut.Build().Extensions.ShouldBe([new LegacyMarker(100, 4)]);
    }

    [Fact]
    public void Update_UnresolvedEntryThatCannotBeRead_PassesNullAndReplacesIt()
    {
        // Arrange
        var sut = CreateSut()
            .SetUnresolved(MarkerTypeName, "damaged");

        LegacyMarker? passed = new(0, 0);

        // Act
        sut.Update<LegacyMarker>(current =>
        {
            passed = current;
            return new LegacyMarker(100, 0);
        });

        // Assert
        passed.ShouldBeNull();
        var entry = sut.Build().Extensions.Entries.ShouldHaveSingleItem();
        entry.Item.ShouldBe(new LegacyMarker(100, 0));
    }

    [Fact]
    public void Update_RawMembersOfAPublicItem_PassesTheTypedItemAndAddsTheResult()
    {
        // Arrange
        var sut = CreateSut()
            .SetRawMember("retryAfterSeconds", 120);

        // Act
        sut.Update<RetryHint>(current => current! with { Seconds = current.Seconds * 2 });

        // Assert
        var error = sut.Build();
        error.Extensions.ShouldBe([new RetryHint(240)]);
        error.Extensions.RawMembers["retryAfterSeconds"].ShouldBe(120);
    }

    [Fact]
    public void Update_FunctionReturnsNull_ThrowsInvalidOperationException()
    {
        // Arrange
        var marker = new LegacyMarker(100, 0);
        var sut = CreateSut()
            .Set(marker);

        // Act
        var exception = Record.Exception(() => sut.Update<LegacyMarker>(_ => null!));

        // Assert
        exception.ShouldBeOfType<InvalidOperationException>()
            .Message.ShouldContain("update");

        sut.Build().Extensions.Single().ShouldBeSameAs(marker);
    }

    #endregion

    #region GetWritable

    [Fact]
    public void GetWritable_NoItemOfTheType_PassesNullAndAddsTheCreatedItem()
    {
        // Arrange
        var sut = CreateSut();
        var passed = ErrorDetails.Empty;

        // Act
        var result = sut.GetWritable<ErrorDetails>(current =>
        {
            passed = current;
            return ErrorDetails.CopyOf(current);
        });

        // Assert
        passed.ShouldBeNull();
        sut.Build().TryGet<ErrorDetails>(out var item).ShouldBeTrue();
        item.ShouldBeSameAs(result);
    }

    [Fact]
    public void GetWritable_SecondCall_ReturnsTheSameItemWithoutCopyingIt()
    {
        // Arrange
        var sut = CreateSut();
        var copies = 0;

        // Act
        var first = sut.GetWritable<ErrorDetails>(Copy);
        var second = sut.GetWritable<ErrorDetails>(Copy);

        // Assert
        second.ShouldBeSameAs(first);
        copies.ShouldBe(1);

        ErrorDetails Copy(ErrorDetails? current)
        {
            copies++;
            return ErrorDetails.CopyOf(current);
        }
    }

    [Fact]
    public void GetWritable_AfterBuild_CopiesTheItemOfTheBuiltError()
    {
        // Arrange
        var sut = CreateSut();
        var first = sut.GetWritable<ErrorDetails>(ErrorDetails.CopyOf);
        var built = sut.Build();

        // Act
        var second = sut.GetWritable<ErrorDetails>(ErrorDetails.CopyOf);

        // Assert
        second.ShouldNotBeSameAs(first);
        built.TryGet<ErrorDetails>(out var item).ShouldBeTrue();
        item.ShouldBeSameAs(first);
    }

    [Fact]
    public void GetWritable_AfterUpdateGotTheItem_CopiesIt()
    {
        // Arrange
        var sut = CreateSut();
        var first = sut.GetWritable<ErrorDetails>(ErrorDetails.CopyOf);
        sut.Update<ErrorDetails>(current => current!);

        // Act
        var second = sut.GetWritable<ErrorDetails>(ErrorDetails.CopyOf);

        // Assert
        second.ShouldNotBeSameAs(first);
    }

    [Fact]
    public void GetWritable_ItemThatTheCallerSet_CopiesItAndKeepsItsPosition()
    {
        // Arrange
        var set = ErrorDetails.Empty.With(new ErrorDetail(null, "First."));
        var sut = CreateSut()
            .Set(set)
            .Set(new LegacyMarker(100, 0));

        // Act
        var result = sut.GetWritable<ErrorDetails>(ErrorDetails.CopyOf);

        // Assert
        result.ShouldNotBeSameAs(set);
        result.Items.ShouldBe(set.Items);
        sut.Build().Extensions.First().ShouldBeSameAs(result);
    }

    [Fact]
    public void WithMetadata_AfterUpdateGotTheItem_DoesNotChangeThatItem()
    {
        // Arrange
        var sut = CreateSut().WithMetadata("limit", 100);
        Metadata? handedOut = null;
        sut.Update<Metadata>(current =>
        {
            handedOut = current;
            return current!;
        });

        // Act
        sut.WithMetadata("limit", 200);

        // Assert
        handedOut!.Values["limit"].ShouldBe(100);
        sut.Build().GetMetadata()["limit"].ShouldBe(200);
    }

    [Fact]
    public void AddErrorDetail_AfterBuild_KeepsTheBuiltError()
    {
        // Arrange
        var sut = CreateSut().AddErrorDetail(null, "First.");
        var built = sut.Build();

        // Act
        sut.AddErrorDetail(null, "Second.");

        // Assert
        built.GetErrorDetails().Count.ShouldBe(1);
        sut.Build().GetErrorDetails().Count.ShouldBe(2);
    }

    #endregion

    #region helper methods

    private static Sut CreateSut()
    {
        return Sut.Validation(ErrorUri.None, "Test title");
    }

    #endregion
}
