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
using Sut = Maple.Results.ErrorBuilder;

namespace Maple.Results.Tests.Unit.ErrorBuilderTests;

public class ErrorBuilderUnitTests
{
    #region ctor

    [Fact]
    public void Ctor_RequiredMembers_BuildsErrorWithDefaults()
    {
        // Arrange
        var sut = new Sut(ErrorCategory.Conflict, ErrorUri.Tag("tag:test.com,2024:Test"), "Test title");

        // Act
        var result = sut.Build();

        // Assert
        result.Category.ShouldBe(ErrorCategory.Conflict);
        result.TypeUri.ShouldBe(ErrorUri.Tag("tag:test.com,2024:Test"));
        result.Title.ShouldBe("Test title");
        result.Detail.ShouldBeNull();
        result.DetailTemplated.ShouldBeNull();
        result.InstanceUri.ShouldBeNull();
        result.Extensions.ShouldBeEmpty();
    }

    [Fact]
    public void Ctor_DefaultErrorUri_BuildsErrorWithAboutBlankTypeUri()
    {
        // Act
        var result = new Sut(ErrorCategory.Failure, default, "Test title").Build();

        // Assert
        result.TypeUri.ShouldBe(ErrorUri.None);
    }

    [Theory]
    [MemberData(nameof(ErrorTests.ErrorUnitTests.TypeAndInstanceUris), MemberType = typeof(ErrorTests.ErrorUnitTests))]
    public void Build_TypeAndInstanceUri_KeepsTheErrorUris(ErrorUri typeUri, ErrorUri? instanceUri)
    {
        // Arrange
        var sut = new Sut(ErrorCategory.Conflict, typeUri, "Test title").WithInstanceUri(instanceUri);

        // Act
        var result = sut.Build();

        // Assert
        result.TypeUri.ShouldBe(typeUri);
        result.InstanceUri.ShouldBe(instanceUri);
    }

    [Fact]
    public void Ctor_UndefinedCategory_ThrowsArgumentOutOfRangeException()
    {
        // Act
        var exception = Record.Exception(() => new Sut((ErrorCategory)999, ErrorUri.None, "Test title"));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentOutOfRangeException>();
        var argumentOutOfRangeException = exception as ArgumentOutOfRangeException;
        argumentOutOfRangeException.ShouldNotBeNull();
        argumentOutOfRangeException.ParamName.ShouldBe("category");
    }

