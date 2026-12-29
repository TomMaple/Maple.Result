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
using System.Diagnostics;
using System.Reflection;
using Sut = Maple.Results.Error;

namespace Maple.Results.Tests.Unit.ErrorTests;

public sealed class ErrorDebuggerDisplayUnitTests
{
    [Fact]
    public void DebuggerDisplayAttribute_Error_UsesTheDebuggerDisplayProperty()
    {
        // Act
        var attribute = typeof(Sut).GetCustomAttribute<DebuggerDisplayAttribute>();

        // Assert
        attribute.ShouldNotBeNull();
        attribute.Value.ShouldBe("{DebuggerDisplay,nq}");
    }

    [Fact]
    public void DebuggerDisplay_NoExtensions_ReturnsCategoryAndTitle()
    {
        // Arrange
        const string Expected = "NotFound \"Missing\"";
        var sut = Sut.NotFound(ErrorUri.None, "Missing");

        // Act
        var result = sut.DebuggerDisplay;

        // Assert
        result.ShouldBe(Expected);
    }

    [Fact]
    public void DebuggerDisplay_OneExtension_ReturnsCategoryTitleAndOneExtension()
    {
        // Arrange
        const string Expected = "Validation \"Invalid request\" (1 extension)";
        var sut = Sut.Validation(ErrorUri.None, "Invalid request").With(new LegacyMarker(100, 0));

        // Act
        var result = sut.DebuggerDisplay;

        // Assert
        result.ShouldBe(Expected);
    }

    [Fact]
    public void DebuggerDisplay_SeveralExtensions_ReturnsCategoryTitleAndExtensionCount()
    {
        // Arrange
        const string Expected = "Validation \"Invalid request\" (3 extensions)";
        var sut = Sut.Validation(ErrorUri.None, "Invalid request")
            .ToBuilder()
            .Set(new LegacyMarker(100, 0))
            .Set(new AuditNote("Note."))
            .SetUnresolved("MyApp.Unknown", "payload")
            .Build();

        // Act
        var result = sut.DebuggerDisplay;

        // Assert
        result.ShouldBe(Expected);
    }

    [Fact]
    public void DebuggerDisplay_DetailAndRawMembers_AreNotIncluded()
    {
        // Arrange
        const string Expected = "Conflict \"Already exists\"";
        var sut = Sut.Conflict(ErrorUri.None, "Already exists", "The user already exists.")
            .ToBuilder()
            .SetRawMember("userId", 42)
            .Build();

        // Act
        var result = sut.DebuggerDisplay;

        // Assert
        result.ShouldBe(Expected);
    }
}
