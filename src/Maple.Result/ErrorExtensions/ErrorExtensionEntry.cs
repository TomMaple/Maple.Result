// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using System.Diagnostics.CodeAnalysis;

namespace Maple.Results;

/// <summary>
///     An entry of an <see cref="ErrorExtensionCollection" />: an extension item with the name of its type and its written value, or an
///     unresolved entry, which has only the name and the value that were read.
/// </summary>
/// <remarks>
///     <para>
///         An entry is what a converter writes for an item, and what it reads: an item that was read from another process stays an unresolved
///         entry until the code asks for it by its type (<see cref="Error.TryGet{T}" />), and an entry whose type the process does not know
///         is kept and written back as it is.
///     </para>
///     <para>An entry is immutable.</para>
/// </remarks>
public sealed class ErrorExtensionEntry
{
    #region consts

    // Stands for a written value that is null, so that null can mean "not written yet".
    private static readonly object NullValue = new();

    #endregion

    #region fields

    private object? _written;

    #endregion

    #region constructors

    /// <summary>
    ///     Initializes an entry of an item, whose value is written when it is first read.
    /// </summary>
    internal ErrorExtensionEntry(string typeName, IErrorExtension item)
    {
        TypeName = typeName;
        Item = item;
    }

    /// <summary>
    ///     Initializes an unresolved entry.
    /// </summary>
    internal ErrorExtensionEntry(string typeName, string? value)
    {
        TypeName = typeName;
        _written = value ?? NullValue;
    }

    #endregion

    /// <summary>
    ///     Whether the entry has no item: only the name of a type and the written value, as they were read.
    /// </summary>
    [MemberNotNullWhen(false, nameof(Item))]
    public bool IsUnresolved => Item is null;

    /// <summary>
    ///     The item, or <see langword="null" /> when the entry is unresolved.
    /// </summary>
    public IErrorExtension? Item { get; }

    /// <summary>
    ///     The name of the type of the item, with its namespace (e.g., <c>MyApp.Reports.QuotaDetails</c>); see
    ///     <see cref="ErrorExtensionCollection.GetTypeName{T}" />.
    /// </summary>
    /// <remarks>
    ///     The name identifies the item between .NET processes. It is only compared with the names of the types that the code asks for; it is
    ///     never turned into a type.
    /// </remarks>
    public string TypeName { get; }

    /// <summary>
    ///     The written value: the text that <see cref="IErrorExtension.Write" /> returned for the item, or the text that was read for an
    ///     unresolved entry. It may be <see langword="null" />.
    /// </summary>
    /// <remarks>
    ///     An item is written when this property is first read, and the text is kept.
    /// </remarks>
    public string? Value
    {
        get
        {
            var written = _written;
            if (written is null)
            {
                /* Only the entry of an item has nothing written. Two threads may both write the item: they get the same text. */
                var text = Item!.Write();
                written = text ?? NullValue;
                _written = written;
            }

            return written as string;
        }
    }
}
