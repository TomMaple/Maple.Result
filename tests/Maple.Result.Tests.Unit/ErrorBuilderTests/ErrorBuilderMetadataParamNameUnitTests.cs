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

namespace Maple.Results.Tests.Unit.ErrorBuilderTests;

// An ArgumentException carries the name of a parameter of the called method (#203): the batch overloads of WithMetadata report
// "metadata" for a null key, the only key that is rejected (#393); the single-key overload reports "key" (#250).
public sealed class ErrorBuilderMetadataParamNameUnitTests
{
    [Fact]
    public void WithMetadataEnumerable_NullKey_ThrowsArgumentNullExceptionThatReportsMetadata()
    {
        // Arrange
        var metadata = new List<KeyValuePair<string, object?>> { new("remaining", 0), new(null!, 1) };
        var sut = CreateSut();

        // Act
        var exception = Record.Exception(() => sut.WithMetadata(metadata));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>();
        var argumentNullException = exception as ArgumentNullException;
        argumentNullException.ShouldNotBeNull();
        argumentNullException.ParamName.ShouldBe("metadata");
    }

    [Fact]
    public void WithMetadataTuples_NullKey_ThrowsArgumentNullExceptionThatReportsMetadata()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var exception = Record.Exception(() => sut.WithMetadata(("remaining", 0), (null!, 1)));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>();
        var argumentNullException = exception as ArgumentNullException;
        argumentNullException.ShouldNotBeNull();
        argumentNullException.ParamName.ShouldBe("metadata");
    }

    [Fact]
    public void WithMetadata_NullKey_ThrowsArgumentNullExceptionThatReportsKey()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var exception = Record.Exception(() => sut.WithMetadata(null!, 1));

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>();
        var argumentNullException = exception as ArgumentNullException;
        argumentNullException.ShouldNotBeNull();
        argumentNullException.ParamName.ShouldBe("key");
    }

    #region helper methods

    private static ErrorBuilder CreateSut()
    {
        return ErrorBuilder.NotFound(ErrorUri.None, "Missing");
    }

    #endregion
}
