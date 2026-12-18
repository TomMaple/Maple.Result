// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Tests.Unit.TestingInfrastructure.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Sut = Maple.Results.Error;

namespace Maple.Results.Tests.Unit.ErrorTests;

public class ErrorUnitTests
{
    #region consts

    /// <summary>
    ///     A type <i>URI</i> and an instance <i>URI</i> of each kind, and an error without an instance <i>URI</i>.
    /// </summary>
    public static readonly TheoryData<ErrorUri, ErrorUri?> TypeAndInstanceUris = new()
    {
        { ErrorUri.Tag("tag:test.com,2024:Test"), ErrorUri.Locator("http://test.com/instance/1013") },
        { ErrorUri.Urn("urn:example:errors:out-of-credit"), ErrorUri.Relative("/account/12345/msgs/abc") },
        { ErrorUri.Locator("https://example.com/probs/out-of-credit"), ErrorUri.Other("mailto:support@example.com") },
        { ErrorUri.Relative("/errors/out-of-credit"), ErrorUri.Urn("urn:uuid:6e8bc430-9c3a-11d9-9669-0800200c9a66") },
        { ErrorUri.None, null },
    };

    #endregion

    #region construction checks

    [Fact]
    public void Validation_DefaultErrorUri_ReturnsErrorWithAboutBlankTypeUri()
    {
        // Arrange
        const string ExpectedTypeUri = "about:blank";

        // Act
        var sut = Sut.Validation(default, "Test title");

        // Assert
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void Validation_UrnTypeUri_ReturnsErrorWithUrnTypeUri()
    {
        // Act
        var sut = Sut.Validation(ErrorUri.Urn("urn:example:errors:out-of-credit"), "Test title");

        // Assert
        sut.TypeUri.ShouldBe(ErrorUri.Urn("urn:example:errors:out-of-credit"));
    }

    [Fact]
    public void Validation_RelativeInstanceUri_ReturnsErrorWithRelativeInstanceUri()
    {
        // Act
        var sut = Sut.Validation(ErrorUri.None, "Test title", instanceUri: ErrorUri.Relative("/account/12345/msgs/abc"));

        // Assert
        sut.InstanceUri.ShouldBe(ErrorUri.Relative("/account/12345/msgs/abc"));
    }

    [Fact]
    public void Validation_NoneInstanceUri_ThrowsArgumentException()
    {
        // Act
        var exception = Record.Exception(() => Sut.Validation(ErrorUri.None, "Test title", instanceUri: ErrorUri.None));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        exception.Message.ShouldContain("must not be ‘about:blank’");
        argumentException.ParamName.ShouldBe("instanceUri");
    }

    [Fact]
    public void Validation_DefaultInstanceUri_ThrowsArgumentException()
    {
        // Act
        var exception = Record.Exception(() => Sut.Validation(ErrorUri.None, "Test title", instanceUri: default(ErrorUri)));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("instanceUri");
    }

    [Fact]
    public void Validation_NullTitle_ThrowsArgumentNullException()
    {
        // Act
        var exception = Record.Exception(() => Sut.Validation(ErrorUri.None, null!));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Validation_BlankTitle_ThrowsArgumentException(string title)
    {
        // Act
        var exception = Record.Exception(() => Sut.Validation(ErrorUri.None, title));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
    }

    [Fact]
    public void Validation_TemplatedMessage_ReturnsErrorWithThatMessage()
    {
        // Arrange
        var detailTemplated = new TemplatedMessage("errors.length", ("min", 3), ("name", null));

        // Act
        var sut = Sut.Validation(ErrorUri.None, "Test title", detailTemplated: detailTemplated);

        // Assert
        sut.DetailTemplated.ShouldBeSameAs(detailTemplated);
    }

    [Fact]
    public void Validation_NullTemplatedMessage_ReturnsErrorWithoutTemplate()
    {
        // Act
        var sut = Sut.Validation(ErrorUri.None, "Test title", "Test description.", detailTemplated: null);

        // Assert
        sut.Detail.ShouldBe("Test description.");
        sut.DetailTemplated.ShouldBeNull();
    }

    #endregion

    #region WithErrorDetail

    [Fact]
    public void WithErrorDetail_TemplateIdWithoutParameters_AddsDetailWithNullParameters()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var result = sut.WithErrorDetail("#/email", "The email is required.", "errors.email.required");

        // Assert
        result.ErrorDetails[0].DetailTemplated.ShouldNotBeNull();
        result.ErrorDetails[0].DetailTemplated!.Parameters.ShouldBeNull();
    }

    [Fact]
    public void WithErrorDetail_DetailTextOnly_ReturnsCopyWithDetail()
    {
        // Arrange
        const int ExpectedErrorDetailsCount = 1;
        const string ExpectedErrorDetail1Detail = "Property 1 test detail";

        var sut = Sut.Timeout(ErrorUri.Tag("tag:test.com,2024:Test"), "Test title");

        // Act
        var result = sut.WithErrorDetail(null, "Property 1 test detail");

        // Assert
        result.ShouldNotBeNull();
        result.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        result.ErrorDetails[0].PropertyPointer.ShouldBeNull();
        result.ErrorDetails[0].Detail.ShouldBe(ExpectedErrorDetail1Detail);
        result.ErrorDetails[0].DetailTemplated.ShouldBeNull();
    }

    [Fact]
    public void WithErrorDetail_AllDetails_ReturnsCopyWithDetail()
    {
        // Arrange
        const int ExpectedErrorDetailsCount = 1;
        const string ExpectedErrorDetail1PropertyPointer = "#/property1";
        const string ExpectedErrorDetail1Detail = "Property 1 test detail";
        const string ExpectedErrorDetail1DetailTemplateId = "message-property-id";
        const int ExpectedErrorDetail1DetailParametersCount = 2;
        const string ExpectedErrorDetail1DetailParam1Key = "pk1";
        const string ExpectedErrorDetail1DetailParam1Value = "pv1";
        const string ExpectedErrorDetail1DetailParam2Key = "pk2";
        const string ExpectedErrorDetail1DetailParam2Value = "pv2";

        var sut = Sut.Timeout(ErrorUri.Tag("tag:test.com,2024:Test"), "Test title");

        // Act
        var result = sut.WithErrorDetail("#/property1", "Property 1 test detail", "message-property-id",
            ("pk1", "pv1"), ("pk2", "pv2"));

        // Assert
        result.ShouldNotBeNull();
        result.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        result.ErrorDetails[0].PropertyPointer.ShouldBe(ExpectedErrorDetail1PropertyPointer);
        result.ErrorDetails[0].Detail.ShouldBe(ExpectedErrorDetail1Detail);
        result.ErrorDetails[0].DetailTemplated.ShouldNotBeNull();
        result.ErrorDetails[0].DetailTemplated!.TemplateId.ShouldBe(ExpectedErrorDetail1DetailTemplateId);
        result.ErrorDetails[0].DetailTemplated!.Parameters.ShouldNotBeNull();
        result.ErrorDetails[0].DetailTemplated!.Parameters!.Count.ShouldBe(ExpectedErrorDetail1DetailParametersCount);
        result.ErrorDetails[0].DetailTemplated!.Parameters![ExpectedErrorDetail1DetailParam1Key].ShouldBe(ExpectedErrorDetail1DetailParam1Value);
        result.ErrorDetails[0].DetailTemplated!.Parameters![ExpectedErrorDetail1DetailParam2Key].ShouldBe(ExpectedErrorDetail1DetailParam2Value);
    }

    [Fact]
    public void WithErrorDetail_ErrorDetailInstance_AppendsItAfterExistingDetails()
    {
        // Arrange
        var detail = new ErrorDetail("#/second", "Second detail");
        var sut = Sut.Validation(ErrorUri.None, "Test title").WithErrorDetail("#/first", "First detail");

        // Act
        var result = sut.WithErrorDetail(detail);

        // Assert
        result.ErrorDetails.Count.ShouldBe(2);
        result.ErrorDetails[0].PropertyPointer.ShouldBe("#/first");
        result.ErrorDetails[1].ShouldBeSameAs(detail);
    }

    [Fact]
    public void WithErrorDetail_Always_LeavesOriginalUnchanged()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title").WithErrorDetail("#/first", "First detail");

        // Act
        var result = sut.WithErrorDetail("#/second", "Second detail");

        // Assert
        result.ShouldNotBeSameAs(sut);
        sut.ErrorDetails.Count.ShouldBe(1);
        result.ErrorDetails.Count.ShouldBe(2);
        result.Title.ShouldBe(sut.Title);
        result.Category.ShouldBe(sut.Category);
    }

