// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Helpers;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Maple.Results;

/// <summary>
///     An extension item of an <see cref="Error" /> that the output of a service may carry: it gives a suggested name and a value, and the
///     library that builds the output decides where they go.
/// </summary>
/// <remarks>
///     <para>
///         A library that builds an output from an error (e.g., a problem details response, <i>RFC 9457</i>, or the error of another
///         protocol) reads every item that implements this interface, without knowing its type:
///         <c>foreach (var item in error.Extensions) if (item is IPublicErrorExtension publicItem) …</c>. It may write the value under the
///         suggested name, under a name of its own, or in the place that its format has for it (e.g., the values of
///         <see cref="Metadata" /> as members of their own).
///     </para>
///     <para>
///         An item type implements <see cref="IPublicErrorExtension{TSelf}" />.
///     </para>
/// </remarks>
public interface IPublicErrorExtension : IErrorExtension
{
    /// <summary>
    ///     The name that the item suggests for its value, e.g., <c>errors</c>.
    /// </summary>
    /// <remarks>
    ///     An item type declares the name once, as the static member <see cref="IPublicErrorExtension{TSelf}.MemberName" />. The name is
    ///     not checked when the item is added to an error: the library that builds the output decides what is written when two items
    ///     suggest the same name, or the name of a standard member of its format.
    /// </remarks>
    public string MemberName { get; }

    /// <summary>
    ///     Returns the value of the item.
    /// </summary>
    /// <returns>
    ///     A plain value: <see langword="null" />, a <see cref="bool" />, a <see cref="string" />, a number, a read-only list or a
    ///     read-only dictionary with string keys of such values, or a <see cref="System.Text.Json.JsonElement" />. The library that
    ///     builds the output converts it for its host.
    /// </returns>
    public object? GetValue();
}

/// <summary>
///     An extension item of an <see cref="Error" /> of the type <typeparamref name="TSelf" /> that the output of a service may carry, which
///     can be read back from its value.
/// </summary>
/// <typeparam name="TSelf">The type that implements the interface.</typeparam>
/// <remarks>
///     The item has two representations, each with its way back: its value for the output of a service
///     (<see cref="IPublicErrorExtension.GetValue" /> and <see cref="TryReadValue" />), and its text for another .NET process
///     (<see cref="IErrorExtension.Write" /> and <see cref="IErrorExtension{TSelf}.TryRead" />).
/// </remarks>
public interface IPublicErrorExtension<TSelf> : IPublicErrorExtension, IErrorExtension<TSelf>
    where TSelf : class, IPublicErrorExtension<TSelf>
{
    /// <summary>
    ///     The name that the items of the type suggest for their value, e.g., <c>quota</c>.
    /// </summary>
    /// <remarks>
    ///     The name is part of the contract with the clients, unlike the name of the type. It should start with a letter, consist of letters,
    ///     digits and <c>_</c>, and be at least 3 characters long (<i>RFC 9457</i>, section 4). An item is read from the member of a
    ///     response that has this name.
    /// </remarks>
    public static new abstract string MemberName { get; }

    /// <inheritdoc />
    string IPublicErrorExtension.MemberName => TSelf.MemberName;

    /// <summary>
    ///     Creates an item from the value that <see cref="IPublicErrorExtension.GetValue" /> returned, e.g., the one of a member of the
    ///     response of another service.
    /// </summary>
    /// <param name="value">The value: a plain value or a <see cref="System.Text.Json.JsonElement" />.</param>
    /// <param name="item">The item, or <see langword="null" /> if the <paramref name="value" /> does not hold it.</param>
    /// <returns><see langword="true" /> if the item was read; otherwise, <see langword="false" />.</returns>
    /// <remarks>
    ///     The value comes from another service: it can be missing or of another type (e.g., a
    ///     <see cref="System.Text.Json.JsonElement" /> where the item gave a number). This method does not throw.
    /// </remarks>
    public static abstract bool TryReadValue(object? value, [NotNullWhen(true)] out TSelf? item);

    /// <summary>
    ///     The name of the item (<see cref="MemberName" />).
    /// </summary>
    static string? IErrorExtension<TSelf>.RawMemberName => TSelf.MemberName;

    /// <summary>
    ///     Determines whether the specified name is the name of the item (<see cref="MemberName" />), in any case.
    /// </summary>
    static bool IErrorExtension<TSelf>.ReadsRawMember(string name)
    {
        return ImmutableStringDictionary.KeyComparer.Equals(TSelf.MemberName, name);
    }

    /// <summary>
    ///     Creates an item from the raw member that has the name of the item (<see cref="MemberName" />).
    /// </summary>
    static bool IErrorExtension<TSelf>.TryReadRawMembers(IReadOnlyDictionary<string, object?> members, [NotNullWhen(true)] out TSelf? item)
    {
        item = null;

        return members.TryGetValue(TSelf.MemberName, out var value)
            && TSelf.TryReadValue(value, out item);
    }
}