    [Fact]
    public void Ctor_NullTitle_ThrowsArgumentNullException()
    {
        // Act
        var exception = Record.Exception(() => new Sut(ErrorCategory.Failure, ErrorUri.None, null!));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Ctor_BlankTitle_ThrowsArgumentException(string title)
    {
        // Act
        var exception = Record.Exception(() => new Sut(ErrorCategory.Failure, ErrorUri.None, title));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
    }

    #endregion

    #region factory methods

    public static TheoryData<Func<ErrorUri, string, Sut>, ErrorCategory> FactoryMethods => new()
    {
        { Sut.Validation, ErrorCategory.Validation },
        { Sut.Unauthenticated, ErrorCategory.Unauthenticated },
        { Sut.PermissionDenied, ErrorCategory.PermissionDenied },
        { Sut.NotFound, ErrorCategory.NotFound },
        { Sut.Timeout, ErrorCategory.Timeout },
        { Sut.Conflict, ErrorCategory.Conflict },
        { Sut.Failure, ErrorCategory.Failure },
        { Sut.Critical, ErrorCategory.Critical },
        { Sut.NotImplemented, ErrorCategory.NotImplemented },
        { Sut.Unavailable, ErrorCategory.Unavailable },
        { Sut.LimitExceeded, ErrorCategory.LimitExceeded }
    };

    [Theory]
    [MemberData(nameof(FactoryMethods))]
    public void FactoryMethod_Always_BuildsErrorOfItsCategory(Func<ErrorUri, string, Sut> factory,
        ErrorCategory expectedCategory)
    {
        // Act
        var result = factory(ErrorUri.Tag("tag:test.com,2024:Test"), "Test title").Build();

        // Assert
        result.Category.ShouldBe(expectedCategory);
        result.TypeUri.ShouldBe(ErrorUri.Tag("tag:test.com,2024:Test"));
        result.Title.ShouldBe("Test title");
    }

    [Theory]
    [MemberData(nameof(FactoryMethods))]
    public void FactoryMethod_BlankTitle_ThrowsArgumentException(Func<ErrorUri, string, Sut> factory,
        ErrorCategory _)
    {
        // Act
        var exception = Record.Exception(() => factory(ErrorUri.None, " "));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeAssignableTo<ArgumentException>();
    }

    #endregion

    #region setters

    [Fact]
    public void Setters_AllMembers_BuildErrorWithAllMembers()
    {
        // Arrange
        var detailTemplated = new TemplatedMessage("message-id", new Dictionary<string, object?> { ["key"] = "value" });

        // Act
        var result = Sut.Validation(ErrorUri.None, "Initial title")
            .WithCategory(ErrorCategory.NotFound)
            .WithTypeUri(ErrorUri.Tag("tag:test.com,2024:Test"))
            .WithTitle("Test title")
            .WithDetail("Test description.")
            .WithDetailTemplated(detailTemplated)
            .WithInstanceUri(ErrorUri.Locator("http://test.com/instance/1013"))
            .Build();

        // Assert
        result.Category.ShouldBe(ErrorCategory.NotFound);
        result.TypeUri.ShouldBe(ErrorUri.Tag("tag:test.com,2024:Test"));
        result.Title.ShouldBe("Test title");
        result.Detail.ShouldBe("Test description.");
        result.DetailTemplated.ShouldBe(detailTemplated);
        result.InstanceUri.ShouldBe(ErrorUri.Locator("http://test.com/instance/1013"));
    }

    [Fact]
    public void Setters_Always_ReturnSameBuilder()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act & Assert
        sut.WithCategory(ErrorCategory.Failure).ShouldBeSameAs(sut);
        sut.WithTypeUri(ErrorUri.None).ShouldBeSameAs(sut);
        sut.WithTitle("Other title").ShouldBeSameAs(sut);
        sut.WithDetail("Detail").ShouldBeSameAs(sut);
        sut.WithDetailTemplated("message-id").ShouldBeSameAs(sut);
        sut.WithDetailTemplated((TemplatedMessage?)null).ShouldBeSameAs(sut);
        sut.WithInstanceUri(null).ShouldBeSameAs(sut);
#if PENDING_393 // Waits for the ErrorDetails and Metadata items (#393).
        sut.AddErrorDetail(null, "Detail").ShouldBeSameAs(sut);
        sut.AddErrorDetail(new ErrorDetail(null, "Detail")).ShouldBeSameAs(sut);
        sut.WithoutErrorDetails().ShouldBeSameAs(sut);
        sut.WithMetadata("limit", 1).ShouldBeSameAs(sut);
        sut.WithMetadata([new KeyValuePair<string, object?>("other", 2)]).ShouldBeSameAs(sut);
        sut.WithoutMetadata("limit").ShouldBeSameAs(sut);
        sut.WithoutMetadata().ShouldBeSameAs(sut);
#endif
    }

    [Fact]
    public void Setters_NullOptionalMembers_ClearThem()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title")
            .WithDetail("Detail")
            .WithDetailTemplated("message-id")
            .WithInstanceUri(ErrorUri.Locator("http://test.com/instance/1013"));

        // Act
        var result = sut
            .WithDetail(null)
            .WithDetailTemplated((TemplatedMessage?)null)
            .WithInstanceUri(null)
            .Build();