    [Fact]
    public void WithErrorDetail_NullErrorDetail_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithErrorDetail(null!));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
    }

    [Fact]
    public void WithErrorDetail_ParametersWithoutTemplateId_ThrowsArgumentException()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithErrorDetail("#/name", "Too short.", null, ("min", 3)));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("detailParameters");
    }
    [Fact]
    public void WithErrorDetail_NullDetailText_ThrowsArgumentNullException()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithErrorDetail("#/property", null!));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
        var argumentNullException = exception as ArgumentNullException;
        argumentNullException.ShouldNotBeNull();
        argumentNullException.ParamName.ShouldBe("detail");
    }

    [Fact]
    public void WithErrorDetail_InvalidPropertyPointer_ThrowsArgumentExceptionAndKeepsError()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithErrorDetail("Items[0].Name", "The name is too short."));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("propertyPointer");
        sut.ErrorDetails.ShouldBeEmpty();
    }

    [Fact]
    public void ErrorDetails_CastToMutableList_CannotBeModified()
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title").WithErrorDetail("#/property", "Detail");

        // Act
        var exception = Record.Exception(() => ((IList<ErrorDetail>)sut.ErrorDetails).Add(new ErrorDetail(null, "x")));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<NotSupportedException>();
        sut.ErrorDetails.Count.ShouldBe(1);
    }

    #endregion

    #region WithoutErrorDetails

    [Fact]
    public void WithoutErrorDetails_SomeDetails_ReturnsCopyWithoutDetailsAndLeavesOriginalUntouched()
    {
        // Arrange
        var original = Sut.Validation(ErrorUri.None, "Test title")
            .WithErrorDetail("#/first", "First detail")
            .WithErrorDetail("#/second", "Second detail");

        // Act
        var result = original.WithoutErrorDetails();

        // Assert
        result.ErrorDetails.ShouldBeEmpty();
        original.ErrorDetails.Count.ShouldBe(2);
    }

    [Fact]
    public void WithoutErrorDetails_SomeDetails_KeepsTheOtherMembers()
    {
        // Arrange
        var typeUri = ErrorUri.Tag("tag:test.com,2024:Test");
        var instanceUri = ErrorUri.Locator("http://test.com/instance/1013");
        var detailTemplated = new TemplatedMessage("message-id", ("key", "value"));
        var expected = Sut.Validation(typeUri, "Test title", "Test description.", instanceUri, detailTemplated)
            .WithMetadata("traceId", "abc");
        var original = expected.WithErrorDetail("#/property", "Detail");

        // Act
        var result = original.WithoutErrorDetails();

        // Assert
        result.ShouldBe(expected);
    }

    [Fact]
    public void WithoutErrorDetails_NoDetails_ReturnsEqualCopy()
    {
        // Arrange
        var original = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var result = original.WithoutErrorDetails();

        // Assert
        result.ShouldBe(original);
        result.ErrorDetails.ShouldBeEmpty();
    }

    #endregion

    #region ToBuilder

    [Fact]
    public void ToBuilder_BuildWithoutChanges_ReturnsEqualError()
    {
        // Arrange
        var sut = Sut.Conflict(ErrorUri.Tag("tag:test.com,2024:Test"), "Test title", "Test description.",
                ErrorUri.Locator("http://test.com/instance/1013"), new TemplatedMessage("message-id", ("key", "value")))
            .WithErrorDetail("#/property", "Detail")
            .WithMetadata("retryAfter", 30);

        // Act
        var result = sut.ToBuilder().Build();

        // Assert
        result.ShouldBe(sut);
        result.ShouldNotBeSameAs(sut);
    }

    [Fact]
    public void ToBuilder_ChangedTitle_ReturnsCopyAndLeavesOriginalUnchanged()
    {
        // Arrange
        var sut = Sut.Conflict(ErrorUri.None, "Original title").WithErrorDetail("#/property", "Detail");

        // Act
        var result = sut.ToBuilder().WithTitle("Changed title").Build();

        // Assert
        result.Title.ShouldBe("Changed title");
        result.ErrorDetails.ShouldBe(sut.ErrorDetails);
        sut.Title.ShouldBe("Original title");
    }

    #endregion

    #region deserialization is not supported

    [Fact]
    public void Deserialize_MicrosoftSerializer_ThrowsNotSupportedException()
    {
        // Arrange
        var json = SerializationHelper.SerializeWithMicrosoft(Sut.NotFound(ErrorUri.None, "Test title"));

        // Act
        var exception = Record.Exception(() => System.Text.Json.JsonSerializer.Deserialize<Sut>(json));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<NotSupportedException>();
    }

    [Fact]
    public void Deserialize_NewtonsoftSerializer_ThrowsJsonSerializationException()
    {
        // Arrange
        var json = SerializationHelper.SerializeWithNewtonsoft(Sut.NotFound(ErrorUri.None, "Test title"));

        // Act
        var exception = Record.Exception(() => Newtonsoft.Json.JsonConvert.DeserializeObject<Sut>(json));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<Newtonsoft.Json.JsonSerializationException>();
    }

    #endregion

    #region ToString

    [Fact]
    public void ToString_DetailsAndMetadata_WritesTheirContent()
    {
        // Arrange
        const string Expected = "Error { Category = Validation, TypeUri = https://example.org/e, Title = Bad, Detail = , "
            + "DetailTemplated = TemplatedMessage { TemplateId = t, Parameters = { a = 1 } }, InstanceUri = , "
            + "ErrorDetails = [ ErrorDetail { PropertyPointer = /x, Detail = bad x, DetailTemplated =  } ], "
            + "Metadata = { n =  } }";

        var sut = Sut.Validation(ErrorUri.Locator("https://example.org/e"), "Bad", detailTemplated: new TemplatedMessage("t", ("a", 1)))
            .WithErrorDetail("/x", "bad x")
            .WithMetadata("n", null);

        // Act
        var result = sut.ToString();

        // Assert
        result.ShouldBe(Expected);
    }

    [Fact]
    public void ToString_NoDetailsOrMetadata_WritesEmptyCollections()
    {
        // Arrange
        const string Expected = "Error { Category = NotFound, TypeUri = about:blank, Title = Missing, Detail = , "
            + "DetailTemplated = , InstanceUri = , ErrorDetails = [], Metadata = {} }";

        var sut = Sut.NotFound(ErrorUri.None, "Missing");

        // Act
        var result = sut.ToString();

        // Assert
        result.ShouldBe(Expected);
    }

    [Fact]
    public void ToString_TypeAndInstanceUri_WritesTheirValues()
    {
        // Arrange
        const string Expected = "Error { Category = NotFound, TypeUri = tag:test.com,2024:Test, Title = Missing, Detail = , "
            + "DetailTemplated = , InstanceUri = /account/12345/msgs/abc, ErrorDetails = [], Metadata = {} }";

        var sut = Sut.NotFound(ErrorUri.Tag("tag:test.com,2024:Test"), "Missing",
            instanceUri: ErrorUri.Relative("/account/12345/msgs/abc"));

        // Act
        var result = sut.ToString();

        // Assert
        result.ShouldBe(Expected);
    }

    #endregion

    #region TypeUri and InstanceUri

    [Theory]
    [InlineData(nameof(Sut.TypeUri), typeof(ErrorUri))]
    [InlineData(nameof(Sut.InstanceUri), typeof(ErrorUri?))]
    public void UriProperty_Always_IsAnErrorUri(string propertyName, Type expectedType)
    {
        // Act
        var property = typeof(Sut).GetProperty(propertyName);

        // Assert
        property.ShouldNotBeNull();
        property.PropertyType.ShouldBe(expectedType);
    }

    [Theory]
    [MemberData(nameof(TypeAndInstanceUris))]
    public void Factory_TypeAndInstanceUri_KeepsTheErrorUris(ErrorUri typeUri, ErrorUri? instanceUri)
    {
        // Act
        var sut = Sut.Conflict(typeUri, "Test title", instanceUri: instanceUri);

        // Assert
        sut.TypeUri.ShouldBe(typeUri);
        sut.InstanceUri.ShouldBe(instanceUri);
    }

    [Theory]
    [MemberData(nameof(TypeAndInstanceUris))]
    public void ToBuilder_BuildWithoutChanges_KeepsTheErrorUris(ErrorUri typeUri, ErrorUri? instanceUri)
    {
        // Arrange
        var sut = Sut.Conflict(typeUri, "Test title", instanceUri: instanceUri);

        // Act
        var result = sut.ToBuilder().Build();

        // Assert
        result.TypeUri.ShouldBe(typeUri);
        result.InstanceUri.ShouldBe(instanceUri);
    }

    [Theory]
    [InlineData(nameof(Sut.WithErrorDetail))]
    [InlineData(nameof(Sut.WithMetadata))]
    [InlineData(nameof(Sut.WithoutMetadata))]
    public void Copy_AnyChange_KeepsTheErrorUris(string copyMethod)
    {
        // Arrange
        var typeUri = ErrorUri.Tag("tag:test.com,2024:Test");
        var instanceUri = ErrorUri.Locator("http://test.com/instance/1013");
        var sut = Sut.Conflict(typeUri, "Test title", instanceUri: instanceUri).WithMetadata("key", "value");

        // Act
        var result = copyMethod switch
        {
            nameof(Sut.WithErrorDetail) => sut.WithErrorDetail("#/property", "Detail"),
            nameof(Sut.WithMetadata) => sut.WithMetadata("retryAfter", 30),
            _ => sut.WithoutMetadata()
        };

        // Assert
        result.ShouldNotBe(sut);
        result.TypeUri.ShouldBe(typeUri);
        result.InstanceUri.ShouldBe(instanceUri);
    }

    [Fact]
    public void TypeUri_ComparedWithTheDefinedType_IsEqual()
    {
        // Arrange
        var notFoundType = ErrorUri.Tag("tag:test.com,2024:NotFound");
        var sut = Sut.NotFound(notFoundType, "Not found");

        // Act
        var result = sut.TypeUri == notFoundType;

        // Assert
        result.ShouldBeTrue();
    }

    #endregion

    #region factory methods

    #region every category

    public static TheoryData<Func<ErrorUri, string, string?, ErrorUri?, TemplatedMessage?, Sut>, ErrorCategory> FactoryMethods => new()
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
    public void FactoryMethod_Always_IsTheOnlyFactoryOfItsCategory(Func<ErrorUri, string, string?, ErrorUri?, TemplatedMessage?, Sut> factory,
        ErrorCategory category)
    {
        // Arrange
        (Type Type, string? Name, bool IsOptional)[] expectedParameters =
        [
            (typeof(ErrorUri), "typeUri", false),
            (typeof(string), "title", false),
            (typeof(string), "detail", true),
            (typeof(ErrorUri?), "instanceUri", true),
            (typeof(TemplatedMessage), "detailTemplated", true)
        ];

        // Act
        var factories = typeof(Sut).GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(method => method.Name == category.ToString())
            .ToArray();

        // Assert
        factories.ShouldHaveSingleItem().ShouldBe(factory.Method);
        factory.Method.GetParameters()
            .Select(parameter => (parameter.ParameterType, parameter.Name, parameter.IsOptional))
            .ShouldBe(expectedParameters);
    }

    [Theory]
    [MemberData(nameof(FactoryMethods))]
    public void FactoryMethod_AllMembers_EqualsTheErrorOfTheBuilder(Func<ErrorUri, string, string?, ErrorUri?, TemplatedMessage?, Sut> factory,
        ErrorCategory category)
    {
        // Arrange
        var typeUri = ErrorUri.Tag("tag:test.com,2024:Test");
        var instanceUri = ErrorUri.Locator("http://test.com/instance/1013");
        var detailTemplated = new TemplatedMessage("errors.length", ("min", 3));
        var expected = new ErrorBuilder(category, typeUri, "Test title")
            .WithDetail("Test description.")
            .WithInstanceUri(instanceUri)
            .WithDetailTemplated(detailTemplated)
            .Build();

        // Act
        var sut = factory(typeUri, "Test title", "Test description.", instanceUri, detailTemplated);

        // Assert
        sut.ShouldBe(expected);
        sut.DetailTemplated.ShouldBeSameAs(detailTemplated);
    }

    [Theory]
    [MemberData(nameof(FactoryMethods))]
    public void FactoryMethod_NullTemplatedMessage_ReturnsErrorWithoutTemplate(
        Func<ErrorUri, string, string?, ErrorUri?, TemplatedMessage?, Sut> factory, ErrorCategory category)
    {
        // Act
        var sut = factory(ErrorUri.None, "Test title", "Test description.", null, null);

        // Assert
        sut.Category.ShouldBe(category);
        sut.Detail.ShouldBe("Test description.");
        sut.DetailTemplated.ShouldBeNull();
    }

    #endregion

    #region Validation

    [Fact]
    public void Validation_OnlyRequiredDetails_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Validation;
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Validation(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title");

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBeNull();
        sut.DetailTemplated.ShouldBeNull();
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBeNull();
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void Validation_WithDetailsCollection_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Validation;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Validation(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", ("key1", "value1"), ("key2", "value2")));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void Validation_WithDetailsDictionary_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Validation;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Validation(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", new Dictionary<string, object?>
            {
                ["key1"] = "value1",
                ["key2"] = "value2"
            }));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    #endregion

    #region Unauthenticated

    [Fact]
    public void Unauthenticated_OnlyRequiredDetails_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Unauthenticated;
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Unauthenticated(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title");

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBeNull();
        sut.DetailTemplated.ShouldBeNull();
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBeNull();
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void Unauthenticated_WithDetailsCollection_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Unauthenticated;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Unauthenticated(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", ("key1", "value1"), ("key2", "value2")));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void Unauthenticated_WithDetailsDictionary_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Unauthenticated;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Unauthenticated(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", new Dictionary<string, object?>
            {
                ["key1"] = "value1",
                ["key2"] = "value2"
            }));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    #endregion

    #region PermissionDenied

    [Fact]
    public void PermissionDenied_OnlyRequiredDetails_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.PermissionDenied;
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.PermissionDenied(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title");

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBeNull();
        sut.DetailTemplated.ShouldBeNull();
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBeNull();
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void PermissionDenied_WithDetailsCollection_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.PermissionDenied;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.PermissionDenied(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", ("key1", "value1"), ("key2", "value2")));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void PermissionDenied_WithDetailsDictionary_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.PermissionDenied;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.PermissionDenied(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", new Dictionary<string, object?>
            {
                ["key1"] = "value1",
                ["key2"] = "value2"
            }));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    #endregion

    #region NotFound

    [Fact]
    public void NotFound_OnlyRequiredDetails_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.NotFound;
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.NotFound(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title");

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBeNull();
        sut.DetailTemplated.ShouldBeNull();
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBeNull();
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void NotFound_WithDetailsCollection_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.NotFound;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.NotFound(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", ("key1", "value1"), ("key2", "value2")));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void NotFound_WithDetailsDictionary_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.NotFound;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.NotFound(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", new Dictionary<string, object?>
            {
                ["key1"] = "value1",
                ["key2"] = "value2"
            }));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    #endregion

    #region Timeout

    [Fact]
    public void Timeout_OnlyRequiredDetails_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Timeout;
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Timeout(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title");

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBeNull();
        sut.DetailTemplated.ShouldBeNull();
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBeNull();
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void Timeout_WithDetailsCollection_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Timeout;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Timeout(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", ("key1", "value1"), ("key2", "value2")));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void Timeout_WithDetailsDictionary_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Timeout;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Timeout(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", new Dictionary<string, object?>
            {
                ["key1"] = "value1",
                ["key2"] = "value2"
            }));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    #endregion

    #region Conflict

    [Fact]
    public void Conflict_OnlyRequiredDetails_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Conflict;
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Conflict(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title");

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBeNull();
        sut.DetailTemplated.ShouldBeNull();
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBeNull();
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void Conflict_WithDetailsCollection_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Conflict;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Conflict(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", ("key1", "value1"), ("key2", "value2")));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void Conflict_WithDetailsDictionary_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Conflict;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Conflict(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", new Dictionary<string, object?>
            {
                ["key1"] = "value1",
                ["key2"] = "value2"
            }));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    #endregion

    #region Failure

    [Fact]
    public void Failure_OnlyRequiredDetails_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Failure;
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Failure(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title");

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBeNull();
        sut.DetailTemplated.ShouldBeNull();
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBeNull();
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void Failure_WithDetailsCollection_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Failure;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Failure(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", ("key1", "value1"), ("key2", "value2")));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void Failure_WithDetailsDictionary_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Failure;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Failure(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", new Dictionary<string, object?>
            {
                ["key1"] = "value1",
                ["key2"] = "value2"
            }));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    #endregion

    #region Critical

    [Fact]
    public void Critical_OnlyRequiredDetails_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Critical;
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Critical(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title");

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBeNull();
        sut.DetailTemplated.ShouldBeNull();
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBeNull();
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void Critical_WithDetailsCollection_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Critical;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Critical(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", ("key1", "value1"), ("key2", "value2")));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void Critical_WithDetailsDictionary_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Critical;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Critical(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", new Dictionary<string, object?>
            {
                ["key1"] = "value1",
                ["key2"] = "value2"
            }));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    #endregion

    #region NotImplemented

    [Fact]
    public void NotImplemented_OnlyRequiredDetails_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.NotImplemented;
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.NotImplemented(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title");

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBeNull();
        sut.DetailTemplated.ShouldBeNull();
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBeNull();
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void NotImplemented_WithDetailsCollection_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.NotImplemented;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.NotImplemented(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", ("key1", "value1"), ("key2", "value2")));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void NotImplemented_WithDetailsDictionary_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.NotImplemented;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.NotImplemented(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", new Dictionary<string, object?>
            {
                ["key1"] = "value1",
                ["key2"] = "value2"
            }));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    #endregion

    #region Unavailable

    [Fact]
    public void Unavailable_OnlyRequiredDetails_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Unavailable;
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Unavailable(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title");

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBeNull();
        sut.DetailTemplated.ShouldBeNull();
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBeNull();
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void Unavailable_WithDetailsCollection_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Unavailable;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Unavailable(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", ("key1", "value1"), ("key2", "value2")));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void Unavailable_WithDetailsDictionary_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.Unavailable;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.Unavailable(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", new Dictionary<string, object?>
            {
                ["key1"] = "value1",
                ["key2"] = "value2"
            }));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    #endregion

    #region LimitExceeded

    [Fact]
    public void LimitExceeded_OnlyRequiredDetails_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.LimitExceeded;
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.LimitExceeded(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title");

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBeNull();
        sut.DetailTemplated.ShouldBeNull();
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBeNull();
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void LimitExceeded_WithDetailsCollection_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.LimitExceeded;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.LimitExceeded(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", ("key1", "value1"), ("key2", "value2")));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    [Fact]
    public void LimitExceeded_WithDetailsDictionary_ReturnsError()
    {
        // Arrange
        const ErrorCategory ExpectedCategory = ErrorCategory.LimitExceeded;
        const string ExpectedDetail = "Test description.";
        const string ExpectedDetailTemplateId = "message-id";
        const int ExpectedDetailParametersCount = 2;
        const string ExpectedDetailParam1Key = "key1";
        const string ExpectedDetailParam1Value = "value1";
        const string ExpectedDetailParam2Key = "key2";
        const string ExpectedDetailParam2Value = "value2";
        const int ExpectedErrorDetailsCount = 0;
        const string ExpectedInstance = "http://test.com/instance/1013";
        const string ExpectedTitle = "Test title";
        const string ExpectedTypeUri = "tag:test.com,2024:Test";

        // Act
        var sut = Sut.LimitExceeded(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("message-id", new Dictionary<string, object?>
            {
                ["key1"] = "value1",
                ["key2"] = "value2"
            }));

        // Assert
        sut.ShouldNotBeNull();
        sut.Category.ShouldBe(ExpectedCategory);
        sut.Detail.ShouldBe(ExpectedDetail);
        sut.DetailTemplated.ShouldNotBeNull();
        sut.DetailTemplated.TemplateId.ShouldBe(ExpectedDetailTemplateId);
        sut.DetailTemplated.Parameters.ShouldNotBeNull();
        sut.DetailTemplated.Parameters.Count.ShouldBe(ExpectedDetailParametersCount);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam1Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam1Key].ShouldBe(ExpectedDetailParam1Value);
        sut.DetailTemplated.Parameters.Keys.ShouldContain(ExpectedDetailParam2Key);
        sut.DetailTemplated.Parameters[ExpectedDetailParam2Key].ShouldBe(ExpectedDetailParam2Value);
        sut.ErrorDetails.ShouldNotBeNull();
        sut.ErrorDetails.Count.ShouldBe(ExpectedErrorDetailsCount);
        sut.InstanceUri.ShouldBe(ErrorUri.Parse(ExpectedInstance));
        sut.Title.ShouldBe(ExpectedTitle);
        sut.TypeUri.ShouldBe(ErrorUri.Parse(ExpectedTypeUri));
    }

    #endregion

    #region ErrorCategory values

    [Theory]
    [InlineData(ErrorCategory.Validation, 0)]
    [InlineData(ErrorCategory.Unauthenticated, 1)]
    [InlineData(ErrorCategory.PermissionDenied, 2)]
    [InlineData(ErrorCategory.NotFound, 3)]
    [InlineData(ErrorCategory.Timeout, 4)]
    [InlineData(ErrorCategory.Conflict, 5)]
    [InlineData(ErrorCategory.Failure, 6)]
    [InlineData(ErrorCategory.LimitExceeded, 10)]
    [InlineData(ErrorCategory.Critical, 7)]
    [InlineData(ErrorCategory.NotImplemented, 8)]
    [InlineData(ErrorCategory.Unavailable, 9)]
    public void ErrorCategory_Member_HasUnchangedNumericValue(ErrorCategory category, int expectedValue)
    {
        // Act
        var value = (int)category;

        // Assert
        value.ShouldBe(expectedValue);
    }

    [Fact]
    public void ErrorCategory_Always_HasElevenMembers()
    {
        // Act
        var count = Enum.GetValues<ErrorCategory>().Length;

        // Assert
        count.ShouldBe(11);
    }

    #endregion

    #endregion

    #region Serialize

    [Fact]
    public void Serialize_AllPropertiesAndMicrosoftSerializer_ReturnsSerializedValueWithAllProperties()
    {
        // Arrange
        const string ExpectedText = """{"Category":3,"TypeUri":{"Value":"tag:test.com,2024:Test"},"Title":"Test title","Detail":"Test description.","DetailTemplated":{"TemplateId":"messageId","Parameters":{"key1":"value1","key2":"value2"}},"InstanceUri":{"Value":"http://test.com/instance/1013"},"ErrorDetails":[{"PropertyPointer":"#/property1","Detail":"Property 1 test detail","DetailTemplated":{"TemplateId":"message-property-id","Parameters":{"pk1":"pv1","pk2":"pv2"}}}],"Metadata":{},"Extensions":[]}""";

        var sut = Sut.NotFound(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("messageId", ("key1", "value1"), ("key2", "value2")));

        sut = sut.WithErrorDetail("#/property1", "Property 1 test detail", "message-property-id", ("pk1", "pv1"), ("pk2", "pv2"));

        // Act
        var result = SerializationHelper.SerializeWithMicrosoft(sut);

        // Assert
        result.ShouldBe(ExpectedText);
    }

    [Fact]
    public void Serialize_AllPropertiesAndNewtonsoftSerializer_ReturnsSerializedValueWithAllProperties()
    {
        // Arrange
        const string ExpectedText = """{"Category":3,"TypeUri":{"Value":"tag:test.com,2024:Test"},"Title":"Test title","Detail":"Test description.","DetailTemplated":{"TemplateId":"messageId","Parameters":{"key1":"value1","key2":"value2"}},"InstanceUri":{"Value":"http://test.com/instance/1013"},"ErrorDetails":[{"PropertyPointer":"#/property1","Detail":"Property 1 test detail","DetailTemplated":{"TemplateId":"message-property-id","Parameters":{"pk1":"pv1","pk2":"pv2"}}}],"Metadata":{},"Extensions":[]}""";

        var sut = Sut.NotFound(
            ErrorUri.Tag("tag:test.com,2024:Test"),
            "Test title",
            "Test description.",
            ErrorUri.Locator("http://test.com/instance/1013"),
            new TemplatedMessage("messageId", ("key1", "value1"), ("key2", "value2")));

        sut = sut.WithErrorDetail("#/property1", "Property 1 test detail", "message-property-id", ("pk1", "pv1"), ("pk2", "pv2"));

        // Act
        var result = SerializationHelper.SerializeWithNewtonsoft(sut);

        // Assert
        result.ShouldBe(ExpectedText);
    }

    #endregion

    #region empty texts and padded names

    // See issue #203.

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\n")]
    public void FactoryMethod_EmptyOrWhitespaceDetail_ThrowsArgumentException(string detail)
    {
        // Act
        var exception = Record.Exception(() => Sut.Validation(ErrorUri.None, "Test title", detail));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("detail");
    }

    [Fact]
    public void FactoryMethod_NullDetail_HasNoDetail()
    {
        // Act
        var sut = Sut.Validation(ErrorUri.None, "Test title", null);

        // Assert
        sut.Detail.ShouldBeNull();
    }

    [Fact]
    public void FactoryMethod_DetailWithSurroundingWhiteSpace_StoresItUnchanged()
    {
        // Act
        var sut = Sut.Validation(ErrorUri.None, "Test title", " Too short. ");

        // Assert
        sut.Detail.ShouldBe(" Too short. ");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\n")]
    public void WithErrorDetail_EmptyOrWhitespaceDetailText_ThrowsArgumentExceptionAndKeepsError(string detail)
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithErrorDetail("/name", detail));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("detail");
        sut.ErrorDetails.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" min")]
    [InlineData("min ")]
    [InlineData("\tmin")]
    public void WithErrorDetail_EmptyOrPaddedParameterName_ThrowsArgumentException(string name)
    {
        // Arrange
        var sut = Sut.Validation(ErrorUri.None, "Test title");

        // Act
        var exception = Record.Exception(() => sut.WithErrorDetail("/name", "Too short.", "errors.length", (name, 3)));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentException>();
        var argumentException = exception as ArgumentException;
        argumentException.ShouldNotBeNull();
        argumentException.ParamName.ShouldBe("detailParameters");
    }

    #endregion
}
