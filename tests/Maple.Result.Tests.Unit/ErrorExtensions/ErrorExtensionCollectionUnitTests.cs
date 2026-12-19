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
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json;

namespace Maple.Results.Tests.Unit.ErrorExtensions;

public class ErrorExtensionCollectionUnitTests
{
    #region consts

    private static readonly string MarkerTypeName = ErrorExtensionCollection.GetTypeName<LegacyMarker>();
    private static readonly string NoteTypeName = ErrorExtensionCollection.GetTypeName<AuditNote>();

    #endregion

    #region Empty

    [Fact]
    public void Empty_Always_HasNoEntriesAndNoRawMembers()
    {
        // Act
        var sut = ErrorExtensionCollection.Empty;

        // Assert
        sut.ShouldBeEmpty();
        sut.Entries.ShouldBeEmpty();
        sut.RawMembers.ShouldBeEmpty();
    }

    #endregion

    #region Entries

    [Fact]
    public void Entries_ItemsAndUnresolvedEntries_AreInTheOrderOfAddition()
    {
        // Arrange
        var sut = CreateBuilder()
            .Set(new LegacyMarker(100, 0))
            .SetUnresolved("OtherApp.Unknown", "some text")
            .Set(new AuditNote("Last."))
            .Build()
            .Extensions;

        // Act
        var result = sut.Entries;

        // Assert
        result.Select(entry => entry.TypeName).ShouldBe([MarkerTypeName, "OtherApp.Unknown", NoteTypeName]);
    }

    [Fact]
    public void Entries_CastToList_CannotBeChanged()
    {
        // Arrange
        var sut = CreateBuilder()
            .Set(new LegacyMarker(100, 0))
            .Build()
            .Extensions;
        var entries = (IList<ErrorExtensionEntry>)sut.Entries;

        // Act
        var exception = Record.Exception(() => entries.Clear());

        // Assert
        exception.ShouldBeOfType<NotSupportedException>();
    }

    #endregion

    #region Equals

    [Fact]
    public void Equals_SameItems_ReturnsTrue()
    {
        // Arrange
        var sut = CreateBuilder().Set(new LegacyMarker(100, 0)).Set(new AuditNote("Note.")).Build().Extensions;
        var other = CreateBuilder().Set(new LegacyMarker(100, 0)).Set(new AuditNote("Note.")).Build().Extensions;

        // Act & Assert
        sut.Equals(other).ShouldBeTrue();
        sut.GetHashCode().ShouldBe(other.GetHashCode());
    }

    [Fact]
    public void Equals_SameItemsInAnotherOrder_ReturnsTrue()
    {
        // Arrange
        var sut = CreateBuilder().Set(new LegacyMarker(100, 0)).Set(new AuditNote("Note.")).Build().Extensions;
        var other = CreateBuilder().Set(new AuditNote("Note.")).Set(new LegacyMarker(100, 0)).Build().Extensions;

        // Act & Assert
        sut.Equals(other).ShouldBeTrue();
        sut.GetHashCode().ShouldBe(other.GetHashCode());
    }

    [Fact]
    public void Equals_ItemAndUnresolvedEntryWithItsWrittenValue_ReturnsTrue()
    {
        // Arrange
        var sut = CreateBuilder().Set(new LegacyMarker(100, 0)).Set(new AuditNote("Note.")).Build().Extensions;
        var other = CreateBuilder()
            .SetUnresolved(MarkerTypeName, "100;0")
            .SetUnresolved(NoteTypeName, """{"Text":"Note."}""")
            .Build()
            .Extensions;

        // Act & Assert
        sut.Equals(other).ShouldBeTrue();
        other.Equals(sut).ShouldBeTrue();
        sut.GetHashCode().ShouldBe(other.GetHashCode());
    }

    [Fact]
    public void Equals_CollectionsThatShareAnEntry_ReturnsTrueWithoutWritingTheItem()
    {
        // Arrange
        var marker = new CountingMarker("some text");
        var shared = CreateBuilder().Set(marker).Build();
        var sut = shared.ToBuilder().SetRawMember("traceId", "abc").Build().Extensions;
        var other = shared.ToBuilder().SetRawMember("traceId", "abc").Build().Extensions;

        // Act
        var result = sut.Equals(other);

        // Assert
        result.ShouldBeTrue();
        marker.WriteCount.ShouldBe(0);
    }