        // Assert
        result.Detail.ShouldBeNull();
        result.DetailTemplated.ShouldBeNull();
        result.InstanceUri.ShouldBeNull();
    }

    [Fact]
    public void WithInstanceUri_None_ThrowsArgumentExceptionAndKeepsPreviousValue()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title")
            .WithInstanceUri(ErrorUri.Relative("/account/12345/msgs/abc"));

        // Act
        var exception = Record.Exception(() => sut.WithInstanceUri(ErrorUri.None));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("instanceUri");
        sut.Build().InstanceUri.ShouldBe(ErrorUri.Relative("/account/12345/msgs/abc"));
    }

    [Fact]
    public void WithInstanceUri_Default_ThrowsArgumentException()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithInstanceUri(default(ErrorUri)));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("instanceUri");
    }

    [Fact]
    public void WithInstanceUri_Urn_BuildsErrorWithUrnInstanceUri()
    {
        // Act
        var result = Sut.Validation(ErrorUri.None, "Test title")
            .WithInstanceUri(ErrorUri.Urn("urn:uuid:6e8bc430-9c3a-11d9-9669-0800200c9a66"))
            .Build();

        // Assert
        result.InstanceUri.ShouldBe(ErrorUri.Urn("urn:uuid:6e8bc430-9c3a-11d9-9669-0800200c9a66"));
    }

    [Fact]
    public void WithCategory_UndefinedCategory_ThrowsArgumentOutOfRangeExceptionAndKeepsPreviousValue()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithCategory((ErrorCategory)999));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentOutOfRangeException>();
        sut.Build().Category.ShouldBe(ErrorCategory.Validation);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void WithTitle_NullOrBlankTitle_ThrowsArgumentExceptionAndKeepsPreviousValue(string? title)
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithTitle(title!));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeAssignableTo<ArgumentException>();
        sut.Build().Title.ShouldBe("Test title");
    }

    [Fact]
    public void WithDetailTemplated_TemplateIdAndParameters_BuildsTemplatedMessage()
    {
        // Act
        var result = Sut.Validation(ErrorUri.None, "Test title")
            .WithDetailTemplated("message-id", ("min", 3), ("name", null))
            .Build();

        // Assert
        result.DetailTemplated.ShouldNotBeNull();
        result.DetailTemplated.TemplateId.ShouldBe("message-id");
        result.DetailTemplated.Parameters.ShouldNotBeNull();
        result.DetailTemplated.Parameters.Count.ShouldBe(2);
        result.DetailTemplated.Parameters["min"].ShouldBe(3);
        result.DetailTemplated.Parameters["name"].ShouldBeNull();
    }

    [Fact]
    public void WithDetailTemplated_NullLiteral_ClearsTheValue()
    {
        // Act
        var result = Sut.Validation(ErrorUri.None, "Test title")
            .WithDetailTemplated("message-id")
            .WithDetailTemplated(null)
            .Build();

        // Assert
        result.DetailTemplated.ShouldBeNull();
    }
    [Fact]
    public void WithDetailTemplated_TemplateIdAndNullValues_BuildsNullParameters()
    {
        // Act
        var result = Sut.Validation(ErrorUri.None, "Test title")
            .WithDetailTemplated("message-id", null)
            .Build();

        // Assert
        result.DetailTemplated.ShouldNotBeNull();
        result.DetailTemplated.Parameters.ShouldBeNull();
    }

    [Fact]
    public void WithDetailTemplated_TemplateIdOnly_BuildsNullParameters()
    {
        // Act
        var result = Sut.Validation(ErrorUri.None, "Test title")
            .WithDetailTemplated("message-id")
            .Build();

        // Assert
        result.DetailTemplated.ShouldNotBeNull();
        result.DetailTemplated.Parameters.ShouldBeNull();
    }
    [Fact]
    public void WithDetailTemplated_DuplicateName_ThrowsArgumentException()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithDetailTemplated("message-id", ("min", 3), ("min", 4)));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
    }

    [Fact]
    public void WithDetailTemplated_BlankTemplateId_ThrowsArgumentException()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithDetailTemplated(" "));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
    }

    #endregion

    #region AddErrorDetail

