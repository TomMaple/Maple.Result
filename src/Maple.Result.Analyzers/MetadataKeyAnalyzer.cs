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
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace Maple.Results.Analyzers;

/// <summary>
///     MR0008: reports a constant key of a metadata value that a response cannot have, e.g., <c>error.WithMetadata("title", 1)</c>: the name
///     of a member of the problem details, an empty key, or one that starts or ends with white space. The value is stored, and the package
///     that writes the response leaves it out.
/// </summary>
/// <remarks>
///     The keys are those of <c>WithMetadata</c> (of an error and of a builder) and of <c>Metadata.With</c>. In a call with several values,
///     they are looked for in what is written in the call: tuples, key-value pairs, and the initializer of a dictionary or another collection.
///     The keys of a collection that is built elsewhere are not known. The internal metadata is not part of a response, so its keys are not
///     looked at.
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MetadataKeyAnalyzer : ResultAnalyzer
{
    #region consts

    private const string EmptyReason = "is empty";
    private const string KeyParameter = "key";
    private const string MemberNameReason = "is the name of a member of the problem details";
    private const string MetadataParameter = "metadata";
    private const string PaddedReason = "starts or ends with white space";

    // The names of the format, see docs/problem-details.md. Clients often read JSON ignoring case, so a name in another case collides too.
    private static readonly ImmutableHashSet<string> MemberNames = ImmutableHashSet.Create(
        StringComparer.OrdinalIgnoreCase,
        "detail",
        "detailTemplated",
        "errors",
        "instance",
        "status",
        "title",
        "type");

    #endregion

    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Rules.UnwritableMetadataKey];

    private protected override void Register(CompilationStartAnalysisContext context, KnownTypes types)
    {
        context.RegisterOperationAction(operationContext => Analyze(operationContext, types), OperationKind.Invocation);
    }

    #region helper methods

    private static void Analyze(OperationAnalysisContext context, KnownTypes types)
    {
        var invocation = (IInvocationOperation)context.Operation;

        if (!types.IsMetadataSetter(invocation.TargetMethod))
            return;

        // An extension method also has the receiver as an argument when it is called in its static form.
        foreach (var argument in invocation.Arguments)
        {
            var keys = argument.Parameter?.Name switch
            {
                KeyParameter => [argument.Value],
                MetadataParameter => WrittenKeys(argument.Value),
                _ => [],
            };

            foreach (var key in keys)
            {
                if (key.ConstantValue is not { HasValue: true, Value: string text })
                    continue;

                if (Reason(text) is not { } reason)
                    continue;

                var location = key.Syntax.GetLocation();
                var literal = SymbolDisplay.FormatLiteral(text, true);
                var diagnostic = Diagnostic.Create(Rules.UnwritableMetadataKey, location, literal, reason);
                context.ReportDiagnostic(diagnostic);
            }
        }
    }

    /// <summary>
    ///     Returns the keys of an element of the initializer of a collection: <c>["limit"] = 100</c>, <c>{ "limit", 100 }</c>, or a pair.
    /// </summary>
    private static IEnumerable<IOperation> InitializerKeys(IOperation initializer)
        => initializer switch
        {
            ISimpleAssignmentOperation { Target: IPropertyReferenceOperation { Arguments: { Length: 1 } indexes } } => [indexes[0].Value],
            IInvocationOperation { Arguments: { Length: 1 } pairs } => WrittenKeys(pairs[0].Value),
            IInvocationOperation add => KeyArgument(add.Arguments),
            _ => [],
        };

    private static IEnumerable<IOperation> KeyArgument(ImmutableArray<IArgumentOperation> arguments)
        => arguments
            .Where(static argument => argument.Parameter?.Name == KeyParameter)
            .Select(static argument => argument.Value);

    /// <summary>
    ///     Returns what is wrong with the <paramref name="key" />, or <see langword="null" /> for a key that a response can have.
    /// </summary>
    private static string? Reason(string key)
    {
        if (key.Length == 0)
            return EmptyReason;

        if (char.IsWhiteSpace(key[0])
            || char.IsWhiteSpace(key[key.Length - 1]))
        {
            return PaddedReason;
        }

        return MemberNames.Contains(key)
            ? MemberNameReason
            : null;
    }

    /// <summary>
    ///     Returns the keys that are written in the <paramref name="operation" />: a pair, or a collection of pairs.
    /// </summary>
    private static IEnumerable<IOperation> WrittenKeys(IOperation operation)
        => operation switch
        {
            IConversionOperation conversion => WrittenKeys(conversion.Operand),
            ICollectionExpressionOperation collection => collection.Elements.SelectMany(WrittenKeys),
            IArrayCreationOperation { Initializer: { } initializer } => initializer.ElementValues.SelectMany(WrittenKeys),
            ITupleOperation tuple => [tuple.Elements[0]],
            IObjectCreationOperation creation when KnownTypes.IsKeyValuePair(creation.Type) => KeyArgument(creation.Arguments),
            IObjectCreationOperation { Initializer: { } initializer } => initializer.Initializers.SelectMany(InitializerKeys),
            IInvocationOperation create when KnownTypes.IsKeyValuePair(create.TargetMethod.ContainingType) => KeyArgument(create.Arguments),
            _ => [],
        };

    #endregion
}
