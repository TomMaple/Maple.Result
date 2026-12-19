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
///     An extension item of an <see cref="Error" /> that a response may carry: it gives the members that are written for it.
/// </summary>
/// <remarks>
///     A package that writes a response (e.g., problem details, <i>RFC 9457</i>) writes the members of every item that implements this interface,
///     without knowing its type: <c>foreach (var item in error.Extensions) if (item is IPublicErrorExtension publicItem) …</c>. An item type
///     implements <see cref="IPublicErrorExtension{TSelf}" /> or <see cref="IPublicJsonErrorExtension{TSelf}" />.
/// </remarks>
public interface IPublicErrorExtension : IErrorExtension
{
    /// <summary>
    ///     Returns the members that are written for the item, by their names.
    /// </summary>
    /// <returns>
    ///     The members, as plain values: <see langword="null" />, a <see cref="bool" />, a <see cref="string" />, a number, a read-only list or a
    ///     read-only dictionary with string keys of such values, or a <see cref="System.Text.Json.JsonElement" />. The package that writes the
    ///     response converts them for its host.
    /// </returns>
    /// <remarks>
    ///     The names are not checked when the item is added to an error. The package that writes the response decides what is written when two
    ///     items give a member of the same name, or when a member is named like a standard member of the format.
    /// </remarks>
    public IReadOnlyDictionary<string, object?> GetMembers();
}

/// <summary>
///     An extension item of an <see cref="Error" /> of the type <typeparamref name="TSelf" /> that a response may carry, which can be read back
///     from its members.
/// </summary>
/// <typeparam name="TSelf">The type that implements the interface.</typeparam>
/// <remarks>
///     An item whose members are its JSON implements <see cref="IPublicJsonErrorExtension{TSelf}" /> instead, which needs no code.
/// </remarks>
public interface IPublicErrorExtension<TSelf> : IPublicErrorExtension, IErrorExtension<TSelf>
    where TSelf : class, IPublicErrorExtension<TSelf>
{
    /// <summary>
    ///     Creates an item from the members that <see cref="IPublicErrorExtension.GetMembers" /> returned, e.g., those of the body of a
    ///     response of another service.
    /// </summary>
    /// <param name="members">The members of a problem details object that no item has claimed, by their names.</param>
    /// <param name="item">The item, or <see langword="null" /> if the <paramref name="members" /> do not hold it.</param>
    /// <returns><see langword="true" /> if the item was read; otherwise, <see langword="false" />.</returns>
    /// <remarks>
    ///     The values come from another service: a value can be missing or of another type (e.g., a
    ///     <see cref="System.Text.Json.JsonElement" /> where the item wrote a number). This method does not throw.
    /// </remarks>
    static abstract bool IErrorExtension<TSelf>.TryReadMembers(IReadOnlyDictionary<string, object?> members, [NotNullWhen(true)] out TSelf? item);
}