#if PENDING_393 // Waits for the ErrorDetails and Metadata items (#393).
    [Fact]
    public void AddErrorDetail_TemplateIdWithoutParameters_BuildsDetailWithNullParameters()
    {
        // Act
        var result = Sut.Validation(ErrorUri.None, "Test title")
            .AddErrorDetail("#/email", "The email is required.", "errors.email.required")
            .Build();

        // Assert
        result.ErrorDetails[0].DetailTemplated.ShouldNotBeNull();
        result.ErrorDetails[0].DetailTemplated!.Parameters.ShouldBeNull();
    }

    [Fact]
    public void AddErrorDetail_SeveralDetails_KeepsTheirOrder()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        foreach (var field in new[] { "name", "email", "age" })
            sut.AddErrorDetail($"#/{field}", $"The {field} is invalid.");

        var result = sut.Build();

        // Assert
        result.ErrorDetails.Count.ShouldBe(3);
        result.ErrorDetails[0].PropertyPointer.ShouldBe("#/name");
        result.ErrorDetails[1].PropertyPointer.ShouldBe("#/email");
        result.ErrorDetails[2].PropertyPointer.ShouldBe("#/age");
    }

    [Fact]
    public void AddErrorDetail_ErrorDetailInstance_AddsSameInstance()
    {
        // Arrange
        var detail = new ErrorDetail("#/name", "The name is required.");

        // Act
        var result = Sut.Validation(ErrorUri.None, "Test title").AddErrorDetail(detail).Build();

        // Assert
        var errorDetail = result.ErrorDetails.ShouldHaveSingleItem();
        errorDetail.ShouldBeSameAs(detail);
    }

    [Fact]
    public void AddErrorDetail_MessageIdAndParameters_BuildsTemplatedDetail()
    {
        // Act
        var result = Sut.Validation(ErrorUri.None, "Test title")
            .AddErrorDetail("#/name", "Too short.", "errors.name.length", ("min", 3), ("max", null))
            .Build();

        // Assert
        var detail = result.ErrorDetails.ShouldHaveSingleItem();
        detail.PropertyPointer.ShouldBe("#/name");
        detail.Detail.ShouldBe("Too short.");
        detail.DetailTemplated.ShouldNotBeNull();
        detail.DetailTemplated.TemplateId.ShouldBe("errors.name.length");
        detail.DetailTemplated.Parameters.ShouldNotBeNull();
        detail.DetailTemplated.Parameters["min"].ShouldBe(3);
        detail.DetailTemplated.Parameters["max"].ShouldBeNull();
    }

    [Fact]
    public void AddErrorDetail_ParametersWithoutTemplateId_ThrowsArgumentExceptionAndAddsNothing()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.AddErrorDetail("#/name", "Too short.", null, ("min", 3)));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("detailParameters");
        sut.Build().ErrorDetails.ShouldBeEmpty();
    }

    [Fact]
    public void AddErrorDetail_NoTemplateIdAndNoParameters_AddsDetailWithoutTemplate()
    {
        // Act
        var result = Sut.Validation(ErrorUri.None, "Test title")
            .AddErrorDetail("#/name", "Too short.")
            .Build();

        // Assert
        var errorDetail = result.ErrorDetails.ShouldHaveSingleItem();
        errorDetail.DetailTemplated.ShouldBeNull();
    }

    [Fact]
    public void AddErrorDetail_RepeatedName_ThrowsArgumentExceptionWithClearMessage()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.AddErrorDetail("#/name", "Too short.", "errors.length",
            ("min", 3), ("min", 4)));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        exception.Message.ShouldContain("‘min’ is repeated");
        argumentException.ParamName.ShouldBe("detailParameters");
    }

    [Fact]
    public void AddErrorDetail_NullErrorDetail_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.AddErrorDetail(null!));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
    }

    [Fact]
    public void AddErrorDetail_NullDetailText_ThrowsArgumentNullExceptionAndAddsNothing()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.AddErrorDetail("#/name", null!));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
        var argumentNullException = exception as ArgumentNullException;
        argumentNullException.ShouldNotBeNull();
        argumentNullException.ParamName.ShouldBe("detail");
        sut.Build().ErrorDetails.ShouldBeEmpty();
    }

    [Fact]
    public void AddErrorDetail_InvalidPropertyPointer_ThrowsArgumentExceptionAndAddsNothing()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.AddErrorDetail("Email", "The email address is required."));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("propertyPointer");
        sut.Build().ErrorDetails.ShouldBeEmpty();
    }
#endif

    #endregion

    #region WithoutErrorDetails

