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
using System.Collections.Generic;
using System.Linq;

namespace Maple.Results.Tests.Unit.TemplatedMessageTests;

// A reader of problem details drops a templated message of another service that the constructors reject: it creates the message with their
// rules, without catching an exception (#355).
public sealed class TemplatedMessageTryCreateUnitTests
{
    #region consts

    private const string TemplateId = "errors.length";

    #endregion

    public static TheoryData<string?, KeyValuePair<string, object?>[]?> Arguments => new()
    {
        { TemplateId, null },
        { TemplateId, [] },
        { TemplateId, [new("min", 3), new("max", 10)] },
        { TemplateId, [new("retry after", 30)] },
        { null, null },
        { "", null },
        { " ", null },
        { " errors.length", null },
        { "errors.length ", null },
        { "\terrors.length", null },
        { TemplateId, [new(null!, 3)] },
        { TemplateId, [new("", 3)] },
        { TemplateId, [new(" min", 3)] },
        { TemplateId, [new("min ", 3)] },
        { TemplateId, [new("min", 3), new("min", 5)] },
        { TemplateId, [new("Min", 3), new("min", 5)] },
        { TemplateId, [new("Min", 3), new("max", 9), new("min", 5)] },
        { null, [new("min", 3)] }
    };

    #region TryCreate

    [Fact]
    public void TryCreate_TemplateIdOnly_ReturnsTrueAndMessageWithoutParameters()
    {
        // Act
        var result = TemplatedMessage.TryCreate(TemplateId, null, out var message);

        // Assert
        result.ShouldBeTrue();
        message.ShouldNotBeNull();
        message.TemplateId.ShouldBe(TemplateId);
        message.Parameters.ShouldBeNull();
    }

    [Fact]
    public void TryCreate_Parameters_ReturnsTrueAndMessageEqualToTheConstructedOne()
    {
        // Arrange
        var parameters = new List<KeyValuePair<string, object?>> { new("min", 3), new("max", null) };
        var expected = new TemplatedMessage(TemplateId, parameters);

        // Act
        var result = TemplatedMessage.TryCreate(TemplateId, parameters, out var message);

        // Assert
        result.ShouldBeTrue();
        message.ShouldBe(expected);
    }

    [Fact]
    public void TryCreate_EmptyParameters_ReturnsMessageWithoutParameters()
    {
        // Act
        var result = TemplatedMessage.TryCreate(TemplateId, [], out var message);

        // Assert
        result.ShouldBeTrue();
        message.ShouldNotBeNull();
        message.Parameters.ShouldBeNull();
    }

    [Fact]
    public void TryCreate_EmptySequenceOfUnknownLength_ReturnsMessageWithoutParameters()
    {
        // Arrange
        var parameters = Enumerable.Range(0, 0).Select(_ => new KeyValuePair<string, object?>("min", 3));

        // Act
        var result = TemplatedMessage.TryCreate(TemplateId, parameters, out var message);

        // Assert
        result.ShouldBeTrue();
        message.ShouldNotBeNull();
        message.Parameters.ShouldBeNull();
    }

    [Fact]
    public void TryCreate_SourceChangedLater_ParametersAreNotAffected()
    {
        // Arrange
        var source = new Dictionary<string, object?> { ["min"] = 3 };

        // Act
        _ = TemplatedMessage.TryCreate(TemplateId, source, out var message);
        source["min"] = 5;

        // Assert
        message.ShouldNotBeNull();
        message.Parameters.ShouldNotBeNull();
        message.Parameters["min"].ShouldBe(3);
    }

    [Fact]
    public void TryCreate_ParametersOfAnotherMessage_SharesThem()
    {
        // Arrange
        var other = new TemplatedMessage(TemplateId, ("min", 3));

        // Act
        _ = TemplatedMessage.TryCreate("errors.other", other.Parameters, out var message);

        // Assert
        message.ShouldNotBeNull();
        message.Parameters.ShouldBeSameAs(other.Parameters);
    }

