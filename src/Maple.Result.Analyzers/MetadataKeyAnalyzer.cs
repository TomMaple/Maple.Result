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
using System.Collections.Immutable;

namespace Maple.Results.Analyzers;

/// <summary>
///     MR0008: reports a constant key of a metadata value that a response cannot have, e.g., <c>error.WithMetadata("title", 1)</c>: the name
///     of a member of the problem details, an empty key, or one that starts or ends with white space. The value is stored, and the package
///     that writes the response leaves it out.
/// </summary>
/// <remarks>
///     The keys are those of <c>WithMetadata</c> (of an error and of a builder), of <c>TryAddMetadata</c> and of <c>Metadata.With</c>, as they
///     are written in the call (see <see cref="MetadataEntries" />). The internal metadata is not part of a response, so its keys are not
///     looked at.
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MetadataKeyAnalyzer : ResultAnalyzer
{
    #region consts

    private const string EmptyReason = "is empty";
    private const string MemberNameReason = "is the name of a member of the problem details";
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

        foreach (var (key, _) in MetadataEntries.WrittenIn(invocation))
        {
            if (key?.ConstantValue is not { HasValue: true, Value: string text })
                continue;

            if (Reason(text) is not { } reason)
                continue;

            var location = key.Syntax.GetLocation();
            var literal = SymbolDisplay.FormatLiteral(text, true);
            var diagnostic = Diagnostic.Create(Rules.UnwritableMetadataKey, location, literal, reason);
            context.ReportDiagnostic(diagnostic);
        }
    }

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

    #endregion
}
