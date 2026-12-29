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
using System.Collections.Generic;
using System.Linq;

namespace Maple.Results.Tests.Unit.ErrorExtensions.Items;

public sealed class InternalMetadataExtensionsUnitTests
{
    #region GetInternalMetadata

    [Fact]
    public void GetInternalMetadata_ErrorWithoutInternalMetadata_ReturnsAnEmptyDictionary()
    {
        // Arrange
        var sut = CreateError();

        // Act
        var result = sut.GetInternalMetadata();

        // Assert
        result.ShouldBeEmpty();
        sut.Has<InternalMetadata>().ShouldBeFalse();
    }

    [Fact]
    public void GetInternalMetadata_KeyInAnotherCase_IsFound()
    {
        // Arrange
        var sut = CreateError().WithInternalMetadata("upstreamStatus", 502);

        // Act
        var result = sut.GetInternalMetadata();

        // Assert
        result.ShouldHaveSingleItem();
        result["UPSTREAMSTATUS"].ShouldBe(502);
    }

    [Fact]
    public void GetInternalMetadata_NullError_ThrowsArgumentNullException()
    {
        // Act
        var exception = Record.Exception(() => ((Error)null!).GetInternalMetadata());

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("error");
    }

    #endregion

    #region TryGetInternalMetadata

    [Fact]
    public void TryGetInternalMetadata_ValueOfTheKey_ReadsItAsTheRequestedType()
    {
        // Arrange
        var sut = CreateError().WithInternalMetadata("upstreamStatus", 502);

        // Act
        var result = sut.TryGetInternalMetadata<long>("UpstreamStatus", out var value);

        // Assert
        result.ShouldBeTrue();
        value.ShouldBe(502L);
    }

    [Fact]
    public void TryGetInternalMetadata_MissingKeyOrAnotherType_ReturnsFalse()
    {
        // Arrange
        var sut = CreateError().WithInternalMetadata("upstreamStatus", 502);

        // Act & Assert
        sut.TryGetInternalMetadata<int>("missing", out var missing).ShouldBeFalse();
        missing.ShouldBe(0);
        sut.TryGetInternalMetadata<string>("upstreamStatus", out var text).ShouldBeFalse();
        text.ShouldBeNull();
    }

    [Fact]
    public void TryGetInternalMetadata_ValueOfTheMetadata_IsNotFound()
    {
        // Arrange
        var sut = CreateError().WithMetadata("limit", 100);

        // Act
        var result = sut.TryGetInternalMetadata<int>("limit", out _);

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void TryGetInternalMetadata_NullKey_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = CreateError();

        // Act
        var exception = Record.Exception(() => sut.TryGetInternalMetadata<int>(null!, out _));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("key");
    }

    #endregion

    #region WithInternalMetadata (Error)

    [Fact]
    public void WithInternalMetadata_Key_ReturnsACopyWithTheValueAndLeavesTheErrorUntouched()
    {
        // Arrange
        var original = CreateError();

        // Act
        var sut = original.WithInternalMetadata("upstreamStatus", 502);

        // Assert
        sut.GetInternalMetadata()["upstreamStatus"].ShouldBe(502);
        original.GetInternalMetadata().ShouldBeEmpty();
    }

    [Fact]
    public void WithInternalMetadata_SameKeyAsTheMetadata_KeepsBothValues()
    {
        // Act
        var sut = CreateError()
            .WithMetadata("status", "public")
            .WithInternalMetadata("status", "internal");

        // Assert
        sut.GetMetadata()["status"].ShouldBe("public");
        sut.GetInternalMetadata()["status"].ShouldBe("internal");
    }