    [Fact]
    public void TryCreate_NameWithWhiteSpaceInside_ReturnsTrue()
    {
        // Arrange
        var parameters = new Dictionary<string, object?> { ["retry after"] = 30 };

        // Act
        var result = TemplatedMessage.TryCreate(TemplateId, parameters, out _);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void TryCreate_NullTemplateId_ReturnsFalseAndNull()
    {
        // Act
        var result = TemplatedMessage.TryCreate(null, null, out var message);

        // Assert
        result.ShouldBeFalse();
        message.ShouldBeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData(" errors.length")]
    [InlineData("errors.length ")]
    [InlineData("\terrors.length")]
    public void TryCreate_BlankOrPaddedTemplateId_ReturnsFalseAndNull(string templateId)
    {
        // Act
        var result = TemplatedMessage.TryCreate(templateId, null, out var message);

        // Assert
        result.ShouldBeFalse();
        message.ShouldBeNull();
    }

    [Fact]
    public void TryCreate_ParametersWithNullTemplateId_ReturnsFalseAndNull()
    {
        // Arrange
        var parameters = new Dictionary<string, object?> { ["min"] = 3 };

        // Act
        var result = TemplatedMessage.TryCreate(null, parameters, out var message);

        // Assert
        result.ShouldBeFalse();
        message.ShouldBeNull();
    }

    [Fact]
    public void TryCreate_NullName_ReturnsFalseAndNull()
    {
        // Arrange
        var parameters = new List<KeyValuePair<string, object?>> { new("min", 3), new(null!, 5) };

        // Act
        var result = TemplatedMessage.TryCreate(TemplateId, parameters, out var message);

        // Assert
        result.ShouldBeFalse();
        message.ShouldBeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" min")]
    [InlineData("min ")]
    [InlineData("\tmin")]
    public void TryCreate_EmptyOrPaddedName_ReturnsFalseAndNull(string name)
    {
        // Arrange
        var parameters = new List<KeyValuePair<string, object?>> { new(name, 3) };

        // Act
        var result = TemplatedMessage.TryCreate(TemplateId, parameters, out var message);

        // Assert
        result.ShouldBeFalse();
        message.ShouldBeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" min")]
    [InlineData("min ")]
    [InlineData("\tmin")]
    public void TryCreate_MetadataValueWithEmptyOrPaddedName_ReturnsFalseAndNull(string name)
    {
        // Arrange
        var parameters = Metadata.Empty
            .With("max", 10)
            .With(name, 3)
            .GetValue();

        // Act
        var isCreated = TemplatedMessage.TryCreate(TemplateId, parameters, out var message);

        // Assert
        isCreated.ShouldBeFalse();
        message.ShouldBeNull();
    }

    [Fact]
    public void TryCreate_RepeatedName_ReturnsFalseAndNull()
    {
        // Arrange
        var parameters = new List<KeyValuePair<string, object?>> { new("min", 3), new("min", 5) };

        // Act
        var result = TemplatedMessage.TryCreate(TemplateId, parameters, out var message);

        // Assert
        result.ShouldBeFalse();
        message.ShouldBeNull();
    }

    [Fact]
    public void TryCreate_NamesDifferingOnlyInCase_ReturnsFalseAndNull()
    {
        // Arrange
        var parameters = new List<KeyValuePair<string, object?>> { new("Min", 3), new("min", 5) };

        // Act
        var result = TemplatedMessage.TryCreate(TemplateId, parameters, out var message);

        // Assert
        result.ShouldBeFalse();
        message.ShouldBeNull();
    }

    [Fact]
    public void TryCreate_NamesDifferingOnlyInCaseNotNextToEachOther_ReturnsFalseAndNull()
    {
        // Arrange
        var parameters = new List<KeyValuePair<string, object?>> { new("Min", 3), new("max", 9), new("min", 5) };

        // Act
        var result = TemplatedMessage.TryCreate(TemplateId, parameters, out var message);

        // Assert
        result.ShouldBeFalse();
        message.ShouldBeNull();
    }

    [Theory]
    [MemberData(nameof(Arguments))]
    public void TryCreate_AnyArguments_AgreesWithConstructor(string? templateId, KeyValuePair<string, object?>[]? parameters)
    {
        // Arrange
        var exception = Record.Exception(() => new TemplatedMessage(templateId!, parameters));

        // Act
        var result = TemplatedMessage.TryCreate(templateId, parameters, out _);

        // Assert
        result.ShouldBe(exception is null);
    }

    [Theory]
    [MemberData(nameof(Arguments))]
    public void TryCreate_AnyArguments_ThrowsNoExceptionInternally(string? templateId, KeyValuePair<string, object?>[]? parameters)
    {
        // Act
        var thrown = FirstChanceExceptionHelper.CountThrown(() => _ = TemplatedMessage.TryCreate(templateId, parameters, out _));

        // Assert
        thrown.ShouldBe(0);
    }

    #endregion
}
