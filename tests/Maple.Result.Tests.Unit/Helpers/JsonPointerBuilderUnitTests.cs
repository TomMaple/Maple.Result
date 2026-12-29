// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Helpers;
using System;

namespace Maple.Results.Tests.Unit.Helpers;

// What a pointer is built from, and how, is covered through the public members: the tests of ErrorDetail.Pointer. These tests cover what only
// the helper has: the name of the parameter of its caller.
public sealed class JsonPointerBuilderUnitTests
{
    #region Build

    [Fact]
    public void Build_NamesAndIndex_JoinsThemWithSlashesAndEscapesTheNames()
    {
        // Act
        var result = JsonPointerBuilder.Build(["items", 0, "a/b~c"], "path");

        // Assert
        result.ShouldBe("/items/0/a~1b~0c");
    }

    [Fact]
    public void Build_NoSegments_ReturnsEmptyPointer()
    {
        // Act
        var result = JsonPointerBuilder.Build([], "path");

        // Assert
        result.ShouldBe("");
    }

    [Fact]
    public void Build_NullSegment_NamesTheParameterOfTheCaller()
    {
        // Act
        var exception = Record.Exception(() => JsonPointerBuilder.Build(["items", null!], "path"));

        // Assert
        var argumentException = exception.ShouldBeOfType<ArgumentNullException>();
        argumentException.ParamName.ShouldBe("path");
    }

    [Fact]
    public void Build_NegativeIndex_NamesTheParameterOfTheCaller()
    {
        // Act
        var exception = Record.Exception(() => JsonPointerBuilder.Build(["items", -1], "path"));

        // Assert
        var argumentException = exception.ShouldBeOfType<ArgumentOutOfRangeException>();
        argumentException.ParamName.ShouldBe("path");
    }

    [Fact]
    public void Build_SegmentOfAnotherType_NamesTheParameterOfTheCaller()
    {
        // Act
        var exception = Record.Exception(() => JsonPointerBuilder.Build(["items", 1.5], "path"));

        // Assert
        var argumentException = exception.ShouldBeOfType<ArgumentException>();
        argumentException.ParamName.ShouldBe("path");
    }

    #endregion
}