#if PENDING_393 // Waits for the ErrorDetails and Metadata items (#393).
    [Fact]
    public void WithoutErrorDetails_BuiltAndPendingDetails_RemovesAllDetails()
    {
        // Arrange
        var error = Error.Validation(ErrorUri.None, "Test title")
            .WithErrorDetail("#/first", "First detail");

        // Act
        var result = error.ToBuilder()
            .AddErrorDetail("#/second", "Second detail")
            .WithoutErrorDetails()
            .Build();

        // Assert
        result.ErrorDetails.ShouldBeEmpty();
    }

    [Fact]
    public void WithoutErrorDetails_ThenAddErrorDetail_KeepsOnlyNewDetails()
    {
        // Act
        var result = Sut.Validation(ErrorUri.None, "Test title")
            .AddErrorDetail("#/first", "First detail")
            .WithoutErrorDetails()
            .AddErrorDetail("#/second", "Second detail")
            .Build();

        // Assert
        var errorDetail = result.ErrorDetails.ShouldHaveSingleItem();
        errorDetail.PropertyPointer.ShouldBe("#/second");
    }

    [Fact]
    public void WithoutErrorDetails_AfterBuild_LeavesBuiltErrorUnchanged()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title")
            .AddErrorDetail("#/first", "First detail");
        var built = sut.Build();

        // Act
        var result = sut.WithoutErrorDetails().Build();

        // Assert
        result.ErrorDetails.ShouldBeEmpty();
        built.ErrorDetails.Count.ShouldBe(1);
    }

    [Fact]
    public void WithoutErrorDetails_ToBuilderOfErrorWithDetails_LeavesSourceErrorUnchanged()
    {
        // Arrange
        var error = Error.Validation(ErrorUri.None, "Test title")
            .WithErrorDetail("#/first", "First detail");

        // Act
        var result = error.ToBuilder()
            .WithoutErrorDetails()
            .Build();

        // Assert
        result.ErrorDetails.ShouldBeEmpty();
        error.ErrorDetails.Count.ShouldBe(1);
    }
#endif

    #endregion

    #region metadata