    [Fact]
    public void Equals_UnresolvedEntryWithTheSameJsonInAnotherForm_ReturnsFalse()
    {
        // Arrange
        var sut = CreateBuilder().Set(new AuditNote("Note.")).Build().Extensions;
        var other = CreateBuilder().SetUnresolved(NoteTypeName, """{ "Text": "Note." }""").Build().Extensions;

        // Act & Assert
        sut.Equals(other).ShouldBeFalse();
    }

    [Fact]
    public void Equals_ItemWithAnotherValue_ReturnsFalse()
    {
        // Arrange
        var sut = CreateBuilder().Set(new LegacyMarker(100, 0)).Build().Extensions;
        var other = CreateBuilder().Set(new LegacyMarker(100, 1)).Build().Extensions;

        // Act & Assert
        sut.Equals(other).ShouldBeFalse();
    }

    [Fact]
    public void Equals_ItemOfAnotherTypeWithTheSameWrittenValue_ReturnsFalse()
    {
        // Arrange
        var sut = CreateBuilder().Set(new LegacyMarker(100, 0)).Build().Extensions;
        var other = CreateBuilder().Set(new CountingMarker("100;0")).Build().Extensions;

        // Act & Assert
        sut.Equals(other).ShouldBeFalse();
    }

    [Fact]
    public void Equals_OneItemMore_ReturnsFalse()
    {
        // Arrange
        var sut = CreateBuilder().Set(new LegacyMarker(100, 0)).Build().Extensions;
        var other = CreateBuilder().Set(new LegacyMarker(100, 0)).Set(new AuditNote("Note.")).Build().Extensions;

        // Act & Assert
        sut.Equals(other).ShouldBeFalse();
        other.Equals(sut).ShouldBeFalse();
    }

    [Fact]
    public void Equals_SameRawMembers_ReturnsTrue()
    {
        // Arrange
        var sut = CreateBuilder().SetRawMember("traceId", "abc").SetRawMember("limit", 100).Build().Extensions;
        var other = CreateBuilder().SetRawMember("limit", 100).SetRawMember("traceId", "abc").Build().Extensions;

        // Act & Assert
        sut.Equals(other).ShouldBeTrue();
        sut.GetHashCode().ShouldBe(other.GetHashCode());
    }

    [Theory]
    [InlineData("traceId", "def")]
    [InlineData("TraceId", "abc")]
    [InlineData("other", "abc")]
    public void Equals_AnotherRawMember_ReturnsFalse(string name, string value)
    {
        // Arrange
        var sut = CreateBuilder().SetRawMember("traceId", "abc").Build().Extensions;
        var other = CreateBuilder().SetRawMember(name, value).Build().Extensions;

        // Act & Assert
        sut.Equals(other).ShouldBeFalse();
    }

    [Fact]
    public void Equals_ItemAndTheRawMembersThatItWrites_ReturnsFalse()
    {
        // Arrange
        var quota = new QuotaDetails(100, 0);
        var sut = CreateBuilder().Set(quota).Build().Extensions;
        var other = CreateBuilder().SetRawMember("quota", ((IPublicErrorExtension)quota).GetMembers()["quota"]).Build().Extensions;

        // Act & Assert
        sut.Equals(other).ShouldBeFalse();
    }

    [Fact]
    public void Equals_Null_ReturnsFalse()
    {
        // Arrange
        var sut = CreateBuilder().Set(new LegacyMarker(100, 0)).Build().Extensions;

        // Act & Assert
        sut.Equals(null).ShouldBeFalse();
        sut.Equals((object?)null).ShouldBeFalse();
    }

    [Fact]
    public void Equals_ObjectThatIsAnEqualCollection_ReturnsTrue()
    {
        // Arrange
        var sut = CreateBuilder().Set(new LegacyMarker(100, 0)).Build().Extensions;
        object other = CreateBuilder().Set(new LegacyMarker(100, 0)).Build().Extensions;

        // Act & Assert
        sut.Equals(other).ShouldBeTrue();
    }

    [Fact]
    public void Equals_ObjectOfAnotherType_ReturnsFalse()
    {
        // Arrange
        var sut = ErrorExtensionCollection.Empty;

        // Act & Assert
        sut.Equals("text").ShouldBeFalse();
    }

    #endregion

    #region GetEnumerator

    [Fact]
    public void GetEnumerator_ItemsAndUnresolvedEntries_ReturnsTheItemsInTheOrderOfAddition()
    {
        // Arrange
        var marker = new LegacyMarker(100, 0);
        var note = new AuditNote("Last.");
        var sut = CreateBuilder()
            .Set(marker)
            .SetUnresolved("OtherApp.Unknown", "some text")
            .Set(note)
            .Build()
            .Extensions;

        // Act
        var result = sut.ToList();

        // Assert
        result.ShouldBe([marker, note]);
    }

