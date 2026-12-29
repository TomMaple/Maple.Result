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
using System.Collections.Immutable;

namespace Maple.Results.Analyzers;

/// <summary>
///     What a segment of <c>ErrorDetail.Pointer</c> of a type can be, for MR0007 and its code fix.
/// </summary>
internal enum PointerSegmentKind
{
    /// <summary>
    ///     A string or a built-in integer may be a value of the type, so the segment may be a name or an index.
    /// </summary>
    MayBeNameOrIndex,

    /// <summary>
    ///     A collection, which is never a name or an index: its elements may be, once it is spread.
    /// </summary>
    Collection,

    /// <summary>
    ///     Another type that is never a name or an index, e.g., a <c>char</c>, an enumeration or a <c>double</c>.
    /// </summary>
    Other,
}

/// <summary>
///     Tells what a segment of <c>ErrorDetail.Pointer</c> of a type can be: a string is a name, and a value of a built-in integer type is an
///     index.
/// </summary>
internal static class PointerSegments
{
    #region consts

    private static readonly ImmutableArray<SpecialType> NameAndIndexTypes =
    [
        SpecialType.System_String,
        SpecialType.System_SByte,
        SpecialType.System_Byte,
        SpecialType.System_Int16,
        SpecialType.System_UInt16,
        SpecialType.System_Int32,
        SpecialType.System_UInt32,
        SpecialType.System_Int64,
        SpecialType.System_UInt64,
        SpecialType.System_IntPtr,
        SpecialType.System_UIntPtr,
    ];

    #endregion

    /// <summary>
    ///     Returns what a segment of the <paramref name="type" /> can be. A string or a built-in integer may be the value of a segment of
    ///     that type, of a nullable integer, of a base type or an interface of one (e.g., <c>object</c>, <c>IComparable</c> or
    ///     <c>IEnumerable</c>, which a string implements), of a type parameter and of <c>dynamic</c>.
    /// </summary>
    /// <remarks>
    ///     C# conversions tell a boxing conversion apart, which the conversions common to the languages do not.
    /// </remarks>
    public static PointerSegmentKind Classify(CSharpCompilation compilation, ITypeSymbol type)
    {
        if (type.TypeKind is TypeKind.TypeParameter or TypeKind.Dynamic or TypeKind.Error)
            return PointerSegmentKind.MayBeNameOrIndex;

        // A nullable integer is boxed as the integer, or as null, which the method reports by itself.
        var underlying = type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable
            ? nullable.TypeArguments[0]
            : type;

        foreach (var special in NameAndIndexTypes)
        {
            var nameOrIndexType = compilation.GetSpecialType(special);

            if (IsValueAsItIs(compilation, nameOrIndexType, underlying))
                return PointerSegmentKind.MayBeNameOrIndex;
        }

        var enumerable = compilation.GetSpecialType(SpecialType.System_Collections_IEnumerable);

        return IsValueAsItIs(compilation, type, enumerable)
            ? PointerSegmentKind.Collection
            : PointerSegmentKind.Other;
    }

    #region helper methods

    /// <summary>
    ///     Whether a value of the <paramref name="source" /> type is a value of the <paramref name="destination" /> type as it is: the same
    ///     type, or a base type or an interface of it. A numeric conversion (e.g., from <c>int</c> to <c>double</c>) is not.
    /// </summary>
    private static bool IsValueAsItIs(CSharpCompilation compilation, ITypeSymbol source, ITypeSymbol destination)
    {
        var conversion = compilation.ClassifyConversion(source, destination);

        return conversion.IsIdentity
            || conversion is { IsImplicit: true, IsReference: true }
            || conversion is { IsImplicit: true, IsBoxing: true };
    }

    #endregion
}