#if PENDING_393 // Waits for the ErrorDetails and Metadata items (#393).
    [Fact]
    public void WithMetadata_NewAndRepeatedKeys_AddsAndReplacesValues()
    {
        // Act
        var result = Sut.LimitExceeded(ErrorUri.None, "Test title")
            .WithMetadata("limit", 100)
            .WithMetadata("remaining", 5)
            .WithMetadata("remaining", 0)
            .WithMetadata("traceId", null)
            .Build();

        // Assert
        result.Metadata.Count.ShouldBe(3);
        result.Metadata["limit"].ShouldBe(100);
        result.Metadata["remaining"].ShouldBe(0);
        result.Metadata["traceId"].ShouldBeNull();
    }

    [Fact]
    public void WithMetadata_Sequence_AddsAndReplacesEntries()
    {
        // Act
        var result = Sut.LimitExceeded(ErrorUri.None, "Test title")
            .WithMetadata("limit", 100)
            .WithMetadata(new Dictionary<string, object?> { ["limit"] = 200, ["policy"] = "monthly" })
            .Build();

        // Assert
        result.Metadata.Count.ShouldBe(2);
        result.Metadata["limit"].ShouldBe(200);
        result.Metadata["policy"].ShouldBe("monthly");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("type")]
    [InlineData("Title")]
    public void WithMetadata_InvalidKey_ThrowsArgumentException(string key)
    {
        // Arrange
        var sut = Sut.LimitExceeded(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithMetadata(key, 1));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
    }

    [Fact]
    public void WithMetadata_NullKey_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = Sut.LimitExceeded(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithMetadata(null!, 1));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
    }

    [Fact]
    public void WithMetadata_NullSequence_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = Sut.LimitExceeded(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithMetadata((IEnumerable<KeyValuePair<string, object?>>)null!));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
    }

    [Fact]
    public void WithMetadata_SequenceWithInvalidKey_ThrowsAndAppliesNoEntry()
    {
        // Arrange
        var sut = Sut.LimitExceeded(ErrorUri.None, "Test title").WithMetadata("limit", 100);

        // Act
        var exception = Record.Exception(() => sut.WithMetadata([
            new KeyValuePair<string, object?>("limit", 200),
            new KeyValuePair<string, object?>("policy", "monthly"),
            new KeyValuePair<string, object?>("status", 429)
        ]));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var result = sut.Build();
        result.Metadata.Count.ShouldBe(1);
        result.Metadata["limit"].ShouldBe(100);
    }

    [Fact]
    public void WithMetadata_Tuples_AddsAndReplacesEntries()
    {
        // Act
        var result = Sut.LimitExceeded(ErrorUri.None, "Test title")
            .WithMetadata("limit", 100)
            .WithMetadata(("limit", 200), ("remaining", 0), ("traceId", null))
            .Build();

        // Assert
        result.Metadata.Count.ShouldBe(3);
        result.Metadata["limit"].ShouldBe(200);
        result.Metadata["remaining"].ShouldBe(0);
        result.Metadata["traceId"].ShouldBeNull();
    }

    [Fact]
    public void WithMetadata_TuplesWithRepeatedKey_TakesLastValue()
    {
        // Act
        var result = Sut.LimitExceeded(ErrorUri.None, "Test title")
            .WithMetadata(("limit", 100), ("limit", 200))
            .Build();

        // Assert
        var entry = result.Metadata.ShouldHaveSingleItem();
        entry.Value.ShouldBe(200);
    }

    [Fact]
    public void WithMetadata_TuplesWithInvalidKey_ThrowsAndAppliesNoEntry()
    {
        // Arrange
        var sut = Sut.LimitExceeded(ErrorUri.None, "Test title").WithMetadata("limit", 100);

        // Act
        var exception = Record.Exception(() => sut.WithMetadata(("limit", 200), ("policy", "monthly"), ("status", 429)));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var result = sut.Build();
        result.Metadata.Count.ShouldBe(1);
        result.Metadata["limit"].ShouldBe(100);
    }

    [Fact]
    public void WithMetadata_TuplesWithNullKey_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = Sut.LimitExceeded(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithMetadata((null!, 1)));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
    }

    [Fact]
    public void WithMetadata_EmptyCollectionExpression_LeavesMetadataUnchanged()
    {
        // Arrange
        var sut = Sut.LimitExceeded(ErrorUri.None, "Test title").WithMetadata("limit", 100);

        // Act
        var result = sut.WithMetadata([]).Build();

        // Assert
        var entry = result.Metadata.ShouldHaveSingleItem();
        entry.Key.ShouldBe("limit");
    }

    [Fact]
    public void WithMetadataTuples_NoEntries_LeavesMetadataUnchanged()
    {
        // Arrange
        var sut = Sut.LimitExceeded(ErrorUri.None, "Test title").WithMetadata("limit", 100);

        // Act
        var result = sut.WithMetadata().Build();

        // Assert
        var entry = result.Metadata.ShouldHaveSingleItem();
        entry.Key.ShouldBe("limit");
    }

    [Fact]
    public void WithoutMetadata_ExistingAndAbsentKeys_RemovesOnlyExistingEntry()
    {
        // Act
        var result = Sut.LimitExceeded(ErrorUri.None, "Test title")
            .WithMetadata("limit", 100)
            .WithMetadata("remaining", 0)
            .WithoutMetadata("limit")
            .WithoutMetadata("missing")
            .Build();

        // Assert
        result.Metadata.Count.ShouldBe(1);
        result.Metadata.ShouldContainKey("remaining");
    }

    [Fact]
    public void WithoutMetadata_NullKey_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = Sut.LimitExceeded(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithoutMetadata(null!));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>();
        var argumentNullException = exception as ArgumentNullException;
        argumentNullException.ShouldNotBeNull();
        argumentNullException.ParamName.ShouldBe("key");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" limit ")]
    [InlineData("type")]
    public void WithoutMetadata_KeyThatCannotBeStored_RemovesNothing(string key)
    {
        // Arrange
        var sut = Sut.LimitExceeded(ErrorUri.None, "Test title").WithMetadata("limit", 100);

        // Act
        var result = sut.WithoutMetadata(key).Build();

        // Assert
        result.Metadata.Count.ShouldBe(1);
        result.Metadata.ShouldContainKey("limit");
    }

    [Fact]
    public void WithoutMetadata_NoKey_RemovesAllEntries()
    {
        // Act
        var result = Sut.LimitExceeded(ErrorUri.None, "Test title")
            .WithMetadata("limit", 100)
            .WithMetadata("remaining", 0)
            .WithoutMetadata()
            .Build();

        // Assert
        result.Metadata.ShouldBeEmpty();
    }

    [Fact]
    public void WithoutMetadata_NoKeyThenWithMetadata_KeepsOnlyNewEntries()
    {
        // Act
        var result = Sut.LimitExceeded(ErrorUri.None, "Test title")
            .WithMetadata("limit", 100)
            .WithoutMetadata()
            .WithMetadata("policy", "monthly")
            .Build();

        // Assert
        result.Metadata.Count.ShouldBe(1);
        result.Metadata["policy"].ShouldBe("monthly");
    }
