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

namespace Maple.Results.Analyzers.Tests.Unit.MetadataKeyAnalyzerTests;

/// <summary>
///     Tests of the <see cref="MetadataKeyAnalyzer" /> (MR0008): a constant key of a metadata value that a response cannot have is reported,
///     in every form of the call; another key, one that is not a constant, and a key of the internal metadata are not.
/// </summary>
public sealed class MetadataKeyAnalyzerUnitTests
{
    #region consts

    private const string Members = """
        const string Title = "title";
        static string title = "title";
        static Dictionary<string, object?> pairs = new() { ["title"] = 1 };
        static (string, object?) pair = ("title", 1);
        static (string, object?) Pair(string key) => (key, 1);
        sealed class Bag : List<KeyValuePair<string, object?>>
        {
            public void Add(string value) => Add(new KeyValuePair<string, object?>("limit", value));
        }
        sealed class Other
        {
            public Other With(string key, object? value) => this;
            public Other WithMetadata(string key, object? value) => this;
        }
        """;

    #endregion

    [Theory]
    [InlineData("var e = err.WithMetadata(\"title\", 1);")]
    [InlineData("var e = err?.WithMetadata(\"title\", 1);")]
    [InlineData("var e = err.WithMetadata(value: 1, key: \"title\");")]
    [InlineData("var e = MetadataExtensions.WithMetadata(err, \"title\", 1);")]
    [InlineData("var e = MetadataExtensions.WithMetadata(value: 1, key: \"title\", error: err);")]
    [InlineData("var e = err.WithMetadata((\"limit\", 1), (\"title\", 2));")]
    [InlineData("var e = err.WithMetadata([(\"title\", 1)]);")]
    [InlineData("var e = err.WithMetadata(new (string, object?)[] { (\"title\", 1) });")]
    [InlineData("var e = MetadataExtensions.WithMetadata(err, (\"title\", 1));")]
    [InlineData("var e = err.WithMetadata(new Dictionary<string, object?> { [\"title\"] = 1 });")]
    [InlineData("var e = err.WithMetadata(new Dictionary<string, object?> { { \"title\", 1 } });")]
    [InlineData("var e = err.WithMetadata(new KeyValuePair<string, object?>[] { new(\"title\", 1) });")]
    [InlineData("var e = err.WithMetadata(new List<KeyValuePair<string, object?>> { new(\"title\", 1) });")]
    [InlineData("var e = err.WithMetadata(new[] { KeyValuePair.Create<string, object?>(\"title\", 1) });")]
    [InlineData("var b = err.ToBuilder().WithMetadata(\"title\", 1);")]
    [InlineData("var b = MetadataExtensions.WithMetadata(err.ToBuilder(), \"title\", 1);")]
    [InlineData("var b = err.ToBuilder().WithMetadata((\"title\", 1));")]
    [InlineData("var b = err.ToBuilder().WithMetadata(new Dictionary<string, object?> { [\"title\"] = 1 });")]
    [InlineData("var added = err.ToBuilder().TryAddMetadata(\"title\", 1);")]
    [InlineData("var added = MetadataExtensions.TryAddMetadata(value: 1, key: \"title\", builder: err.ToBuilder());")]
    [InlineData("var m = Metadata.Empty.With(\"title\", 1);")]
    public void Analyze_KeyThatAResponseCannotHave_ReportsTheKey(string statements)
    {
        // Act
        var result = AnalyzerRunner.Run<MetadataKeyAnalyzer>(statements, Members);

        // Assert
        result.CompilerErrorIds.ShouldBeEmpty(result.CompilerErrors);
        var diagnostic = result.Diagnostics.ShouldHaveSingleItem();
        diagnostic.Id.ShouldBe(Rules.UnwritableMetadataKeyId);
        diagnostic.Severity.ShouldBe(DiagnosticSeverity.Warning);
        result.MarkedText(diagnostic).ShouldBe("\"title\"");
    }

    [Theory]
    [InlineData("Title", "var e = err.WithMetadata(Title, 1);")]
    [InlineData("nameof(title)", "var e = err.WithMetadata(nameof(title), 1);")]
    [InlineData("Title + \"\"", "var e = err.WithMetadata(Title + \"\", 1);")]
    [InlineData("$\"{Title}\"", "var e = err.WithMetadata($\"{Title}\", 1);")]
    public void Analyze_ConstantKeyThatIsNotALiteral_ReportsTheKey(string markedText, string statements)
    {
        // Act
        var result = AnalyzerRunner.Run<MetadataKeyAnalyzer>(statements, Members);

        // Assert
        result.CompilerErrorIds.ShouldBeEmpty(result.CompilerErrors);
        var diagnostic = result.Diagnostics.ShouldHaveSingleItem();
        result.MarkedText(diagnostic).ShouldBe(markedText);
        diagnostic.GetMessage().ShouldContain("the key \"title\"");
    }

