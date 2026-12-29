// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Analyzers.Tests.Unit.TestingInfrastructure.Helpers;
using Microsoft.CodeAnalysis;
using System.Linq;

namespace Maple.Results.Analyzers.Tests.Unit.PointerSegmentAnalyzerTests;

/// <summary>
///     Tests of the <see cref="PointerSegmentAnalyzer" /> (MR0007): a segment of <c>ErrorDetail.Pointer</c> whose type is never a name or an
///     index is reported, e.g., a collection passed as one segment, a <c>char</c> or an enumeration value; a segment that may be one is not.
/// </summary>
public sealed class PointerSegmentAnalyzerUnitTests
{
    #region consts

    private const string Members = """
        static List<object> objects = new() { "items", 0 };
        static List<string> names = new() { "address", "city" };
        static List<int> indexes = new() { 1, 2 };
        static int[] indexArray = [1, 2];
        static IEnumerable<int> indexSequence = indexes;
        static object segment = "a";
        static int? maybeIndex = 1;
        static IComparable comparable = "a";
        static System.Collections.IEnumerable untyped = "a";
        static string Generic<T>(T value) where T : notnull => ErrorDetail.Pointer("items", value);
        static string Pointer(params object[] segments) => "";
        """;

    #endregion

    // See issue #364.

    [Theory]
    [InlineData("var p = ErrorDetail.Pointer(indexes);", "indexes")]
    [InlineData("var p = ErrorDetail.Pointer(indexArray);", "indexArray")]
    [InlineData("var p = ErrorDetail.Pointer(indexSequence);", "indexSequence")]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", objects);", "objects")]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", names);", "names")]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", \"ab\".ToCharArray());", "\"ab\".ToCharArray()")]
    [InlineData("var p = ErrorDetail.Pointer([\"items\", indexes]);", "indexes")]
    [InlineData("var p = ErrorDetail.Pointer(segments: indexes);", "indexes")]
    public void Analyze_CollectionAsOneSegment_ReportsItWithTheSpreadFix(string statements, string markedText)
    {
        // Act
        var result = AnalyzerRunner.Run<PointerSegmentAnalyzer>(statements, Members);

        // Assert
        result.CompilerErrorIds.ShouldBeEmpty(result.CompilerErrors);
        var diagnostic = result.Diagnostics.ShouldHaveSingleItem();
        diagnostic.Id.ShouldBe(Rules.InvalidPointerSegmentId);
        diagnostic.Severity.ShouldBe(DiagnosticSeverity.Warning);
        result.MarkedText(diagnostic).ShouldBe(markedText);
        diagnostic.Properties.ShouldContainKey(Rules.SpreadProperty);
    }

    [Theory]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", 'b');", "'b'")]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", ErrorCategory.Validation);", "ErrorCategory.Validation")]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", 1.5);", "1.5")]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", 1.5m);", "1.5m")]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", true);", "true")]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", (Int128)1);", "(Int128)1")]
    [InlineData("var p = ErrorDetail.Pointer([\"items\", 'b']);", "'b'")]
    public void Analyze_ValueThatIsNeverANameOrAnIndex_ReportsItWithoutAFix(string statements, string markedText)
    {
        // Act
        var result = AnalyzerRunner.Run<PointerSegmentAnalyzer>(statements, Members);

        // Assert
        result.CompilerErrorIds.ShouldBeEmpty(result.CompilerErrors);
        var diagnostic = result.Diagnostics.ShouldHaveSingleItem();
        diagnostic.Id.ShouldBe(Rules.InvalidPointerSegmentId);
        result.MarkedText(diagnostic).ShouldBe(markedText);
        diagnostic.Properties.ShouldNotContainKey(Rules.SpreadProperty);
    }

    [Fact]
    public void Analyze_TwoCollectionsInOneCall_ReportsEach()
    {
        // Act
        var result = AnalyzerRunner.Run<PointerSegmentAnalyzer>("var p = ErrorDetail.Pointer(indexes, \"name\", indexArray);", Members);

        // Assert
        result.CompilerErrorIds.ShouldBeEmpty(result.CompilerErrors);
        result.Diagnostics.Select(result.MarkedText).ShouldBe(["indexes", "indexArray"]);
    }

    [Theory]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", 0, \"name\");")]
    [InlineData("var p = ErrorDetail.Pointer();")]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", 5L, 3u, (byte)7, (sbyte)1, (short)1, (ushort)1, 1UL, (nint)1, (nuint)1);")]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", segment);")]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", maybeIndex!);")]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", comparable);")]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", untyped);")]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", null!);")]
    [InlineData("var p = ErrorDetail.Pointer(objects);")]
    [InlineData("var p = ErrorDetail.Pointer(names);")]
    [InlineData("var p = ErrorDetail.Pointer(names.ToArray());")]
    [InlineData("var p = ErrorDetail.Pointer(new object[] { \"items\", 0 });")]
    [InlineData("var p = ErrorDetail.Pointer([.. indexes]);")]
    [InlineData("var p = ErrorDetail.Pointer([\"items\", .. objects]);")]
    [InlineData("var p = Generic(1);")]
    [InlineData("var p = Pointer(indexes);")]
    public void Analyze_SegmentThatMayBeANameOrAnIndex_ReportsNothing(string statements)
    {
        // Act
        var result = AnalyzerRunner.Run<PointerSegmentAnalyzer>(statements, Members);

        // Assert
        result.CompilerErrorIds.ShouldBeEmpty(result.CompilerErrors);
        result.DiagnosticIds.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(
        "var p = ErrorDetail.Pointer(indexes);",
        "ErrorDetail.Pointer throws at run time for a segment of type List<int>, which is not a name or an index. "
        + "To pass the elements of the collection as segments, spread it into a collection expression with ‘..’.")]
    [InlineData(
        "var p = ErrorDetail.Pointer(\"items\", 'b');",
        "ErrorDetail.Pointer throws at run time for a segment of type char, which is not a name or an index. "
        + "Pass a string for a name or an integer for an index.")]
    public void Analyze_ReportedSegment_NamesItsType(string statements, string message)
    {
        // Act
        var result = AnalyzerRunner.Run<PointerSegmentAnalyzer>(statements, Members);

        // Assert
        var diagnostic = result.Diagnostics.ShouldHaveSingleItem();
        diagnostic.GetMessage().ShouldBe(message);
    }
}
