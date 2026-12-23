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
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Concurrent;
using System.Collections.Immutable;

namespace Maple.Results.Analyzers;

/// <summary>
///     MR0009: reports a metadata value whose declared type is neither built in nor registered in the <c>MetadataTypeRegistry</c>, e.g.,
///     <c>error.WithMetadata("link", uri)</c>. The value is stored, and is left out when the error is written.
/// </summary>
/// <remarks>
///     <para>
///         The rule is active in a project that calls <c>MetadataTypeRegistry.Register</c>: any other one uses the built-in types only, or does
///         not write its errors. It needs every registration of the project, so it reports at the end of the compilation. A registration in
///         generated code counts too; one of a type parameter may be of any type, so nothing is reported then.
///     </para>
///     <para>
///         The values are those that are written in the call (see <see cref="MetadataEntries" />), and <see cref="MetadataValueTypes" /> tells
///         which types are not written.
///     </para>
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MetadataValueAnalyzer : ResultAnalyzer
{
    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Rules.UnwritableMetadataValue];

    private protected override bool NeedsGeneratedCode => true;

    private protected override void Register(CompilationStartAnalysisContext context, KnownTypes types)
    {
        // The operations are analyzed concurrently.
        var registered = new ConcurrentBag<ITypeSymbol>();
        var values = new ConcurrentBag<(Location Location, ITypeSymbol Type)>();

        context.RegisterOperationAction(operationContext => Collect(operationContext, types, registered, values), OperationKind.Invocation);
        context.RegisterCompilationEndAction(endContext => Report(endContext, registered, values));
    }

    #region helper methods

    private static void Collect(
        OperationAnalysisContext context,
        KnownTypes types,
        ConcurrentBag<ITypeSymbol> registered,
        ConcurrentBag<(Location Location, ITypeSymbol Type)> values)
    {
        var invocation = (IInvocationOperation)context.Operation;
        var method = invocation.TargetMethod;

        if (types.IsMetadataTypeRegistration(method))
        {
            registered.Add(method.TypeArguments[0]);

            return;
        }

        if (!types.IsMetadataSetter(method)
            && !types.IsInternalMetadataSetter(method))
        {
            return;
        }

        foreach (var (_, value) in MetadataEntries.WrittenIn(invocation))
        {
            // A value is converted to an object. A conversion that is written in the code (a cast) is kept: the value is declared as an object.
            var operand = value is IConversionOperation { IsImplicit: true } conversion
                ? conversion.Operand
                : value;

            if (operand?.Type is not { } type)
                continue;

            var location = operand.Syntax.GetLocation();
            values.Add((location, type));
        }
    }

    private static void Report(
        CompilationAnalysisContext context,
        ConcurrentBag<ITypeSymbol> registered,
        ConcurrentBag<(Location Location, ITypeSymbol Type)> values)
    {
        if (registered.IsEmpty)
            return;

        var valueTypes = new MetadataValueTypes(registered);

        foreach (var (location, type) in values)
        {
            if (valueTypes.WhyNotWritten(type) is not { } reason)
                continue;

            var typeName = KnownTypes.Display(type);
            var diagnostic = Diagnostic.Create(Rules.UnwritableMetadataValue, location, typeName, reason);
            context.ReportDiagnostic(diagnostic);
        }
    }

    #endregion
}
