// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Immutable;
using System.Composition;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Maple.Results.Analyzers.CodeFixes;

/// <summary>
///     Fixes MR0007 for a collection passed as one segment of <c>ErrorDetail.Pointer</c> by spreading it into a collection expression:
///     <c>ErrorDetail.Pointer(indexes)</c> becomes <c>ErrorDetail.Pointer([.. indexes])</c>, and <c>ErrorDetail.Pointer("items", path)</c>
///     becomes <c>ErrorDetail.Pointer(["items", .. path])</c>. A segment of another type (e.g., a <c>char</c>) has no fix.
/// </summary>
/// <remarks>
///     The fix spreads every collection among the segments of the call, or of the collection expression, so that the fix of each diagnostic
///     of a call makes the same change, and Fix All applies it once.
/// </remarks>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(SpreadSegmentCodeFixProvider))]
[Shared]
public sealed class SpreadSegmentCodeFixProvider : CodeFixProvider
{
    #region consts

    private const string Title = "Spread the collection into a collection expression";

    #endregion

    /// <inheritdoc />
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [Rules.InvalidPointerSegmentId];

    /// <inheritdoc />
    public override FixAllProvider GetFixAllProvider()
        => WellKnownFixAllProviders.BatchFixer;

    /// <inheritdoc />
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        // A C# document always has a syntax root.
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        foreach (var diagnostic in context.Diagnostics)
        {
            if (!diagnostic.Properties.ContainsKey(Rules.SpreadProperty))
                continue;

            // The segments: the arguments of the call, or the elements of the collection expression that the segment is in.
            SyntaxNode? segments = root!.FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true).Parent switch
            {
                ArgumentSyntax { Parent: ArgumentListSyntax arguments } => arguments,
                ExpressionElementSyntax { Parent: CollectionExpressionSyntax collection } => collection,
                _ => null,
            };

            if (segments is null)
                continue;

            var action = CodeAction.Create(
                Title,
                cancellationToken => SpreadAsync(context.Document, segments, cancellationToken),
                equivalenceKey: Title);

            context.RegisterCodeFix(action, diagnostic);
        }
    }

    #region helper methods

    private static async Task<Document> SpreadAsync(Document document, SyntaxNode segments, CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        var compilation = (CSharpCompilation)semanticModel!.Compilation;

        bool IsCollection(ExpressionSyntax expression)
        {
            var type = semanticModel.GetTypeInfo(expression, cancellationToken).Type;

            return type is not null
                && PointerSegments.Classify(compilation, type) == PointerSegmentKind.Collection;
        }

        CollectionElementSyntax ToElement(ExpressionSyntax expression)
            => IsCollection(expression)
                ? Spread(expression)
                : SyntaxFactory.ExpressionElement(expression);

        SyntaxNode newSegments;

        if (segments is ArgumentListSyntax arguments)
        {
            // The segments passed one by one become the elements of one collection expression, with the commas between them. A name is
            // allowed only before a single segment (segments: indexes), and it stays.
            var elements = arguments.Arguments.Select(argument => ToElement(argument.Expression));
            var separators = arguments.Arguments.GetSeparators();
            var openBracket = Token(SyntaxKind.OpenBracketToken);
            var elementList = SyntaxFactory.SeparatedList(elements, separators);
            var closeBracket = Token(SyntaxKind.CloseBracketToken);
            var collection = SyntaxFactory.CollectionExpression(openBracket, elementList, closeBracket);
            var argument = arguments.Arguments[0].WithExpression(collection);
            var argumentList = SyntaxFactory.SingletonSeparatedList(argument);

            newSegments = arguments.WithArguments(argumentList);
        }
        else
        {
            var collection = (CollectionExpressionSyntax)segments;
            var elements = collection.Elements.Select(element => element is ExpressionElementSyntax expressionElement
                ? ToElement(expressionElement.Expression)
                : element);

            var separators = collection.Elements.GetSeparators();
            var elementList = SyntaxFactory.SeparatedList(elements, separators);

            newSegments = collection.WithElements(elementList);
        }

        var newRoot = root!.ReplaceNode(segments, newSegments);

        return document.WithSyntaxRoot(newRoot);
    }

    /// <summary>
    ///     Returns <c>.. expression</c>, with the leading trivia of the <paramref name="expression" /> (e.g., a comment) before the operator.
    /// </summary>
    private static SpreadElementSyntax Spread(ExpressionSyntax expression)
    {
        var leadingTrivia = expression.GetLeadingTrivia();
        var space = SyntaxFactory.TriviaList(SyntaxFactory.Space);
        var operatorToken = SyntaxFactory.Token(leadingTrivia, SyntaxKind.DotDotToken, space);
        var operand = expression.WithoutLeadingTrivia();

        return SyntaxFactory.SpreadElement(operatorToken, operand);
    }

    /// <summary>
    ///     Returns a token without trivia: the elastic trivia of the factory defaults would let the formatter change the code around it.
    /// </summary>
    private static SyntaxToken Token(SyntaxKind kind)
    {
        var noTrivia = SyntaxFactory.TriviaList();

        return SyntaxFactory.Token(noTrivia, kind, noTrivia);
    }

    #endregion
}