    [Theory]
    [InlineData("type")]
    [InlineData("title")]
    [InlineData("status")]
    [InlineData("detail")]
    [InlineData("instance")]
    [InlineData("errors")]
    [InlineData("detailTemplated")]
    [InlineData("Title")]
    [InlineData("ERRORS")]
    [InlineData("detailtemplated")]
    public void Analyze_NameOfAMemberOfTheFormat_SaysSo(string key)
    {
        // Act
        var result = AnalyzerRunner.Run<MetadataKeyAnalyzer>($"var e = err.WithMetadata(\"{key}\", 1);", Members);

        // Assert
        result.CompilerErrorIds.ShouldBeEmpty(result.CompilerErrors);
        var diagnostic = result.Diagnostics.ShouldHaveSingleItem();
        diagnostic.GetMessage().ShouldContain($"the key \"{key}\" is left out of a response, as the key is the name of a member of the problem details");
    }

    [Theory]
    [InlineData("", "is empty")]
    [InlineData(" ", "starts or ends with white space")]
    [InlineData(" type", "starts or ends with white space")]
    [InlineData("limit ", "starts or ends with white space")]
    [InlineData("\\tlimit", "starts or ends with white space")]
    public void Analyze_EmptyOrPaddedKey_SaysSo(string key, string reason)
    {
        // Act
        var result = AnalyzerRunner.Run<MetadataKeyAnalyzer>($"var e = err.WithMetadata(\"{key}\", 1);", Members);

        // Assert
        result.CompilerErrorIds.ShouldBeEmpty(result.CompilerErrors);
        var diagnostic = result.Diagnostics.ShouldHaveSingleItem();
        diagnostic.GetMessage().ShouldContain($"the key \"{key}\" is left out of a response, as the key {reason}.");
    }

    [Fact]
    public void Analyze_SeveralKeysInOneCall_ReportsEach()
    {
        // Act
        var result = AnalyzerRunner.Run<MetadataKeyAnalyzer>("var e = err.WithMetadata((\"title\", 1), (\"limit\", 2), (\" status\", 3));", Members);

        // Assert
        result.CompilerErrorIds.ShouldBeEmpty(result.CompilerErrors);
        result.Diagnostics.Select(result.MarkedText).ShouldBe(["\"title\"", "\" status\""]);
    }

    [Theory]
    [InlineData("var e = err.WithMetadata(\"limit\", 1);")]
    [InlineData("var e = err.WithMetadata(\"titles\", 1);")]
    [InlineData("var e = err.WithMetadata(\"retry after\", 1);")]
    [InlineData("var e = err.WithMetadata(\"metadata\", 1);")]
    [InlineData("var e = err.WithMetadata(null!, 1);")]
    [InlineData("var e = err.WithMetadata(\"limit\", \"title\");")]
    [InlineData("var e = err.WithMetadata((\"limit\", \"title\"));")]
    [InlineData("var e = err.WithMetadata(new Dictionary<string, object?> { [\"limit\"] = \"title\" });")]
    [InlineData("var e = err.WithMetadata(title, 1);")]
    [InlineData("var e = err.WithMetadata(pairs);")]
    [InlineData("var e = err.WithMetadata(pair);")]
    [InlineData("var e = err.WithMetadata([Pair(\"title\")]);")]
    [InlineData("var e = err.WithMetadata([.. pairs]);")]
    [InlineData("var e = err.WithMetadata(new Dictionary<string, object?>());")]
    [InlineData("var e = err.WithMetadata(new Dictionary<string, object?>(pairs) { [\"limit\"] = 1 });")]
    [InlineData("var e = err.WithMetadata(new Bag { \"title\" });")]
    [InlineData("var e = err.WithMetadata(new Bag { Capacity = 4 });")]
    [InlineData("var e = err.WithMetadata(new KeyValuePair<string, object?>[1]);")]
    [InlineData("var e = err.WithInternalMetadata(\"title\", 1);")]
    [InlineData("var e = err.WithInternalMetadata((\"title\", 1));")]
    [InlineData("var b = err.ToBuilder().WithInternalMetadata(\"title\", 1);")]
    [InlineData("var added = err.ToBuilder().TryAddInternalMetadata(\"title\", 1);")]
    [InlineData("var m = InternalMetadata.Empty.With(\"title\", 1);")]
    [InlineData("var e = err.WithoutMetadata(\"title\");")]
    [InlineData("var m = Metadata.Empty.Without(\"title\");")]
    [InlineData("var found = err.TryGetMetadata<int>(\"title\", out var value);")]
    [InlineData("var o = new Other().WithMetadata(\"title\", 1).With(\"title\", 1);")]
    public void Analyze_OtherKeyOrCall_ReportsNothing(string statements)
    {
        // Act
        var result = AnalyzerRunner.Run<MetadataKeyAnalyzer>(statements, Members);

        // Assert
        result.CompilerErrorIds.ShouldBeEmpty(result.CompilerErrors);
        result.DiagnosticIds.ShouldBeEmpty();
    }
}