#endif

    #endregion

    #region Build

#if PENDING_393 // Waits for the ErrorDetails and Metadata items (#393).
    [Fact]
    public void Build_LaterChangesToBuilder_DoNotAffectBuiltError()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title")
            .AddErrorDetail("#/first", "First detail")
            .WithMetadata("limit", 100);

        var built = sut.Build();

        // Act
        sut.WithTitle("Changed title")
            .AddErrorDetail("#/second", "Second detail")
            .WithMetadata("limit", 200)
            .WithMetadata("remaining", 0);

        // Assert
        built.Title.ShouldBe("Test title");
        built.ErrorDetails.Count.ShouldBe(1);
        built.Metadata.Count.ShouldBe(1);
        built.Metadata["limit"].ShouldBe(100);
    }

    [Fact]
    public void Build_CalledAgainAfterChanges_ReturnsErrorWithAllChanges()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title").AddErrorDetail("#/first", "First detail");
        var first = sut.Build();

        // Act
        var second = sut.AddErrorDetail("#/second", "Second detail").Build();

        // Assert
        first.ErrorDetails.Count.ShouldBe(1);
        second.ErrorDetails.Count.ShouldBe(2);
        second.ErrorDetails[0].PropertyPointer.ShouldBe("#/first");
        second.ErrorDetails[1].PropertyPointer.ShouldBe("#/second");
    }

    [Fact]
    public void Build_CalledTwiceWithoutChanges_ReturnsEqualErrorsSharingCollections()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title")
            .AddErrorDetail("#/first", "First detail")
            .WithMetadata("limit", 100);

        // Act
        var first = sut.Build();
        var second = sut.Build();

        // Assert
        second.ShouldBe(first);
        second.ShouldNotBeSameAs(first);
        second.ErrorDetails.ShouldBeSameAs(first.ErrorDetails);
        second.Metadata.ShouldBeSameAs(first.Metadata);
    }

    [Fact]
    public void Build_ToBuilderWithoutChanges_ReusesSourceCollections()
    {
        // Arrange
        var error = Error.Validation(ErrorUri.None, "Test title")
            .WithErrorDetail("#/first", "First detail")
            .WithMetadata("limit", 100);

        // Act
        var result = error.ToBuilder().WithDetail("Changed detail").Build();

        // Assert
        result.ErrorDetails.ShouldBeSameAs(error.ErrorDetails);
        result.Metadata.ShouldBeSameAs(error.Metadata);
    }

    [Fact]
    public void Build_ToBuilderAndChanges_LeavesSourceErrorUnchanged()
    {
        // Arrange
        var error = Error.Validation(ErrorUri.None, "Test title")
            .WithErrorDetail("#/first", "First detail")
            .WithMetadata("limit", 100);

        // Act
        var result = error.ToBuilder()
            .AddErrorDetail("#/second", "Second detail")
            .WithoutMetadata("limit")
            .Build();

        // Assert
        result.ErrorDetails.Count.ShouldBe(2);
        result.Metadata.ShouldBeEmpty();
        error.ErrorDetails.Count.ShouldBe(1);
        error.Metadata.Count.ShouldBe(1);
    }

    [Fact]
    public void Build_ToBuilderOfFullError_ReturnsEqualError()
    {
        // Arrange
        var error = Error.Conflict(ErrorUri.Tag("tag:test.com,2024:Test"), "Test title", "Test description.",
                ErrorUri.Locator("http://test.com/instance/1013"), new TemplatedMessage("message-id", ("key", "value")))
            .WithErrorDetail("#/property", "Detail", "errors.property", ("min", 3))
            .WithMetadata("retryAfter", 30);

        // Act
        var result = error.ToBuilder().Build();

        // Assert
        result.ShouldBe(error);
        result.GetHashCode().ShouldBe(error.GetHashCode());
    }
