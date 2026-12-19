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
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Maple.Results;

/// <summary>
///     An extension item of an <see cref="Error" /> of the type <typeparamref name="TSelf" /> that a response may carry as one member, whose value
///     is the JSON of the item: the item names its type information and its member, and the interface writes and reads it.
/// </summary>
/// <typeparam name="TSelf">The type that implements the interface.</typeparam>
/// <remarks>
///     <para>
///         The item has two members to write, <see cref="IJsonErrorExtension{TSelf}.JsonTypeInfo" /> and <see cref="MemberName" />:
///     </para>
///     <code>
///     public sealed record QuotaDetails(int Limit, int Remaining) : IPublicJsonErrorExtension&lt;QuotaDetails&gt;
///     {
///         public static JsonTypeInfo&lt;QuotaDetails&gt; JsonTypeInfo =&gt; AppJsonContext.Default.QuotaDetails;
///
///         public static string MemberName =&gt; "quota";
///     }
///     </code>
///     <para>
///         A response then has the member <c>"quota": { "Limit": 100, "Remaining": 0 }</c>. The names inside the value are those of the type
///         information of the item, not of the options of the host.
///     </para>
/// </remarks>
public interface IPublicJsonErrorExtension<TSelf> : IJsonErrorExtension<TSelf>, IPublicErrorExtension<TSelf>
    where TSelf : class, IPublicJsonErrorExtension<TSelf>
{
    /// <summary>
    ///     The name of the member that is written for the item, e.g., <c>quota</c>.
    /// </summary>
    /// <remarks>
    ///     The name is part of the contract with the clients, unlike the name of the type. It should start with a letter, consist of letters,
    ///     digits and <c>_</c>, and be at least 3 characters long (<i>RFC 9457</i>, section 4).
    /// </remarks>
    public static abstract string MemberName { get; }

    /// <summary>
    ///     Returns one member, named <see cref="MemberName" />, whose value is the JSON of the item.
    /// </summary>
    /// <returns>A read-only dictionary with one entry, whose value is a <see cref="JsonElement" />.</returns>
    IReadOnlyDictionary<string, object?> IPublicErrorExtension.GetMembers()
    {
        var item = (TSelf)this;
        var element = JsonSerializer.SerializeToElement(item, TSelf.JsonTypeInfo);
        var members = new Dictionary<string, object?>(1, ImmutableStringDictionary.KeyComparer) { [TSelf.MemberName] = element };

        return new ImmutableStringDictionary(members);
    }

    /// <summary>
    ///     Creates an item from the member named <see cref="MemberName" />.
    /// </summary>
    /// <param name="members">The members of a problem details object that no item has claimed, by their names.</param>
    /// <param name="item">
    ///     The item, or <see langword="null" /> if the <paramref name="members" /> have no member of that name, or its value is not a
    ///     <see cref="JsonElement" /> with the JSON of the item.
    /// </param>
    /// <returns><see langword="true" /> if the item was read; otherwise, <see langword="false" />.</returns>
    static bool IErrorExtension<TSelf>.TryReadMembers(IReadOnlyDictionary<string, object?> members, [NotNullWhen(true)] out TSelf? item)
    {
        item = null;

        var isJson = members.TryGetValue(TSelf.MemberName, out var value)
            && value is JsonElement;
        if (!isJson)
            return false;

        var element = (JsonElement)value!;
        item = JsonExtensionHelper.Read(element, TSelf.JsonTypeInfo);

        return item is not null;
    }
}