    [Fact]
    public void GetEnumerator_NonGeneric_ReturnsTheSameItems()
    {
        // Arrange
        var marker = new LegacyMarker(100, 0);
        IEnumerable sut = CreateBuilder().Set(marker).Build().Extensions;

        // Act
        var result = sut.Cast<object>().ToList();

        // Assert
        result.ShouldBe([marker]);
    }

    [Fact]
    public void GetEnumerator_PublicAndInternalItems_LetsAWriterFindThePublicOnes()
    {
        // Arrange
        var sut = CreateBuilder()
            .Set(new LegacyMarker(100, 0))
            .Set(new QuotaDetails(100, 0))
            .Set(new AuditNote("Internal."))
            .Build()
            .Extensions;

        // Act
        var result = sut.OfType<IPublicErrorExtension>().ToList();

        // Assert
        var publicItem = result.ShouldHaveSingleItem();
        publicItem.GetMembers().Keys.ShouldBe(["quota"]);
    }

    #endregion

    #region GetTypeName

    [Fact]
    public void GetTypeName_Type_ReturnsItsNameWithTheNamespace()
    {
        // Act
        var result = ErrorExtensionCollection.GetTypeName<LegacyMarker>();

        // Assert
        result.ShouldBe("Maple.Results.Tests.Unit.TestingInfrastructure.Fakes.LegacyMarker");
    }

    [Fact]
    public void GetTypeName_NestedType_ReturnsItsNameWithTheTypeThatContainsIt()
    {
        // Act
        var result = ErrorExtensionCollection.GetTypeName<NestedMarker>();

        // Assert
        result.ShouldBe("Maple.Results.Tests.Unit.ErrorExtensions.ErrorExtensionCollectionUnitTests+NestedMarker");
    }

    [Fact]
    public void GetTypeName_ConstructedGenericType_ReturnsItsNameWithoutTheAssemblyOfTheArgument()
    {
        // Act
        var result = ErrorExtensionCollection.GetTypeName<GenericMarker<int>>();

        // Assert
        result.ShouldBe("Maple.Results.Tests.Unit.TestingInfrastructure.Fakes.GenericMarker`1[System.Int32]");
    }

    #endregion

    #region Has

    [Fact]
    public void Has_ItemOfTheType_ReturnsTrue()
    {
        // Arrange
        var sut = CreateBuilder().Set(new LegacyMarker(100, 0)).Build().Extensions;

        // Act & Assert
        sut.Has<LegacyMarker>().ShouldBeTrue();
    }

    [Fact]
    public void Has_NoItemOfTheType_ReturnsFalse()
    {
        // Arrange
        var sut = CreateBuilder().Set(new AuditNote("Note.")).Build().Extensions;

        // Act & Assert
        sut.Has<LegacyMarker>().ShouldBeFalse();
    }

    [Theory]
    [InlineData("100;0", true)]
    [InlineData("damaged", false)]
    public void Has_UnresolvedEntryOfTheType_ReturnsWhetherItCanBeRead(string value, bool expected)
    {
        // Arrange
        var sut = CreateBuilder().SetUnresolved(MarkerTypeName, value).Build().Extensions;

        // Act & Assert
        sut.Has<LegacyMarker>().ShouldBe(expected);
    }

    #endregion

    #region RawMembers

    [Fact]
    public void RawMembers_CastToDictionary_CannotBeChanged()
    {
        // Arrange
        var sut = CreateBuilder().SetRawMember("traceId", "abc").Build().Extensions;
        var rawMembers = (IDictionary<string, object?>)sut.RawMembers;

        // Act
        var exception = Record.Exception(() => rawMembers.Clear());

        // Assert
        exception.ShouldBeOfType<NotSupportedException>();
    }

    [Fact]
    public void RawMembers_NameInAnotherCase_FindsTheMember()
    {
        // Arrange
        var sut = CreateBuilder().SetRawMember("traceId", "abc").Build().Extensions;

        // Act
        var result = sut.RawMembers["TRACEID"];

        // Assert
        result.ShouldBe("abc");
    }

    #endregion

    #region TryGet

