// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

namespace Maple.Results;

/// <summary>
///     A metadata value of an <see cref="Error" /> that was read from another .NET process and whose type is not known here, or whose text
///     its type cannot read.
/// </summary>
/// <remarks>
///     <para>
///         The value is kept as it was read and is written back unchanged, so a service passes on what it does not understand. Register the
///         type in a <see cref="MetadataTypeRegistry" /> to read the value as its type.
///     </para>
///     <para>
///         <see cref="MetadataExtensions.TryGetMetadata{T}" /> reads the value as its <see cref="Text" />, e.g., as a <see cref="string" />
///         or an enum. In a response, the value is its text.
///     </para>
/// </remarks>
public sealed record UnresolvedMetadataValue
{
    #region constructors

    /// <summary>
    ///     Initializes a value with what was read.
    /// </summary>
    internal UnresolvedMetadataValue(string typeName, string text)
    {
        TypeName = typeName;
        Text = text;
    }

    #endregion

    /// <summary>
    ///     The text of the value, as its type wrote it.
    /// </summary>
    public string Text { get; }

    /// <summary>
    ///     The name of the type of the value, with its namespace (e.g., <c>MyApp.Money</c>). It is never turned into a type.
    /// </summary>
    public string TypeName { get; }
}
