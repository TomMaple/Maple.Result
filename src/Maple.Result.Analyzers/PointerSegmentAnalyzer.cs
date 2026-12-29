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
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Immutable;

namespace Maple.Results.Analyzers;

/// <summary>
///     MR0007: reports a segment of <c>ErrorDetail.Pointer</c> whose type is never a name or an index, e.g.,
///     <c>ErrorDetail.Pointer("items", path)</c> with a collection, <c>ErrorDetail.Pointer(indexes)</c> with a <c>List&lt;int&gt;</c>, or a
///     <c>char</c>, an enumeration value or a <c>double</c>. The method takes its segments as objects, so such a call compiles and throws at
///     run time.
/// </summary>
/// <remarks>
///     The segments are those passed one by one and the elements of a collection expression; a spread element, an array and a collection
///     bound to the overload for a collection are not looked into. <see cref="PointerSegments.Classify" /> tells which types may be a name
///     or an index.
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class PointerSegmentAnalyzer : ResultAnalyzer
{
    #region consts

    private const string OtherTypeHint = "Pass a string for a name or an integer for an index";

    private const string SpreadHint = "To pass the elements of the collection as segments, spread it into a collection expression with ‘..’";

    private static readonly ImmutableDictionary<string, string?> SpreadProperties =
        ImmutableDictionary<string, string?>.Empty.Add(Rules.SpreadProperty, "");

    #endregion

    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Rules.InvalidPointerSegment];

    private protected override void Register(CompilationStartAnalysisContext context, KnownTypes types)
    {
        // The analyzer is registered for C# only.
        if (context.Compilation is not CSharpCompilation compilation)
            return;

        context.RegisterOperationAction(operationContext => Analyze(operationContext, compilation, types), OperationKind.Invocation);
    }

    #region helper methods

    private static void Analyze(OperationAnalysisContext context, CSharpCompilation compilation, KnownTypes types)
    {
        var invocation = (IInvocationOperation)context.Operation;

        if (!types.IsErrorDetailPointer(invocation.TargetMethod))
            return;

        // The segments passed one by one are a collection expression too, which the compiler builds for the params parameter; one written in
        // the call is converted to the type of the parameter.
        foreach (var argument in invocation.Arguments)
        {
            var value = argument.Value is IConversionOperation { Operand: ICollectionExpressionOperation written }
                ? written
                : argument.Value;

            if (value is not ICollectionExpressionOperation collectionExpression)
                continue;

            foreach (var element in collectionExpression.Elements)
            {
                // A segment of type object needs no conversion, and a null literal has no type: both may be valid.
                if (element is not IConversionOperation { Operand: { Type: { } type } operand })
                    continue;

                var kind = PointerSegments.Classify(compilation, type);

                if (kind == PointerSegmentKind.MayBeNameOrIndex)
                    continue;

                var isCollection = kind == PointerSegmentKind.Collection;
                var properties = isCollection
                    ? SpreadProperties
                    : ImmutableDictionary<string, string?>.Empty;

                var hint = isCollection
                    ? SpreadHint
                    : OtherTypeHint;

                var location = operand.Syntax.GetLocation();
                var typeName = KnownTypes.Display(type);
                var diagnostic = Diagnostic.Create(Rules.InvalidPointerSegment, location, properties, typeName, hint);
                context.ReportDiagnostic(diagnostic);
            }
        }
    }

    #endregion
}
