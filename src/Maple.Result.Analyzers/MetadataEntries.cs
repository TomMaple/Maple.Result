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
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace Maple.Results.Analyzers;

/// <summary>
///     Finds the keys and the values that are written in a call that adds values to the metadata of an error, for MR0008 and MR0009.
/// </summary>
/// <remarks>
///     In a call with several values, they are looked for in tuples, key-value pairs, and the initializer of a dictionary or another collection.
///     The entries of a collection that is built elsewhere are not known.
/// </remarks>
internal static class MetadataEntries
{
    #region consts

    private const string KeyParameter = "key";
    private const string MetadataParameter = "metadata";
    private const string ValueParameter = "value";

    #endregion

    /// <summary>
    ///     Returns the entries that are written in the <paramref name="invocation" />. An extension method also has the receiver as an argument
    ///     when it is called in its static form, so the arguments are found by the names of their parameters.
    /// </summary>
    public static IEnumerable<(IOperation? Key, IOperation? Value)> WrittenIn(IInvocationOperation invocation)
        => ArgumentOf(invocation.Arguments, MetadataParameter) is { } metadata
            ? Written(metadata)
            : EntryOf(invocation.Arguments);

    #region helper methods

    private static IOperation? ArgumentOf(ImmutableArray<IArgumentOperation> arguments, string parameter)
        => arguments.FirstOrDefault(argument => argument.Parameter?.Name == parameter)?.Value;

    private static IEnumerable<(IOperation? Key, IOperation? Value)> EntryOf(ImmutableArray<IArgumentOperation> arguments)
        => [(ArgumentOf(arguments, KeyParameter), ArgumentOf(arguments, ValueParameter))];

    /// <summary>
    ///     Returns the entries of an element of the initializer of a collection: <c>["limit"] = 100</c>, <c>{ "limit", 100 }</c>, or a pair.
    /// </summary>
    private static IEnumerable<(IOperation? Key, IOperation? Value)> Initialized(IOperation initializer)
        => initializer switch
        {
            ISimpleAssignmentOperation { Target: IPropertyReferenceOperation { Arguments: { Length: 1 } indexes } } assignment =>
                [(indexes[0].Value, assignment.Value)],
            IInvocationOperation { Arguments: { Length: 1 } pairs } => Written(pairs[0].Value),
            IInvocationOperation add => EntryOf(add.Arguments),
            _ => [],
        };

    /// <summary>
    ///     Returns the entries that are written in the <paramref name="operation" />: a pair, or a collection of pairs.
    /// </summary>
    private static IEnumerable<(IOperation? Key, IOperation? Value)> Written(IOperation operation)
        => operation switch
        {
            IConversionOperation conversion => Written(conversion.Operand),
            ICollectionExpressionOperation collection => collection.Elements.SelectMany(Written),
            IArrayCreationOperation { Initializer: { } initializer } => initializer.ElementValues.SelectMany(Written),
            ITupleOperation tuple => [(tuple.Elements[0], tuple.Elements[1])],
            IObjectCreationOperation creation when KnownTypes.IsKeyValuePair(creation.Type) => EntryOf(creation.Arguments),
            IObjectCreationOperation { Initializer: { } initializer } => initializer.Initializers.SelectMany(Initialized),
            IInvocationOperation create when KnownTypes.IsKeyValuePair(create.TargetMethod.ContainingType) => EntryOf(create.Arguments),
            _ => [],
        };

    #endregion
}