    [Fact]
    public void WithInternalMetadata_Always_IsNoPublicItemOfTheError()
    {
        // Act
        var sut = CreateError().WithInternalMetadata("upstreamStatus", 502);

        // Assert
        sut.Extensions.ShouldHaveSingleItem().ShouldBeOfType<InternalMetadata>();
        sut.Extensions.OfType<IPublicErrorExtension>().ShouldBeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" padded ")]
    [InlineData("type")]
    public void WithInternalMetadata_AnyKey_AddsEntry(string key)
    {
        // Act
        var sut = CreateError().WithInternalMetadata(key, 1);

        // Assert
        sut.GetInternalMetadata().ShouldHaveSingleItem().Key.ShouldBe(key);
    }

    [Fact]
    public void WithInternalMetadata_NullKey_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = CreateError();

        // Act
        var exception = Record.Exception(() => sut.WithInternalMetadata(null!, 1));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("key");
    }

    [Fact]
    public void WithInternalMetadata_Sequence_AddsAndReplacesTheValues()
    {
        // Arrange
        var original = CreateError().WithInternalMetadata("upstreamStatus", 500);
        var metadata = new Dictionary<string, object?> { ["UpstreamStatus"] = 502, ["attempt"] = 3 };

        // Act
        var sut = original.WithInternalMetadata(metadata);

        // Assert
        sut.GetInternalMetadata().Count.ShouldBe(2);
        sut.GetInternalMetadata().Keys.ShouldContain("UpstreamStatus");
        sut.GetInternalMetadata()["attempt"].ShouldBe(3);
        original.GetInternalMetadata()["upstreamStatus"].ShouldBe(500);
    }

    [Fact]
    public void WithInternalMetadata_NullSequence_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = CreateError();

        // Act
        var exception = Record.Exception(() => sut.WithInternalMetadata((IEnumerable<KeyValuePair<string, object?>>)null!));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("metadata");
    }

    [Fact]
    public void WithInternalMetadata_Tuples_AddsTheValues()
    {
        // Act
        var sut = CreateError().WithInternalMetadata(("upstreamStatus", 502), ("attempt", 3));

        // Assert
        sut.GetInternalMetadata().Keys.ShouldBe(["upstreamStatus", "attempt"]);
    }

    [Fact]
    public void WithInternalMetadata_TuplesWithNullKey_ThrowsArgumentNullExceptionThatReportsMetadata()
    {
        // Arrange
        var sut = CreateError();

        // Act
        var exception = Record.Exception(() => sut.WithInternalMetadata(("attempt", 3), (null!, 1)));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("metadata");
    }

    [Fact]
    public void WithInternalMetadata_SameValues_MakesEqualErrors()
    {
        // Arrange
        var first = CreateError().WithInternalMetadata(("upstreamStatus", 502), ("attempt", 3));
        var second = CreateError().WithInternalMetadata(("attempt", 3), ("upstreamStatus", 502));
        var other = CreateError().WithInternalMetadata(("upstreamStatus", 503), ("attempt", 3));

        // Act & Assert
        second.ShouldBe(first);
        second.GetHashCode().ShouldBe(first.GetHashCode());
        other.ShouldNotBe(first);
    }

    #endregion

    #region WithoutInternalMetadata (Error)

    [Fact]
    public void WithoutInternalMetadata_NoKey_RemovesTheItemAndKeepsTheMetadata()
    {
        // Arrange
        var original = CreateError()
            .WithMetadata("limit", 100)
            .WithInternalMetadata("upstreamStatus", 502);

        // Act
        var sut = original.WithoutInternalMetadata();

        // Assert
        sut.Has<InternalMetadata>().ShouldBeFalse();
        sut.GetMetadata().Count.ShouldBe(1);
        original.GetInternalMetadata().Count.ShouldBe(1);
    }

    [Fact]
    public void WithoutInternalMetadata_KeyInAnotherCase_RemovesTheValue()
    {
        // Arrange
        var original = CreateError().WithInternalMetadata(("upstreamStatus", 502), ("attempt", 3));

        // Act
        var sut = original.WithoutInternalMetadata("ATTEMPT");

        // Assert
        sut.GetInternalMetadata().Keys.ShouldBe(["upstreamStatus"]);
        original.GetInternalMetadata().Count.ShouldBe(2);
    }

    [Fact]
    public void WithoutInternalMetadata_LastKey_RemovesTheItem()
    {
        // Arrange
        var original = CreateError().WithInternalMetadata("upstreamStatus", 502);

        // Act
        var sut = original.WithoutInternalMetadata("upstreamStatus");

        // Assert
        sut.Has<InternalMetadata>().ShouldBeFalse();
        sut.ShouldBe(CreateError());
    }

    [Fact]
    public void WithoutInternalMetadata_NullKey_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = CreateError();

        // Act
        var exception = Record.Exception(() => sut.WithoutInternalMetadata(null!));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("key");
    }

    #endregion

    #region WithInternalMetadata (ErrorBuilder)

    [Fact]
    public void BuilderWithInternalMetadata_ManyCalls_ReturnTheSameBuilderAndKeepTheLastValueOfAKey()
    {
        // Arrange
        var sut = CreateBuilder();

        // Act
        var result = sut
            .WithInternalMetadata("upstreamStatus", 500)
            .WithInternalMetadata("UPSTREAMSTATUS", 502)
            .WithInternalMetadata(new Dictionary<string, object?> { ["attempt"] = 3 })
            .WithInternalMetadata(("host", "api-2"));

        // Assert
        result.ShouldBeSameAs(sut);
        var metadata = sut.Build().GetInternalMetadata();
        metadata.Keys.ShouldBe(["UPSTREAMSTATUS", "attempt", "host"]);
        metadata["upstreamStatus"].ShouldBe(502);
    }

    [Fact]
    public void BuilderWithInternalMetadata_AfterBuild_KeepsTheBuiltError()
    {
        // Arrange
        var sut = CreateBuilder().WithInternalMetadata("attempt", 1);
        var built = sut.Build();

        // Act
        sut.WithInternalMetadata("attempt", 2);

        // Assert
        built.GetInternalMetadata()["attempt"].ShouldBe(1);
        sut.Build().GetInternalMetadata()["attempt"].ShouldBe(2);
    }

    [Fact]
    public void BuilderWithInternalMetadata_EmptySequenceOrNoTuples_AddsNoItem()
    {
        // Arrange
        var sut = CreateBuilder();

        // Act
        sut.WithInternalMetadata(new Dictionary<string, object?>())
            .WithInternalMetadata();

        // Assert
        sut.Build().Has<InternalMetadata>().ShouldBeFalse();
    }

    [Fact]
    public void BuilderWithInternalMetadata_SequenceWithNullKey_ThrowsAndAddsNothing()
    {
        // Arrange
        var sut = CreateBuilder();
        var metadata = new List<KeyValuePair<string, object?>> { new("attempt", 3), new(null!, 1) };

        // Act
        var exception = Record.Exception(() => sut.WithInternalMetadata(metadata));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("metadata");
        sut.Build().Has<InternalMetadata>().ShouldBeFalse();
    }

    [Fact]
    public void BuilderWithInternalMetadata_NullKeyOrNullSequence_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = CreateBuilder();

        // Act
        var keyException = Record.Exception(() => sut.WithInternalMetadata(null!, 1));
        var sequenceException = Record.Exception(() => sut.WithInternalMetadata((IEnumerable<KeyValuePair<string, object?>>)null!));

        // Assert
        keyException.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("key");
        sequenceException.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("metadata");
    }

    [Fact]
    public void BuilderWithInternalMetadata_NullBuilder_ThrowsArgumentNullException()
    {
        // Arrange
        ErrorBuilder sut = null!;

        // Act
        var exception = Record.Exception(() => sut.WithInternalMetadata("attempt", 1));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("builder");
    }

    #endregion

    #region WithoutInternalMetadata (ErrorBuilder)

    [Fact]
    public void BuilderWithoutInternalMetadata_NoKey_RemovesTheItem()
    {
        // Arrange
        var sut = CreateBuilder().WithInternalMetadata(("upstreamStatus", 502), ("attempt", 3));

        // Act
        var result = sut.WithoutInternalMetadata();

        // Assert
        result.ShouldBeSameAs(sut);
        sut.Build().Has<InternalMetadata>().ShouldBeFalse();
    }

    [Fact]
    public void BuilderWithoutInternalMetadata_Key_RemovesTheValueAndTheItemWithItsLastValue()
    {
        // Arrange
        var sut = CreateBuilder().WithInternalMetadata(("upstreamStatus", 502), ("attempt", 3));

        // Act & Assert
        sut.WithoutInternalMetadata("attempt").ShouldBeSameAs(sut);
        sut.Build().GetInternalMetadata().Keys.ShouldBe(["upstreamStatus"]);
        sut.WithoutInternalMetadata("UpstreamStatus");
        sut.Build().Has<InternalMetadata>().ShouldBeFalse();
    }

    [Fact]
    public void BuilderWithoutInternalMetadata_KeyThatIsNotStored_ChangesNothing()
    {
        // Arrange
        var withoutItem = CreateBuilder();
        var withItem = CreateBuilder().WithInternalMetadata("attempt", 3);
        var built = withItem.Build();

        // Act
        withoutItem.WithoutInternalMetadata("attempt");
        withItem.WithoutInternalMetadata("missing");

        // Assert
        withoutItem.Build().Has<InternalMetadata>().ShouldBeFalse();
        withItem.Build().Extensions.ShouldBeSameAs(built.Extensions);
    }

    [Fact]
    public void BuilderWithoutInternalMetadata_NullKey_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = CreateBuilder();

        // Act
        var exception = Record.Exception(() => sut.WithoutInternalMetadata(null!));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>().ParamName.ShouldBe("key");
    }

    #endregion

    #region TryAddInternalMetadata

    [Fact]
    public void TryAddInternalMetadata_MissingKey_AddsTheValueAndKeepsTheOthers()
    {
        // Arrange
        var sut = ErrorBuilder.Failure(ErrorUri.None, "Title")
            .WithInternalMetadata("upstreamStatus", 502);

        // Act
        var result = sut.TryAddInternalMetadata("attempt", 1);

        // Assert
        result.ShouldBeTrue();
        var metadata = sut.Build().GetInternalMetadata();
        metadata.Count.ShouldBe(2);
        metadata["upstreamStatus"].ShouldBe(502);
        metadata["attempt"].ShouldBe(1);
    }

    [Theory]
    [InlineData("attempt")]
    [InlineData("ATTEMPT")]
    public void TryAddInternalMetadata_KeyInTheItem_ChangesNothingAndReturnsFalse(string key)
    {
        // Arrange
        var sut = ErrorBuilder.Failure(ErrorUri.None, "Title")
            .WithInternalMetadata("attempt", 3);

        // Act
        var result = sut.TryAddInternalMetadata(key, 1);

        // Assert
        result.ShouldBeFalse();
        var metadata = sut.Build().GetInternalMetadata();
        metadata.Keys.ShouldBe(["attempt"]);
        metadata["attempt"].ShouldBe(3);
    }

    [Fact]
    public void TryAddInternalMetadata_KeyInTheRawMembersOrTheMetadata_AddsTheValueAndKeepsBoth()
    {
        // Arrange
        var sut = ErrorBuilder.Failure(ErrorUri.None, "Title")
            .WithMetadata("attempt", 3)
            .SetRawMember("attempt", 2);

        // Act
        var result = sut.TryAddInternalMetadata("attempt", 1);

        // Assert
        result.ShouldBeTrue();
        var error = sut.Build();
        error.GetInternalMetadata()["attempt"].ShouldBe(1);
        error.GetMetadata()["attempt"].ShouldBe(3);
        error.Extensions.RawMembers["attempt"].ShouldBe(2);
    }

    [Fact]
    public void TryAddInternalMetadata_NullKey_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = ErrorBuilder.Failure(ErrorUri.None, "Title");

        // Act
        var exception = Record.Exception(() => sut.TryAddInternalMetadata(null!, 1));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>()
            .ParamName.ShouldBe("key");
    }

    [Fact]
    public void TryAddInternalMetadata_NullBuilder_ThrowsArgumentNullException()
    {
        // Arrange
        ErrorBuilder sut = null!;

        // Act
        var exception = Record.Exception(() => sut.TryAddInternalMetadata("attempt", 1));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>()
            .ParamName.ShouldBe("builder");
    }

    #endregion

    #region helper methods

    private static ErrorBuilder CreateBuilder()
    {
        return ErrorBuilder.Unavailable(ErrorUri.None, "Unavailable");
    }

    private static Error CreateError()
    {
        return Error.Unavailable(ErrorUri.None, "Unavailable");
    }

    #endregion
}
