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
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace Maple.Results.Analyzers;

/// <summary>
///     Tells which declared types of a metadata value are never written, for MR0009: those that are neither built in nor registered, and the
///     collections of them.
/// </summary>
/// <remarks>
///     It follows the conversion of the values in the library (<c>MetadataValue</c>): a registered type first, then a built-in type or an
///     enumeration, a dictionary with text keys, and any other collection by its elements.
/// </remarks>
internal sealed class MetadataValueTypes
{
    #region consts

    // Types can hold each other without an end, e.g., a class N<T> that is a List<N<N<T>>>.
    private const int MaxDepth = 8;

    // The built-in types of the library, see MetadataValue.IsBuiltIn.
    private static readonly ImmutableHashSet<string> BuiltInTypes = ImmutableHashSet.Create(
        StringComparer.Ordinal,
        "Maple.Results.UnresolvedMetadataValue",
        "System.Boolean",
        "System.Byte",
        "System.Char",
        "System.DateOnly",
        "System.DateTime",
        "System.DateTimeOffset",
        "System.Decimal",
        "System.Double",
        "System.Guid",
        "System.Int16",
        "System.Int32",
        "System.Int64",
        "System.SByte",
        "System.Single",
        "System.String",
        "System.Text.Json.JsonElement",
        "System.TimeOnly",
        "System.TimeSpan",
        "System.UInt16",
        "System.UInt32",
        "System.UInt64");

    #endregion

    #region fields

    private readonly bool _isAnyTypeRegistered;
    private readonly HashSet<ITypeSymbol> _registered;

    #endregion

    #region constructors

    public MetadataValueTypes(IEnumerable<ITypeSymbol> registered)
    {
        var withoutTupleNames = registered.Select(WithoutTupleNames);
        _registered = new HashSet<ITypeSymbol>(withoutTupleNames, SymbolEqualityComparer.Default);
        _isAnyTypeRegistered = _registered.Any(HasTypeParameter);
    }

    #endregion

    /// <summary>
    ///     Returns why a value of the declared <paramref name="type" /> is not written; <see langword="null" /> if it is, or if the declared
    ///     type does not tell.
    /// </summary>
    public string? WhyNotWritten(ITypeSymbol type)
        => _isAnyTypeRegistered
            ? null
            : WhyNotWritten(type, 0);

    #region helper methods

    /// <summary>
    ///     Returns the type of the elements of a collection, or <see langword="null" /> if it is not known.
    /// </summary>
    private static ITypeSymbol? ElementType(ITypeSymbol type)
    {
        if (type is IArrayTypeSymbol array)
            return array.ElementType;

        INamedTypeSymbol[] typeItself = type is INamedTypeSymbol named
            ? [named]
            : [];

        var sequences = type.AllInterfaces
            .Concat(typeItself)
            .Where(static candidate => candidate.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IEnumerable_T)
            .ToArray();

        return sequences.Length == 1
            ? sequences[0].TypeArguments[0]
            : null;
    }

    private static bool HasTypeParameter(ITypeSymbol type)
        => type is ITypeParameterSymbol
            || (type is IArrayTypeSymbol array && HasTypeParameter(array.ElementType))
            || (type is INamedTypeSymbol named && named.TypeArguments.Any(HasTypeParameter));

    private static bool IsBaseOf(ITypeSymbol type, ITypeSymbol registered)
    {
        for (var current = registered.BaseType; current is not null; current = current.BaseType)
        {
            if (SymbolEqualityComparer.Default.Equals(current, type))
                return true;
        }

        return false;
    }

    private static bool IsBuiltIn(ITypeSymbol type)
        => type.TypeKind == TypeKind.Enum
            || BuiltInTypes.Contains($"{type.ContainingNamespace?.ToDisplayString()}.{type.MetadataName}");

    private static bool IsCollection(ITypeSymbol type)
        => type.SpecialType == SpecialType.System_Collections_IEnumerable
            || type.AllInterfaces.Any(static candidate => candidate.SpecialType == SpecialType.System_Collections_IEnumerable);

    /// <summary>
    ///     Whether the library reads a collection of key-value pairs of the <paramref name="type" /> as a dictionary. The object behind an
    ///     interface (e.g., <c>IReadOnlyDictionary&lt;TKey, TValue&gt;</c>) usually is one.
    /// </summary>
    private static bool IsDictionary(ITypeSymbol type)
        => type.TypeKind == TypeKind.Interface
            || type.AllInterfaces.Any(static candidate => candidate is { Name: "IDictionary", IsGenericType: false });

    /// <summary>
    ///     Whether a key of the <paramref name="type" /> is never a text. One of an interface or a class that can have subclasses may be.
    /// </summary>
    private static bool IsNeverText(ITypeSymbol type)
        => type.SpecialType != SpecialType.System_String
            && (type.IsValueType || type.IsSealed);

    /// <summary>
    ///     Whether a value that is declared as the <paramref name="type" /> may be of another type that is written.
    /// </summary>
    private bool MayBeOfAnotherType(ITypeSymbol type)
        => type.TypeKind is not (TypeKind.Class or TypeKind.Struct or TypeKind.Array or TypeKind.Delegate)
            || type.IsAbstract
            || type.SpecialType == SpecialType.System_Object
            || _registered.Any(registered => IsBaseOf(type, registered));

    private string? WhyElementsAreNotWritten(ITypeSymbol collection, int depth)
    {
        if (ElementType(collection) is not { } element)
            return null;

        if (!KnownTypes.IsKeyValuePair(element))
            return WhyNotWritten(element, depth + 1);

        var pair = ((INamedTypeSymbol)element).TypeArguments;
        var isPlainMember = pair[0].SpecialType == SpecialType.System_String
            && pair[1].SpecialType == SpecialType.System_Object;

        if (isPlainMember)
            return null;

        if (!IsDictionary(collection))
            return WhyNotWritten(element, depth + 1);

        return IsNeverText(pair[0])
            ? $"its keys of type {KnownTypes.Display(pair[0])} are not texts"
            : WhyNotWritten(pair[1], depth + 1);
    }

    private string? WhyNotWritten(ITypeSymbol type, int depth)
    {
        // A nullable value is an object of the type that it holds.
        var declared = type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable
            ? nullable.TypeArguments[0]
            : type;

        var valueType = WithoutTupleNames(declared);

        if (depth > MaxDepth
            || _registered.Contains(valueType)
            || IsBuiltIn(valueType))
        {
            return null;
        }

        if (IsCollection(valueType))
            return WhyElementsAreNotWritten(valueType, depth);

        if (MayBeOfAnotherType(valueType))
            return null;

        return depth == 0
            ? "the type is neither built in nor registered"
            : $"its elements of type {KnownTypes.Display(type)} are neither built in nor registered";
    }

    private static ITypeSymbol WithoutTupleNames(ITypeSymbol type)
        => type is INamedTypeSymbol { TupleUnderlyingType: { } tuple }
            ? tuple
            : type;

    #endregion
}