    [Fact]
    public void TryGet_ItemOfTheType_ReturnsTheSameInstance()
    {
        // Arrange
        var marker = new LegacyMarker(100, 0);
        var sut = CreateBuilder().Set(new AuditNote("Note.")).Set(marker).Build().Extensions;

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
        var sut = CreateBuilder().Set(new AuditNote("Note.")).Build().Extensions;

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
        var sut = CreateBuilder()
            .SetUnresolved("OtherApp.Unknown", "some text")
            .SetUnresolved(MarkerTypeName, "100;0")
            .Build()
            .Extensions;

        // Act
        var result = sut.TryGet<LegacyMarker>(out var item);

        // Assert
        result.ShouldBeTrue();
        item.ShouldBe(new LegacyMarker(100, 0));
    }

    [Fact]
    public void TryGet_UnresolvedEntryOfTheType_LeavesTheEntryUnresolved()
    {
        // Arrange
        var sut = CreateBuilder().SetUnresolved(MarkerTypeName, "100;0").Build().Extensions;

        // Act
        sut.TryGet<LegacyMarker>(out _);

        // Assert
        sut.ShouldBeEmpty();
        sut.Entries.ShouldHaveSingleItem().IsUnresolved.ShouldBeTrue();
    }

    [Theory]
    [InlineData("damaged")]
    [InlineData(null)]
    public void TryGet_UnresolvedEntryThatCannotBeRead_ReturnsFalseAndKeepsTheEntry(string? value)
    {
        // Arrange
        var sut = CreateBuilder().SetUnresolved(MarkerTypeName, value).Build().Extensions;

        // Act
        var exception = Record.Exception(() => sut.TryGet<LegacyMarker>(out _));
        var result = sut.TryGet<LegacyMarker>(out var item);

        // Assert
        exception.ShouldBeNull();
        result.ShouldBeFalse();
        item.ShouldBeNull();
        sut.Entries.ShouldHaveSingleItem().Value.ShouldBe(value);
    }

    [Fact]
    public void TryGet_RawMembersOfAPublicItem_ReturnsTheTypedItem()
    {
        // Arrange
        using var document = JsonDocument.Parse("""{"Limit":100,"Remaining":0}""");
        var sut = CreateBuilder()
            .SetRawMember("traceId", "abc")
            .SetRawMember("quota", document.RootElement.Clone())
            .Build()
            .Extensions;

        // Act
        var result = sut.TryGet<QuotaDetails>(out var item);

        // Assert
        result.ShouldBeTrue();
        item.ShouldBe(new QuotaDetails(100, 0));
    }

    [Fact]
    public void TryGet_RawMembersOfAPublicItemWithItsOwnFormat_ReturnsTheTypedItem()
    {
        // Arrange
        var sut = CreateBuilder().SetRawMember("retryAfterSeconds", 120).Build().Extensions;

        // Act
        var result = sut.TryGet<RetryHint>(out var item);

        // Assert
        result.ShouldBeTrue();
        item.ShouldBe(new RetryHint(120));
    }

    [Fact]
    public void TryGet_RawMembersThatThePublicItemCannotRead_ReturnsFalse()
    {
        // Arrange
        var sut = CreateBuilder().SetRawMember("retryAfterSeconds", "soon").Build().Extensions;

        // Act
        var result = sut.TryGet<RetryHint>(out var item);

        // Assert
        result.ShouldBeFalse();
        item.ShouldBeNull();
    }

    [Fact]
    public void TryGet_RawMembersAndAnItemOfTheType_ReturnsTheItem()
    {
        // Arrange
        using var document = JsonDocument.Parse("""{"Limit":1,"Remaining":1}""");
        var quota = new QuotaDetails(100, 0);
        var sut = CreateBuilder()
            .SetRawMember("quota", document.RootElement.Clone())
            .Set(quota)
            .Build()
            .Extensions;

        // Act
        sut.TryGet<QuotaDetails>(out var item);

        // Assert
        item.ShouldBeSameAs(quota);
    }

    [Fact]
    public void TryGet_RawMembersAndAnItemThatIsNotPublic_ReturnsFalse()
    {
        // Arrange
        var sut = CreateBuilder().SetRawMember("marker", "100;0").Build().Extensions;

        // Act
        var result = sut.TryGet<LegacyMarker>(out var item);

        // Assert
        result.ShouldBeFalse();
        item.ShouldBeNull();
    }

    #endregion

    #region helper methods

    private static ErrorBuilder CreateBuilder()
    {
        return ErrorBuilder.Validation(ErrorUri.None, "Test title");
    }

    #endregion

    #region nested types

    private sealed record NestedMarker : IErrorExtension<NestedMarker>
    {
        public string? Write()
        {
            return null;
        }

        public static bool TryRead(string? value, [NotNullWhen(true)] out NestedMarker? item)
        {
            item = null;

            return false;
        }
    }

    #endregion
}