#endif

    #endregion

    #region empty texts and padded names

    // See issue #203.

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\n")]
    public void WithDetail_EmptyOrWhitespaceText_ThrowsArgumentExceptionAndKeepsDetail(string detail)
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title").WithDetail("Previous detail.");

        // Act
        var exception = Record.Exception(() => sut.WithDetail(detail));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("detail");
        sut.Build().Detail.ShouldBe("Previous detail.");
    }

    [Fact]
    public void WithDetail_EmptyText_MessageSaysToPassNull()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithDetail(""));

        // Assert
        exception.ShouldNotBeNull();
        exception.Message.ShouldContain("pass null");
    }

    [Fact]
    public void WithDetail_Null_ClearsDetail()
    {
        // Act
        var result = Sut.Validation(ErrorUri.None, "Test title").WithDetail("Detail.").WithDetail(null).Build();

        // Assert
        result.Detail.ShouldBeNull();
    }

    [Fact]
    public void WithDetail_TextWithSurroundingWhiteSpace_StoresItUnchanged()
    {
        // Act
        var result = Sut.Validation(ErrorUri.None, "Test title").WithDetail(" Too short. ").Build();

        // Assert
        result.Detail.ShouldBe(" Too short. ");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" min")]
    [InlineData("min ")]
    [InlineData("\tmin")]
    public void WithDetailTemplated_EmptyOrPaddedParameterName_ThrowsArgumentException(string name)
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithDetailTemplated("errors.length", (name, 3)));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("parameters");
    }

    [Theory]
    [InlineData(" errors.length")]
    [InlineData("errors.length ")]
    [InlineData("\terrors.length")]
    public void WithDetailTemplated_PaddedTemplateId_ThrowsArgumentException(string templateId)
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithDetailTemplated(templateId));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("templateId");
    }

#if PENDING_393 // Waits for the ErrorDetails and Metadata items (#393).
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\n")]
    public void AddErrorDetail_EmptyOrWhitespaceDetailText_ThrowsArgumentExceptionAndAddsNothing(string detail)
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.AddErrorDetail("/name", detail));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("detail");
        sut.Build().ErrorDetails.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" min")]
    [InlineData("min ")]
    [InlineData("\tmin")]
    public void AddErrorDetail_EmptyOrPaddedParameterName_ThrowsArgumentExceptionAndAddsNothing(string name)
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.AddErrorDetail("/name", "Too short.", "errors.length", (name, 3)));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("detailParameters");
        sut.Build().ErrorDetails.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(" errors.length")]
    [InlineData("errors.length ")]
    [InlineData("\terrors.length")]
    public void AddErrorDetail_PaddedTemplateId_ThrowsArgumentExceptionAndAddsNothing(string templateId)
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.AddErrorDetail("/name", "Too short.", templateId));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("detailTemplateId");
        sut.Build().ErrorDetails.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(" type")]
    [InlineData("type ")]
    [InlineData("\tlimit")]
    [InlineData(" limit ")]
    public void WithMetadata_PaddedKey_ThrowsArgumentExceptionAndKeepsMetadata(string key)
    {
        // Arrange
        var sut = Sut.LimitExceeded(ErrorUri.None, "Test title").WithMetadata("limit", 100);

        // Act
        var exception = Record.Exception(() => sut.WithMetadata(key, 1));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("key");
        sut.Build().Metadata.Keys.ShouldBe(["limit"]);
    }

    [Fact]
    public void WithMetadata_SequenceWithPaddedKey_ThrowsArgumentExceptionAndAddsNothing()
    {
        // Arrange
        var sut = Sut.LimitExceeded(ErrorUri.None, "Test title").WithMetadata("limit", 100);

        // Act
        var exception = Record.Exception(()
            => sut.WithMetadata([new KeyValuePair<string, object?>("remaining", 0), new KeyValuePair<string, object?>("type ", 1)]));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        sut.Build().Metadata.Keys.ShouldBe(["limit"]);
    }

    [Fact]
    public void WithMetadata_TuplesWithPaddedKey_ThrowsArgumentExceptionAndAddsNothing()
    {
        // Arrange
        var sut = Sut.LimitExceeded(ErrorUri.None, "Test title").WithMetadata("limit", 100);

        // Act
        var exception = Record.Exception(() => sut.WithMetadata(("remaining", 0), (" type", 1)));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        sut.Build().Metadata.Keys.ShouldBe(["limit"]);
    }
#endif

    #endregion
}
