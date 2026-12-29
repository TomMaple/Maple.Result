// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Analyzers.CodeFixes.Tests.Unit.TestingInfrastructure.Helpers;
using System.Threading.Tasks;

namespace Maple.Results.Analyzers.CodeFixes.Tests.Unit;

/// <summary>
///     Tests of the <see cref="SpreadSegmentCodeFixProvider" />: the fix of MR0007 spreads a collection passed as one segment of
///     <c>ErrorDetail.Pointer</c> into a collection expression, with the other segments of the call, and the fixed code compiles and is not
///     reported again. A segment of another type has no fix.
/// </summary>
public sealed class SpreadSegmentCodeFixProviderUnitTests
{
    #region consts

    private const string Locals = """
        var indexes = new List<int> { 1, 2 };
        var indexArray = new[] { 1, 2 };
        var path = new List<object> { 0, "name" };

        """;

    #endregion

    // See issue #364.

    [Theory]
    [InlineData("var p = ErrorDetail.Pointer({|MR0007:indexes|});", "var p = ErrorDetail.Pointer([.. indexes]);")]
    [InlineData("var p = ErrorDetail.Pointer({|MR0007:indexArray|});", "var p = ErrorDetail.Pointer([.. indexArray]);")]
    [InlineData("var p = ErrorDetail.Pointer(segments: {|MR0007:indexes|});", "var p = ErrorDetail.Pointer(segments: [.. indexes]);")]
    public async Task RegisterCodeFixes_CollectionAsTheOnlySegment_SpreadsIt(string statements, string fixedStatements)
    {
        // Act & Assert
        await CodeFixVerifier<PointerSegmentAnalyzer, SpreadSegmentCodeFixProvider>.VerifyAsync(Locals + statements, Locals + fixedStatements);
    }

    [Theory]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", {|MR0007:path|});", "var p = ErrorDetail.Pointer([\"items\", .. path]);")]
    [InlineData(
        "var p = ErrorDetail.Pointer(\"items\", {|MR0007:indexes|}, \"name\");",
        "var p = ErrorDetail.Pointer([\"items\", .. indexes, \"name\"]);")]
    public async Task RegisterCodeFixes_CollectionWithOtherSegments_SpreadsItIntoACollectionExpressionOfAllSegments(
        string statements, string fixedStatements)
    {
        // Act & Assert
        await CodeFixVerifier<PointerSegmentAnalyzer, SpreadSegmentCodeFixProvider>.VerifyAsync(Locals + statements, Locals + fixedStatements);
    }

    [Theory]
    [InlineData(
        "var p = ErrorDetail.Pointer({|MR0007:indexes|}, \"name\", {|MR0007:indexArray|});",
        "var p = ErrorDetail.Pointer([.. indexes, \"name\", .. indexArray]);")]
    [InlineData(
        "var p = ErrorDetail.Pointer([\"items\", {|MR0007:indexes|}, {|MR0007:path|}]);",
        "var p = ErrorDetail.Pointer([\"items\", .. indexes, .. path]);")]
    public async Task RegisterCodeFixes_SeveralCollectionsInOneCall_SpreadsAll(string statements, string fixedStatements)
    {
        // Act & Assert
        await CodeFixVerifier<PointerSegmentAnalyzer, SpreadSegmentCodeFixProvider>.VerifyAsync(Locals + statements, Locals + fixedStatements);
    }

    [Theory]
    [InlineData("var p = ErrorDetail.Pointer([\"items\", {|MR0007:indexes|}]);", "var p = ErrorDetail.Pointer([\"items\", .. indexes]);")]
    public async Task RegisterCodeFixes_CollectionInACollectionExpression_SpreadsIt(string statements, string fixedStatements)
    {
        // Act & Assert
        await CodeFixVerifier<PointerSegmentAnalyzer, SpreadSegmentCodeFixProvider>.VerifyAsync(Locals + statements, Locals + fixedStatements);
    }

    [Theory]
    [InlineData(
        "var p = ErrorDetail.Pointer(\"items\", /* path */ {|MR0007:path|});",
        "var p = ErrorDetail.Pointer([\"items\", /* path */ .. path]);")]
    public async Task RegisterCodeFixes_SegmentWithAComment_KeepsIt(string statements, string fixedStatements)
    {
        // Act & Assert
        await CodeFixVerifier<PointerSegmentAnalyzer, SpreadSegmentCodeFixProvider>.VerifyAsync(Locals + statements, Locals + fixedStatements);
    }

    [Theory]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", {|MR0007:'b'|});")]
    [InlineData("var p = ErrorDetail.Pointer(\"items\", {|MR0007:1.5|}, {|MR0007:ErrorCategory.Validation|});")]
    public async Task RegisterCodeFixes_SegmentOfAnotherType_OffersNoFix(string statements)
    {
        // Act & Assert
        await CodeFixVerifier<PointerSegmentAnalyzer, SpreadSegmentCodeFixProvider>.VerifyAsync(Locals + statements, Locals + statements);
    }
}
