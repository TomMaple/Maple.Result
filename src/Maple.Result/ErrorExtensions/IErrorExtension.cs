// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Maple.Results;

/// <summary>
///     An extension item of an <see cref="Error" />: data of a type of its own that the error carries besides its category and the members of
///     <i>RFC 9457</i>.
/// </summary>
/// <remarks>
///     <para>
///         This is the type that an <see cref="ErrorExtensionCollection" /> holds and enumerates. An item type implements
///         <see cref="IErrorExtension{TSelf}" />, which adds the way back from the written value, or
///         <see cref="IPublicErrorExtension{TSelf}" />, which derives from it, for an item that a response may carry.
///     </para>
///     <para>
///         An item does not change once it is part of an error: its written value is read once and kept, for the equality and the hash code
///         of the error. A sealed record with read-only members is the simplest way to write one.
///     </para>
/// </remarks>
public interface IErrorExtension
{
    /// <summary>
    ///     Returns the value of the item as a text, in a format that the item chooses.
    /// </summary>
    /// <returns>
    ///     The text from which <see cref="IErrorExtension{TSelf}.TryRead" /> creates an equal item; it may be <see langword="null" />.
    /// </returns>
    /// <remarks>
    ///     The text is what a converter writes for the item when an error is sent to another .NET process, and what two errors are compared by:
    ///     two items of one type are equal when their texts are equal, character by character. The same item therefore always returns the same text.
    /// </remarks>
    public string? Write();
}

/// <summary>
///     An extension item of an <see cref="Error" /> of the type <typeparamref name="TSelf" />, which can be read back from its written value.
/// </summary>
/// <typeparam name="TSelf">The type that implements the interface.</typeparam>
/// <remarks>
///     <para>
///         An error holds at most one item of a type. Add an item with <see cref="Error.With{T}" /> or <see cref="ErrorBuilder.Set{T}" />,
///         and read it with <see cref="Error.TryGet{T}" />.
///     </para>
///     <para>
///         An item that implements only this interface is internal: it stays in the error for the code of the service, and no response carries it.
///         An item that a response may carry implements <see cref="IPublicErrorExtension{TSelf}" />.
///     </para>
///     <para>
///         The type is sealed: an item is stored and found by <typeparamref name="TSelf" />, not by the type of the instance.
///     </para>
/// </remarks>
public interface IErrorExtension<TSelf> : IErrorExtension
    where TSelf : class, IErrorExtension<TSelf>
{
    /// <summary>
    ///     Creates an item from the text that <see cref="IErrorExtension.Write" /> returned.
    /// </summary>
    /// <param name="value">The written value of an item, e.g., one that another process wrote; it may be damaged or of another version.</param>
    /// <param name="item">The item, or <see langword="null" /> if the <paramref name="value" /> cannot be read.</param>
    /// <returns><see langword="true" /> if the item was read; otherwise, <see langword="false" />.</returns>
    /// <remarks>
    ///     This method does not throw: a value that cannot be read gives <see langword="false" />, and the error keeps it as it is.
    /// </remarks>
    public static abstract bool TryRead(string? value, [NotNullWhen(true)] out TSelf? item);

    /// <summary>
    ///     The name of the raw member that an item of the type takes the place of when it is added to an error, or <see langword="null" />.
    /// </summary>
    /// <remarks>
    ///     An item that is not public has no member in a response: this implementation returns <see langword="null" />.
    /// </remarks>
    internal static virtual string? RawMemberName => null;

    /// <summary>
    ///     Determines whether an item of the type is read from the raw member with the specified name (see <see cref="TryReadRawMembers" />),
    ///     so that removing the item removes that member too.
    /// </summary>
    /// <remarks>
    ///     An item that is not public has no member in a response: this implementation returns <see langword="false" />.
    /// </remarks>
    internal static virtual bool ReadsRawMember(string name)
    {
        return false;
    }

    /// <summary>
    ///     Creates an item from the raw members of an error: the members of a response that no code has read yet, by their names.
    /// </summary>
    /// <remarks>
    ///     An item that is not public has no member in a response: this implementation returns <see langword="false" />. A public item
    ///     is read from the member that has its name (see <see cref="IPublicErrorExtension{TSelf}.TryReadValue" />).
    /// </remarks>
    internal static virtual bool TryReadRawMembers(IReadOnlyDictionary<string, object?> members, [NotNullWhen(true)] out TSelf? item)
    {
        item = null;
        return false;
    }
}
